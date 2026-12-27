using UnityEngine;
using TMPro;
using System.Collections;

public class MusteriYoneticisi : MonoBehaviour
{
    private DaireselKuyruk<Musteri> musteriler =
        new DaireselKuyruk<Musteri>();

    public GameObject[] musteriGorselleri;
    public GameObject[] mutluMusteriGorselleri;
    public GameObject[] kizginMusteriGorselleri;

    public TMP_Text siparisYazisi;
    public RectTransform konusmaBalonu;

    public IksirYoneticisi iksirYoneticisi;
    public GameObject karsilamaOdasi;

    public TMP_Text paraPuanYazisi;
    public TMP_Text sonucYazisi;

    public float ayrilmaSuresi = 3f;
    public float balonAnimasyonSuresi = 0.2f;

    private int para = 0;
    private bool musteriAyriliyor = false;

    private Vector3 balonBoyutu;
    private Coroutine balonAnimasyonu;

    private void Start()
    {
        if (konusmaBalonu != null)
        {
            balonBoyutu = konusmaBalonu.localScale;
        }

        MusterileriOlustur();
        MusteriyiGoster();
        ParaPuaniGuncelle();

        if (sonucYazisi != null)
        {
            sonucYazisi.text = "";
        }
    }

    private void MusterileriOlustur()
    {
        musteriler.Ekle(
            new Musteri("Vampir", "Uyku Iksiri", 0));

        musteriler.Ekle(
            new Musteri("Köylü", "Gorunmezlik Iksiri", 1));

        musteriler.Ekle(
            new Musteri("Kurt Adam", "Saglik Iksiri", 2));

        musteriler.Ekle(
            new Musteri("Köylü", "Lanet Cozucu Iksir", 1));
    }

    private void MusteriyiGoster()
    {
        Musteri aktifMusteri = AktifMusteriyiGetir();

        TumMusterileriGizle();

        if (aktifMusteri == null)
        {
            return;
        }

        GorseliGoster(
            musteriGorselleri,
            aktifMusteri.gorselIndeksi
        );

        if (siparisYazisi != null)
        {
            siparisYazisi.text =
                SiparisRepligiGetir(aktifMusteri);
        }

        BalonuAc();
    }

    private string SiparisRepligiGetir(Musteri musteri)
    {
        switch (musteri.istenenIksir)
        {
            case "Uyku Iksiri":

                return "I haven't slept in 300 years. " +
                       "A Sleep Potion, please.";

            case "Gorunmezlik Iksiri":

                return "My neighbors are unbearable. " +
                       "An Invisibility Potion, please.";

            case "Saglik Iksiri":

                return "Rough full moon last night. " +
                       "I need a Healing Potion.";

            case "Lanet Cozucu Iksir":

                return "My mother-in-law cursed me. " +
                       "A Curse-Breaking Potion, please.";

            default:
                return "A potion, please!";
        }
    }

    private string TepkiRepligiGetir(
        Musteri musteri, bool dogruIksir)
    {
        switch (musteri.istenenIksir)
        {
            case "Uyku Iksiri":

                return dogruIksir
                    ? "Finally, I'll sleep like the dead!"
                    : "Are you trying to kill me? Again?";

            case "Gorunmezlik Iksiri":

                return dogruIksir
                    ? "Finally, some peace and quiet!"
                    : "Oh, what a brilliant alchemist you are!";

            case "Saglik Iksiri":

                return dogruIksir
                    ? "Good as new! Awooo!"
                    : "You know I could kill you, right?";

            case "Lanet Cozucu Iksir":

                return dogruIksir
                    ? "Much better! Now I just need a new mother-in-law."
                    : "Congratulations. I think I'm cursed twice.";

            default:
                return dogruIksir
                    ? "Thank you!"
                    : "This is not what I ordered!";
        }
    }

    private void GorselleriGizle(GameObject[] gorseller)
    {
        if (gorseller == null)
        {
            return;
        }

        for (int i = 0; i < gorseller.Length; i++)
        {
            if (gorseller[i] != null)
            {
                gorseller[i].SetActive(false);
            }
        }
    }

    private void TumMusterileriGizle()
    {
        GorselleriGizle(musteriGorselleri);
        GorselleriGizle(mutluMusteriGorselleri);
        GorselleriGizle(kizginMusteriGorselleri);
    }

    private bool GorseliGoster(
        GameObject[] gorseller, int indeks)
    {
        if (gorseller == null ||
            indeks < 0 ||
            indeks >= gorseller.Length ||
            gorseller[indeks] == null)
        {
            return false;
        }

        gorseller[indeks].SetActive(true);

        return true;
    }

