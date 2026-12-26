using UnityEngine;
using TMPro;
using System.Collections;

public class MusteriYoneticisi : MonoBehaviour
{
    private DaireselKuyruk<Musteri> musteriler =
        new DaireselKuyruk<Musteri>();

    public GameObject[] musteriGorselleri;
    public TMP_Text siparisYazisi;

    public IksirYoneticisi iksirYoneticisi;
    public GameObject karsilamaOdasi;

    public TMP_Text paraPuanYazisi;
    public TMP_Text sonucYazisi;

    public float ayrilmaSuresi = 2f;

    private int para = 0;
    private bool musteriAyriliyor = false;

    private void Start()
    {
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

        if (aktifMusteri == null)
        {
            return;
        }

        for (int i = 0; i < musteriGorselleri.Length; i++)
        {
            musteriGorselleri[i].SetActive(
                i == aktifMusteri.gorselIndeksi
            );
        }

        siparisYazisi.text = aktifMusteri.musteriAdi +
                            ": " +
                            aktifMusteri.istenenIksir +
                            " istiyorum!";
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
            Debug.LogError("Yonetici baglantilari eksik!");
            return;
        }

        if (!karsilamaOdasi.activeInHierarchy)
        {
            SonucGoster("Karşılama odasına dön!");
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
            SonucGoster("Hazir iksirin yok!");
            return;
        }

        if (teslimEdilenIksir == aktifMusteri.istenenIksir)
        {
            para += 10;

            SonucGoster("Teşekkürler! +10 altın");
        }
        else
        {
            SonucGoster("Bu ne?! Ben bunu istemedim!");
        }

        ParaPuaniGuncelle();

        musteriAyriliyor = true;

        StartCoroutine(MusterininAyrilmasiniBekle());
    }

    private IEnumerator MusterininAyrilmasiniBekle()
    {
        yield return new WaitForSeconds(ayrilmaSuresi);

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
            paraPuanYazisi.text = "Altın: " + para;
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