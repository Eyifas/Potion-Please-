using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class TarifKitabiYoneticisi : MonoBehaviour
{
    public GameObject tarifKitabi;
    public IksirYoneticisi iksirYoneticisi;

    public TMP_Text tarifBasligi;
    public TMP_Text tarifMalzemeleri;
    public TMP_Text tarifIslemleri;
    public TMP_Text tarifAciklamasi;

    public Image tarifIksirGorseli;

    public Sprite gorunmezlikIksiri;
    public Sprite lanetCozucuIksir;
    public Sprite uykuIksiri;
    public Sprite saglikIksiri;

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

        if (tarifBasligi != null)
        {
            tarifBasligi.text =
                IksirAdiIngilizce(aktifTarif.tarifAdi);
        }

        if (tarifMalzemeleri != null)
        {
            string malzemeMetni = "Ingredients\n\n";

            for (int i = 0;
                 i < aktifTarif.gerekliMalzemeler.Length;
                 i++)
            {
                malzemeMetni += "- " +
                    MalzemeAdiIngilizce(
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
        Sprite gorsel = null;
        string aciklama = "";

        switch (aktifTarif.tarifAdi)
        {
            case "Gorunmezlik Iksiri":

                gorsel = gorunmezlikIksiri;

                aciklama =
                    "Perfect for avoiding awkward conversations.";

                break;

            case "Lanet Cozucu Iksir":

                gorsel = lanetCozucuIksir;

                aciklama =
                    "Because not every curse is a family tradition.";

                break;

            case "Uyku Iksiri":

                gorsel = uykuIksiri;

                aciklama =
                    "Even creatures of the night need their beauty sleep.";

                break;

            case "Saglik Iksiri":

                gorsel = saglikIksiri;

                aciklama =
                    "For wounds, bruises and unfortunate full moons.";

                break;
        }

        if (tarifIksirGorseli != null)
        {
            tarifIksirGorseli.sprite = gorsel;
            tarifIksirGorseli.enabled = gorsel != null;
        }

        if (tarifAciklamasi != null)
        {
            tarifAciklamasi.text = aciklama;
        }
    }
}