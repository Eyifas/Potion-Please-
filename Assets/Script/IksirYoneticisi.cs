using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class IksirYoneticisi : MonoBehaviour
{
    private readonly IksirSimulasyonu simulasyon = new IksirSimulasyonu();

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

    private string hazirlananIksirAdi => simulasyon.HazirlananIksirAdi;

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

        simulasyon.IslemEkle(yapilanIslem);
        Debug.Log("Yapilan islem: " + yapilanIslem);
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

        simulasyon.IksiriOlustur(kontrolEdilenTarif,
            kazanYoneticisi.MalzemelerDogruMu);

        Debug.Log("Uretilen iksir: " + hazirlananIksirAdi);

        kazanYoneticisi.KazaniTemizle();
        IslemleriSifirla();
        HazirIksiriGuncelle();
    }

    public void IslemleriSifirla() => simulasyon.IslemleriSifirla();

    public string HazirIksiriAl()
    {
        string alinanIksir = simulasyon.HazirIksiriAl();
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