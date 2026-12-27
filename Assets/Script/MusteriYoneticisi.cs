using UnityEngine;
using TMPro;
using System.Collections;

public class MusteriYoneticisi : MonoBehaviour
{
    private DaireselKuyruk<Musteri> musteriler =
        new DaireselKuyruk<Musteri>();

    private OncelikKuyrugu<Musteri> acilMusteriler =
        new OncelikKuyrugu<Musteri>();

    [SerializeField] private OyunVerileri oyunVerileri;

    private Musteri secilenMusteri;

    private bool aktifMusteriAcil;
    private int normalMusteriSayisi;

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
        SiradakiMusteriyiSec();
        MusteriyiGoster();
        ParaPuaniGuncelle();

        if (sonucYazisi != null)
        {
            sonucYazisi.text = "";
        }
    }

    private void MusterileriOlustur()
    {
        if (oyunVerileri == null)
            oyunVerileri = OyunVerileri.Yukle();

        if (oyunVerileri == null || oyunVerileri.NormalMusteriler == null)
        {
            Debug.LogError("Musteri veri asset'i bulunamadi!");
            return;
        }

        foreach (MusteriTanimi tanim in oyunVerileri.NormalMusteriler)
        {
            if (tanim == null) continue;
            Musteri musteri = tanim.MusteriOlustur();
            if (musteri != null)
                musteriler.Ekle(musteri);
        }
    }

    private void AcilMusterileriOlustur()
    {
        if (oyunVerileri == null || oyunVerileri.AcilMusteriler == null)
            return;

        foreach (MusteriTanimi tanim in oyunVerileri.AcilMusteriler)
        {
            if (tanim == null) continue;
            Musteri musteri = tanim.MusteriOlustur();
            if (musteri != null)
                acilMusteriler.Ekle(musteri, tanim.Oncelik);
        }
    }

    private void SiradakiMusteriyiSec()
    {
        if (acilMusteriler.ElemanSayisi > 0)
        {
            secilenMusteri = acilMusteriler.IlkElemaniGetir();
            aktifMusteriAcil = true;
        }
        else if (musteriler.ElemanSayisi > 0)
        {
            secilenMusteri = musteriler.IlkElemaniGetir();
            aktifMusteriAcil = false;
        }
        else
        {
            secilenMusteri = null;
            aktifMusteriAcil = false;
        }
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
        return musteri.siparisRepligi;
    }

    private string TepkiRepligiGetir(Musteri musteri, bool dogruIksir)
    {
        return dogruIksir ? musteri.dogruReplik : musteri.yanlisReplik;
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
        return secilenMusteri;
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
        if (secilenMusteri == null)
        {
            return;
        }

        if (aktifMusteriAcil)
        {
            acilMusteriler.Cikar();
        }
        else
        {
            Musteri ayrilanMusteri = musteriler.Cikar();

            musteriler.Ekle(ayrilanMusteri);

            normalMusteriSayisi++;

            if (normalMusteriSayisi >= 4)
            {
                AcilMusterileriOlustur();

                normalMusteriSayisi = 0;
            }
        }

        SiradakiMusteriyiSec();
        MusteriyiGoster();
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