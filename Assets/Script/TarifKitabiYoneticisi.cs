using UnityEngine;
using TMPro;

public class TarifKitabiYoneticisi : MonoBehaviour
{
    public GameObject tarifKitabi;
    public IksirYoneticisi iksirYoneticisi;

    public TMP_Text tarifBasligi;
    public TMP_Text tarifMalzemeleri;
    public TMP_Text tarifIslemleri;

    private CiftBagliTarifListesi tarifler =
        new CiftBagliTarifListesi();

    private TarifDugumu aktifTarif;

    private void Start()
    {
        tarifKitabi.SetActive(false);
        TarifleriOlustur();
    }

    public void KitabiAc()
    {
        tarifKitabi.SetActive(true);
    }

    public void KitabiKapat()
    {
        tarifKitabi.SetActive(false);
    }

    private void TarifleriOlustur()
    {
        TarifEkle(
            "Gorunmezlik Iksiri",
            new string[] { "Gece Zambagi", "Karga Tuyu", "Peri Tozu" },
            new string[] { "Ezme", "Karistirma" }
        );

        TarifEkle(
            "Lanet Cozucu Iksir",
            new string[] { "Kaya Tuzu", "Ejderha Pulu", "Karga Tuyu" },
            new string[] { "Ezme", "Kaynatma" }
        );

        TarifEkle(
            "Uyku Iksiri",
            new string[] { "Lavanta", "Gece Zambagi" },
            new string[] { "Karistirma", "Kaynatma" }
        );

        TarifEkle(
            "Saglik Iksiri",
            new string[] { "Mantar", "Sifali Ot", "Ejderha Pulu" },
            new string[] { "Ezme", "Karistirma", "Kaynatma" }
        );

        aktifTarif = tarifler.IlkTarif;

        TarifiGuncelle();
    }

    private void TarifEkle(string ad, string[] malzemeler,
                           string[] islemler)
    {
        TarifDugumu yeniTarif = tarifler.Ekle(ad);

        yeniTarif.gerekliMalzemeler = malzemeler;
        yeniTarif.ilkAdim = AdimlariOlustur(islemler);
    }

    private IksirAdimlari AdimlariOlustur(string[] islemler)
    {
        IksirAdimlari ilkAdim = null;
        IksirAdimlari sonAdim = null;

        for (int i = 0; i < islemler.Length; i++)
        {
            IksirAdimlari yeniAdim =
                new IksirAdimlari(islemler[i]);

            if (ilkAdim == null)
            {
                ilkAdim = yeniAdim;
                sonAdim = yeniAdim;
            }
            else
            {
                sonAdim.sonraki = yeniAdim;
                sonAdim = yeniAdim;
            }
        }

        return ilkAdim;
    }

    public TarifDugumu IlkTarifiGetir()
    {
        return tarifler.IlkTarif;
    }

    public void SonrakiTarif()
    {
        if (aktifTarif != null &&
            aktifTarif.sonraki != null)
        {
            aktifTarif = aktifTarif.sonraki;
            TarifiGuncelle();
        }
    }

    public void OncekiTarif()
    {
        if (aktifTarif != null &&
            aktifTarif.onceki != null)
        {
            aktifTarif = aktifTarif.onceki;
            TarifiGuncelle();
        }
    }

    private void TarifiGuncelle()
    {
        if (aktifTarif == null)
        {
            return;
        }

        tarifBasligi.text = aktifTarif.tarifAdi;

        if (tarifMalzemeleri != null)
        {
            string malzemeMetni = "Malzemeler\n\n";

            for (int i = 0;
                 i < aktifTarif.gerekliMalzemeler.Length;
                 i++)
            {
                malzemeMetni += "- " +
                    aktifTarif.gerekliMalzemeler[i] + "\n";
            }

            tarifMalzemeleri.text = malzemeMetni;
        }

        if (tarifIslemleri != null)
        {
            string islemMetni = "Hazırlanışı\n\n";

            IksirAdimlari adim = aktifTarif.ilkAdim;

            if (adim != null && adim.islemAdi == "Ezme")
            {
                islemMetni +=
                    "Malzemeleri havana yerleştir.\n\n";
            }
            else
            {
                islemMetni +=
                    "Malzemeleri kazana yerleştir.\n\n";
            }

            int adimSayisi = 1;

            while (adim != null)
            {
                islemMetni += adimSayisi + ". " +
                    adim.islemAdi + "\n";

                adim = adim.sonraki;
                adimSayisi++;
            }

            islemMetni += adimSayisi + ". Şişele";

            tarifIslemleri.text = islemMetni;
        }
    }
}