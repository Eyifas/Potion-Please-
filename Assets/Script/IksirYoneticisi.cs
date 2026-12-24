using UnityEngine;

public class IksirYoneticisi : MonoBehaviour
{
    private IksirAdimlari ilkYapilanAdim;
    private IksirAdimlari sonYapilanAdim;

    public KazanYoneticisi kazanYoneticisi;
    public TarifKitabiYoneticisi tarifKitabiYoneticisi;

    private string hazirlananIksirAdi;

    public void IslemYap(string yapilanIslem)
    {
        if (yapilanIslem == "Sisele")
        {
            IksiriTamamla();
            return;
        }

        IksirAdimlari yeniAdim = new IksirAdimlari(yapilanIslem);

        if (ilkYapilanAdim == null)
        {
            ilkYapilanAdim = yeniAdim;
            sonYapilanAdim = yeniAdim;
        }
        else
        {
            sonYapilanAdim.sonraki = yeniAdim;
            sonYapilanAdim = yeniAdim;
        }

        Debug.Log("Yapilan islem: " + yapilanIslem);
    }

    private bool IslemlerDogruMu(IksirAdimlari beklenenIlkAdim)
    {
        if (beklenenIlkAdim == null)
        {
            return false;
        }

        IksirAdimlari beklenen = beklenenIlkAdim;
        IksirAdimlari yapilan = ilkYapilanAdim;

        while (beklenen != null && yapilan != null)
        {
            if (beklenen.islemAdi != yapilan.islemAdi)
            {
                return false;
            }

            beklenen = beklenen.sonraki;
            yapilan = yapilan.sonraki;
        }

        return beklenen == null && yapilan == null;
    }

    public void IksiriTamamla()
    {
        if (kazanYoneticisi == null || tarifKitabiYoneticisi == null)
        {
            Debug.LogError("Yonetici baglantilari eksik!");
            return;
        }

        if (kazanYoneticisi.KazanBosMu())
        {
            Debug.Log("Kazan bos!");
            return;
        }

        TarifDugumu kontrolEdilenTarif =
            tarifKitabiYoneticisi.IlkTarifiGetir();

        if (kontrolEdilenTarif == null)
        {
            Debug.LogError("Tarif listesi bos!");
            return;
        }

        hazirlananIksirAdi = "Hatali Iksir";

        while (kontrolEdilenTarif != null)
        {
            bool malzemelerDogru = kazanYoneticisi.MalzemelerDogruMu(
                kontrolEdilenTarif.gerekliMalzemeler);

            bool islemlerDogru = IslemlerDogruMu(
                kontrolEdilenTarif.ilkAdim);

            Debug.Log(kontrolEdilenTarif.tarifAdi
                + " | Malzemeler: " + malzemelerDogru
                + " | Islemler: " + islemlerDogru);

            if (malzemelerDogru && islemlerDogru)
            {
                hazirlananIksirAdi = kontrolEdilenTarif.tarifAdi;
                break;
            }

            kontrolEdilenTarif = kontrolEdilenTarif.sonraki;
        }

        Debug.Log("Uretilen iksir: " + hazirlananIksirAdi);

        kazanYoneticisi.KazaniTemizle();

        ilkYapilanAdim = null;
        sonYapilanAdim = null;
    }
}