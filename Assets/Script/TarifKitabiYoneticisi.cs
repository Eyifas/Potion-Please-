using UnityEngine;
using TMPro;

public class TarifKitabiYoneticisi : MonoBehaviour
{
    public GameObject tarifKitabi;

    public TMP_Text tarifBasligi;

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
        TarifDugumu tarif1 = new TarifDugumu("Saglik Iksiri");
        TarifDugumu tarif2 = new TarifDugumu("Guc Iksiri");
        TarifDugumu tarif3 = new TarifDugumu("Uyku Iksiri");

        tarif1.sonraki = tarif2;
        tarif2.onceki = tarif1;

        tarif2.sonraki = tarif3;
        tarif3.onceki = tarif2;

        aktifTarif = tarif1;

        TarifiGuncelle();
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
