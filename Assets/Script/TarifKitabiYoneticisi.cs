using UnityEngine;
using TMPro;

public class TarifKitabiYoneticisi : MonoBehaviour
{
    public GameObject tarifKitabi;
    public IksirYoneticisi iksirYoneticisi;
    public TMP_Text tarifBasligi;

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
            "Saglik Iksiri",
            new string[] { "Mantar", "Bitki" },
            new string[] { "Ezme", "Karistirma", "Kaynatma" }
        );

        TarifEkle(
            "Guc Iksiri",
            new string[] { "Mantar", "Mantar" },
            new string[] { "Ezme", "Kaynatma" }
        );

        TarifEkle(
            "Uyku Iksiri",
            new string[] { "Bitki", "Bitki" },
            new string[] { "Karistirma", "Kaynatma" }
        );

        TarifEkle(
            "Hiz Iksiri",
            new string[] { "Mantar", "Bitki", "Bitki" },
            new string[] { "Ezme", "Karistirma" }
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
        tarifBasligi.text = aktifTarif.tarifAdi;
    }
}