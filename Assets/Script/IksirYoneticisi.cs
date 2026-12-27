using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class IksirYoneticisi : MonoBehaviour
{
    private IksirAdimlari ilkYapilanAdim;
    private IksirAdimlari sonYapilanAdim;

    public KazanYoneticisi kazanYoneticisi;
    public TarifKitabiYoneticisi tarifKitabiYoneticisi;

    public Image hazirIksirGorseli;
    public TMP_Text hazirIksirYazisi;

    [Header("Iksir Gorselleri")]
    public Sprite uykuIksiriGorseli;
    public Sprite saglikIksiriGorseli;
    public Sprite gorunmezlikIksiriGorseli;
    public Sprite lanetCozucuIksirGorseli;
    public Sprite hataliIksirGorseli;

    private string hazirlananIksirAdi;

    private void Start()
    {
        HazirIksiriGuncelle();
    }

    public void IslemYap(string yapilanIslem)
    {
        if (yapilanIslem == "Sisele")
        {
            IksiriTamamla();
            return;
        }

        if (kazanYoneticisi == null || kazanYoneticisi.KazanBosMu())
        {
            Debug.Log("Kazan bos!");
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

        if (!string.IsNullOrEmpty(hazirlananIksirAdi))
        {
            Debug.Log("Once hazir iksiri teslim et!");
            return;
        }

        if (kazanYoneticisi.KazanBosMu())
        {
            IslemleriSifirla();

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
            bool malzemelerDogru =
                kazanYoneticisi.MalzemelerDogruMu(
                    kontrolEdilenTarif.gerekliMalzemeler);

            bool islemlerDogru =
                IslemlerDogruMu(kontrolEdilenTarif.ilkAdim);

            if (malzemelerDogru && islemlerDogru)
            {
                hazirlananIksirAdi = kontrolEdilenTarif.tarifAdi;
                break;
            }

            kontrolEdilenTarif = kontrolEdilenTarif.sonraki;
        }

        Debug.Log("Uretilen iksir: " + hazirlananIksirAdi);

        kazanYoneticisi.KazaniTemizle();
        IslemleriSifirla();
        HazirIksiriGuncelle();
    }

    public void IslemleriSifirla()
    {
        ilkYapilanAdim = null;
        sonYapilanAdim = null;
    }

    public string HazirIksiriAl()
    {
        string alinanIksir = hazirlananIksirAdi;

        hazirlananIksirAdi = null;

        HazirIksiriGuncelle();

        return alinanIksir;
    }

    private void HazirIksiriGuncelle()
    {
        bool iksirVar =
            !string.IsNullOrEmpty(hazirlananIksirAdi);

        if (hazirIksirGorseli != null)
        {
            Sprite secilenGorsel = null;

            switch (hazirlananIksirAdi)
            {
                case "Uyku Iksiri":
                    secilenGorsel = uykuIksiriGorseli;
                    break;

                case "Saglik Iksiri":
                    secilenGorsel = saglikIksiriGorseli;
                    break;

                case "Gorunmezlik Iksiri":
                    secilenGorsel = gorunmezlikIksiriGorseli;
                    break;

                case "Lanet Cozucu Iksir":
                    secilenGorsel = lanetCozucuIksirGorseli;
                    break;

                case "Hatali Iksir":
                    secilenGorsel = hataliIksirGorseli;
                    break;
            }

            hazirIksirGorseli.sprite = secilenGorsel;
            hazirIksirGorseli.enabled =
                iksirVar && secilenGorsel != null;
        }

        if (hazirIksirYazisi != null)
        {
            hazirIksirYazisi.text =
                iksirVar ? hazirlananIksirAdi : "Hazir iksir yok";
        }
    }
}