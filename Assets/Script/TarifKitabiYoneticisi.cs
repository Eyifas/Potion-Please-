using UnityEngine;
using TMPro;

public class TarifKitabiYoneticisi : MonoBehaviour
{
    public GameObject tarifKitabi;
    public IksirYoneticisi iksirYoneticisi;
    public TMP_Text tarifBasligi;

    private TarifDugumu aktifTarif;
    private TarifDugumu ilkTarif;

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
        TarifDugumu tarif1 = new TarifDugumu("Saglik Iksiri");
        TarifDugumu tarif2 = new TarifDugumu("Guc Iksiri");
        TarifDugumu tarif3 = new TarifDugumu("Uyku Iksiri");

        tarif1.gerekliMalzemeler = new string[] { "Mantar", "Bitki" };
        tarif2.gerekliMalzemeler = new string[] { "Mantar", "Mantar" };
        tarif3.gerekliMalzemeler = new string[] { "Bitki", "Bitki" };

        IksirAdimlari adim1 = new IksirAdimlari("Ezme");
        IksirAdimlari adim2 = new IksirAdimlari("Karistirma");
        IksirAdimlari adim3 = new IksirAdimlari("Kaynatma");

        adim1.sonraki = adim2;
        adim2.sonraki = adim3;

        tarif1.ilkAdim = adim1;

        tarif1.sonraki = tarif2;
        tarif2.onceki = tarif1;

        tarif2.sonraki = tarif3;
        tarif3.onceki = tarif2;

        aktifTarif = tarif1;
        ilkTarif = tarif1;

        TarifiGuncelle();
    }

    public TarifDugumu IlkTarifiGetir()
    {
        return ilkTarif;
    }

    public void SonrakiTarif()
    {
       if (aktifTarif.sonraki != null)
       {
          aktifTarif = aktifTarif.sonraki;
          TarifiGuncelle();
       }
    }

    public void OncekiTarif()
    {
      if (aktifTarif.onceki != null)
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