    private void MusteriTepkisiniGoster(bool dogruIksir)
    {
        Musteri aktifMusteri = AktifMusteriyiGetir();

        if (aktifMusteri == null)
        {
            return;
        }

        TumMusterileriGizle();

        GameObject[] tepkiGorselleri =
            dogruIksir ? mutluMusteriGorselleri :
                         kizginMusteriGorselleri;

        if (!GorseliGoster(
            tepkiGorselleri, aktifMusteri.gorselIndeksi))
        {
            GorseliGoster(
                musteriGorselleri, aktifMusteri.gorselIndeksi);
        }
    }

    public Musteri AktifMusteriyiGetir()
    {
        if (musteriler.ElemanSayisi > 0)
        {
            return musteriler.IlkElemaniGetir();
        }

        return null;
    }

    public void IksiriTeslimEt()
    {
        if (musteriAyriliyor)
        {
            return;
        }

        if (karsilamaOdasi == null || iksirYoneticisi == null)
        {
            return;
        }

        if (!karsilamaOdasi.activeInHierarchy)
        {
            SonucGoster("Return to the reception!");
            return;
        }

        Musteri aktifMusteri = AktifMusteriyiGetir();

        if (aktifMusteri == null)
        {
            return;
        }

        string teslimEdilenIksir =
            iksirYoneticisi.HazirIksiriAl();

        if (string.IsNullOrEmpty(teslimEdilenIksir))
        {
            SonucGoster("You don't have a potion!");
            return;
        }

        bool dogruIksir =
            teslimEdilenIksir == aktifMusteri.istenenIksir;

        musteriAyriliyor = true;

        if (dogruIksir)
        {
            para += 10;

            SonucGoster("+10 Gold");
        }
        else
        {
            SonucGoster("No payment");
        }

        if (siparisYazisi != null)
        {
            siparisYazisi.text =
                TepkiRepligiGetir(aktifMusteri, dogruIksir);
        }

        MusteriTepkisiniGoster(dogruIksir);
        ParaPuaniGuncelle();

        StartCoroutine(MusterininAyrilmasiniBekle());
    }

    private void BalonuAc()
    {
        if (konusmaBalonu == null)
        {
            return;
        }

        if (balonAnimasyonu != null)
        {
            StopCoroutine(balonAnimasyonu);
        }

        konusmaBalonu.gameObject.SetActive(true);
        konusmaBalonu.localScale = Vector3.zero;

        balonAnimasyonu = StartCoroutine(
            BalonuOlceklendir(Vector3.zero, balonBoyutu));
    }

    private IEnumerator BalonuOlceklendir(
        Vector3 ilkBoyut, Vector3 sonBoyut)
    {
        float gecenSure = 0f;

        while (gecenSure < balonAnimasyonSuresi)
        {
            float ilerleme =
                gecenSure / balonAnimasyonSuresi;

            konusmaBalonu.localScale = Vector3.Lerp(
                ilkBoyut, sonBoyut, ilerleme);

            gecenSure += Time.deltaTime;

            yield return null;
        }

        konusmaBalonu.localScale = sonBoyut;
    }

    private IEnumerator MusterininAyrilmasiniBekle()
    {
        yield return new WaitForSeconds(ayrilmaSuresi);

        if (konusmaBalonu != null)
        {
            if (balonAnimasyonu != null)
            {
                StopCoroutine(balonAnimasyonu);
                balonAnimasyonu = null;
            }

            yield return BalonuOlceklendir(
                konusmaBalonu.localScale,
                Vector3.zero);

            konusmaBalonu.gameObject.SetActive(false);
        }

        TumMusterileriGizle();

        yield return new WaitForSeconds(0.2f);

        SonrakiMusteri();

        if (sonucYazisi != null)
        {
            sonucYazisi.text = "";
        }

        musteriAyriliyor = false;
    }

    [ContextMenu("Sonraki Musteri")]
    public void SonrakiMusteri()
    {
        if (musteriler.ElemanSayisi > 0)
        {
            Musteri ayrilanMusteri = musteriler.Cikar();

            musteriler.Ekle(ayrilanMusteri);

            MusteriyiGoster();
        }
    }

    private void ParaPuaniGuncelle()
    {
        if (paraPuanYazisi != null)
        {
            paraPuanYazisi.text = "Gold: " + para;
        }
    }

    private void SonucGoster(string mesaj)
    {
        if (sonucYazisi != null)
        {
            sonucYazisi.text = mesaj;
        }

        Debug.Log(mesaj);
    }
}