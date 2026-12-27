using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class TarifKitabiYoneticisi : MonoBehaviour
{
    public GameObject tarifKitabi;
    public IksirYoneticisi iksirYoneticisi;
    [SerializeField] private OyunVerileri oyunVerileri;

    public TMP_Text tarifBasligi;
    public TMP_Text tarifMalzemeleri;
    public TMP_Text tarifIslemleri;
    public TMP_Text tarifAciklamasi;

    public Image tarifIksirGorseli;

    [HideInInspector] public Sprite gorunmezlikIksiri;
    [HideInInspector] public Sprite lanetCozucuIksir;
    [HideInInspector] public Sprite uykuIksiri;
    [HideInInspector] public Sprite saglikIksiri;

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
        if (oyunVerileri == null)
            oyunVerileri = OyunVerileri.Yukle();

        if (oyunVerileri == null || oyunVerileri.Tarifler == null)
        {
            Debug.LogError("Oyun veri asset'i bulunamadi!");
            return;
        }

        tarifler = new CiftBagliTarifListesi();

        foreach (TarifTanimi tanim in oyunVerileri.Tarifler)
        {
            if (tanim == null) continue;
            TarifEkle(tanim.TarifAdi, tanim.GerekliMalzemeler, tanim.Islemler);
        }

        aktifTarif = tarifler.IlkTarif;
        TarifiGuncelle();
    }

    public TarifTanimi TarifTaniminiGetir(string ad)
    {
        return oyunVerileri != null ? oyunVerileri.TarifiBul(ad) : null;
    }

    private string MalzemeGorunenAdi(string ad)
    {
        MalzemeTanimi tanim = oyunVerileri != null ?
            oyunVerileri.MalzemeyiBul(ad) : null;
        return tanim != null ? tanim.GorunenAd : MalzemeAdiIngilizce(ad);
    }

    private void TarifEkle(string ad, string[] malzemeler,
                           string[] islemler)
    {
        TarifDugumu yeniTarif = tarifler.Ekle(ad);

        yeniTarif.gerekliMalzemeler = (string[])malzemeler.Clone();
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

        if (tarifBasligi != null)
        {
            TarifTanimi tanim = TarifTaniminiGetir(aktifTarif.tarifAdi);
            tarifBasligi.text = tanim != null ?
                tanim.GorunenAd : IksirAdiIngilizce(aktifTarif.tarifAdi);
        }

        if (tarifMalzemeleri != null)
        {
            string malzemeMetni = "Ingredients\n\n";

            for (int i = 0;
                 i < aktifTarif.gerekliMalzemeler.Length;
                 i++)
            {
                malzemeMetni += "- " +
                    MalzemeGorunenAdi(
                        aktifTarif.gerekliMalzemeler[i]) + "\n";
            }

            tarifMalzemeleri.text = malzemeMetni;
        }

        if (tarifIslemleri != null)
        {
            string islemMetni = "Preparation\n\n";

            IksirAdimlari adim = aktifTarif.ilkAdim;

            int adimSayisi = 1;

            if (adim == null || adim.islemAdi != "Ezme")
            {
                islemMetni += adimSayisi +
                    ". Place all ingredients in the cauldron.\n\n";

                adimSayisi++;
            }

            while (adim != null)
            {
                switch (adim.islemAdi)
                {
                    case "Ezme":
                        islemMetni += adimSayisi +
                            ". Place all ingredients in the mortar.\n\n";

                        adimSayisi++;

                        islemMetni += adimSayisi +
                            ". Crush the ingredients with the pestle.\n\n";

                        adimSayisi++;

                        islemMetni += adimSayisi +
                            ". Collect the powder and drag it into the cauldron.\n\n";
                        break;

                    case "Karistirma":
                        islemMetni += adimSayisi +
                            ". Stir the mixture with the spoon.\n\n";
                        break;

                    case "Kaynatma":
                        islemMetni += adimSayisi +
                            ". Light the fire and boil the mixture.\n\n";
                        break;
                }

                adimSayisi++;
                adim = adim.sonraki;
            }

            islemMetni += adimSayisi +
                ". Bottle the finished potion.";

            tarifIslemleri.text = islemMetni;
        }

        IksirGorseliniGuncelle();
    }

    public static string IksirAdiIngilizce(string ad)
    {
        switch (ad)
        {
            case "Gorunmezlik Iksiri":
                return "Invisibility Potion";

            case "Lanet Cozucu Iksir":
                return "Curse-Breaking Potion";

            case "Uyku Iksiri":
                return "Sleep Potion";

            case "Saglik Iksiri":
                return "Healing Potion";

            case "Hatali Iksir":
                return "Failed Potion";

            default:
                return ad;
        }
    }

    public static string MalzemeAdiIngilizce(string ad)
    {
        switch (ad)
        {
            case "Gece Zambagi":
                return "Night Lily";

            case "Karga Tuyu":
                return "Raven Feather";

            case "Peri Tozu":
                return "Fairy Dust";

            case "Kaya Tuzu":
                return "Rock Salt";

            case "Ejderha Pulu":
                return "Dragon Scale";

            case "Lavanta":
                return "Lavender";

            case "Mantar":
                return "Mushroom";

            case "Sifali Ot":
                return "Healing Herb";

            default:
                return ad;
        }
    }

    private void IksirGorseliniGuncelle()
    {
        TarifTanimi tanim = TarifTaniminiGetir(aktifTarif.tarifAdi);
        Sprite gorsel = tanim != null ? tanim.Gorsel : null;
        string aciklama = tanim != null ? tanim.Aciklama : "";

        if (tarifIksirGorseli != null)
        {
            tarifIksirGorseli.sprite = gorsel;
            tarifIksirGorseli.enabled = gorsel != null;
        }

        if (tarifAciklamasi != null)
            tarifAciklamasi.text = aciklama;
    }
}
