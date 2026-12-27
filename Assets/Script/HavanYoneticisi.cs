using UnityEngine;

public class HavanYoneticisi : MonoBehaviour
{
    private DiziYigini<Malzeme> havandakiMalzemeler =
        new DiziYigini<Malzeme>();

    public KazanYoneticisi kazanYoneticisi;
    public IksirYoneticisi iksirYoneticisi;
    public EnvanterYoneticisi envanterYoneticisi;

    public int havanKapasitesi = 6;

    public SpriteRenderer havanGorseli;
    public SpriteRenderer havanOnKatmanGorseli;

    public Sprite bosHavan;
    public Sprite doluHavan;

    public Sprite bosHavanOnKatman;
    public Sprite doluHavanOnKatman;

    public Sprite tozGorseli;

    private bool ezildi;
    private bool eziliyor;

    private void Start()
    {
        HavaniGuncelle();
    }

    public bool HavanaMalzemeEkle(Malzeme yeniMalzeme)
    {
        if (yeniMalzeme == null ||
            yeniMalzeme.TozMu() ||
            ezildi ||
            eziliyor ||
            havandakiMalzemeler.ElemanSayisi >= havanKapasitesi)
        {
            return false;
        }

        havandakiMalzemeler.Ekle(yeniMalzeme);

        return true;
    }

    public bool EzmeyiBaslat()
    {
        if (havandakiMalzemeler.ElemanSayisi == 0 ||
            ezildi || eziliyor)
        {
            return false;
        }

        eziliyor = true;

        return true;
    }

    public void MalzemeyiEz()
    {
        eziliyor = false;

        if (havandakiMalzemeler.ElemanSayisi == 0)
        {
            return;
        }

        ezildi = true;

        HavaniGuncelle();

        Debug.Log("Malzemeler ezildi!");
    }

    public void EzmeyiIptalEt()
    {
        eziliyor = false;
    }

    public void TozuAl()
    {
        if (!ezildi || eziliyor ||
            envanterYoneticisi == null)
        {
            return;
        }

        GameObject tozObjesi = new GameObject("Ezilmis Karisim");

        tozObjesi.transform.SetParent(transform, false);

        Malzeme toz = tozObjesi.AddComponent<Malzeme>();

        toz.malzemeAdi = "Ezilmis Karisim";
        toz.malzemeGorseli = tozGorseli;

        toz.tozIcerigi =
            new Malzeme[havandakiMalzemeler.ElemanSayisi];

        for (int i = 0; i < havandakiMalzemeler.ElemanSayisi; i++)
        {
            toz.tozIcerigi[i] =
                havandakiMalzemeler.ElemaniGetir(i);
        }

        if (envanterYoneticisi.MalzemeEkle(toz))
        {
            havandakiMalzemeler.Temizle();

            ezildi = false;

            HavaniGuncelle();

            Debug.Log("Toz envantere eklendi!");
        }
        else
        {
            Destroy(tozObjesi);

            Debug.Log("Envanter dolu!");
        }
    }

    public bool TozuKazanaAktar(Malzeme toz)
    {
        if (toz == null || !toz.TozMu() ||
            kazanYoneticisi == null ||
            iksirYoneticisi == null)
        {
            return false;
        }

        foreach (Malzeme malzeme in toz.tozIcerigi)
        {
            if (malzeme == null)
            {
                return false;
            }
        }

        foreach (Malzeme malzeme in toz.tozIcerigi)
        {
            kazanYoneticisi.KazanaMalzemeEkle(malzeme);
        }

        iksirYoneticisi.IslemYap("Ezme");

        return true;
    }

    public void SonMalzemeyiGeriAl()
    {
        if (ezildi || eziliyor ||
            envanterYoneticisi == null)
        {
            return;
        }

        if (havandakiMalzemeler.ElemanSayisi > 0)
        {
            Malzeme sonMalzeme =
                havandakiMalzemeler.SonElemaniGetir();

            if (envanterYoneticisi.MalzemeEkle(sonMalzeme))
            {
                havandakiMalzemeler.Cikar();
            }
        }
    }

    private void HavaniGuncelle()
    {
        if (havanGorseli != null)
        {
            havanGorseli.sprite =
                ezildi ? doluHavan : bosHavan;
        }

        if (havanOnKatmanGorseli != null)
        {
            havanOnKatmanGorseli.sprite =
                ezildi ? doluHavanOnKatman : bosHavanOnKatman;
        }
    }
}