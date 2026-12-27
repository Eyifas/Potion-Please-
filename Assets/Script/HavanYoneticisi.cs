using UnityEngine;

public class HavanYoneticisi : MonoBehaviour
{
    private readonly HavanModeli<Malzeme> model = new HavanModeli<Malzeme>();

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


    private void Start()
    {
        HavaniGuncelle();
    }

    public bool HavanaMalzemeEkle(Malzeme yeniMalzeme)
    {
        return yeniMalzeme != null && !yeniMalzeme.TozMu() &&
            model.Ekle(yeniMalzeme, havanKapasitesi);
    }

    public bool EzmeyiBaslat() => model.EzmeyiBaslat();

    public void MalzemeyiEz()
    {
        if (model.MalzemeyiEz())
        {
            HavaniGuncelle();
            Debug.Log("Malzemeler ezildi!");
        }
    }

    public void EzmeyiIptalEt() => model.EzmeyiIptalEt();

    public void TozuAl()
    {
        if (envanterYoneticisi == null) return;
        Malzeme[] icerik = model.TozIceriginiGetir();
        if (icerik == null) return;

        GameObject tozObjesi = new GameObject("Ezilmis Karisim");
        tozObjesi.transform.SetParent(transform, false);
        Malzeme toz = tozObjesi.AddComponent<Malzeme>();
        toz.malzemeAdi = "Ezilmis Karisim";
        toz.malzemeGorseli = tozGorseli;
        toz.tozIcerigi = icerik;

        if (envanterYoneticisi.MalzemeEkle(toz))
        {
            model.TozAlindi();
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
        if (envanterYoneticisi != null)
            model.SonMalzemeyiGeriAl(envanterYoneticisi.MalzemeEkle);
    }

    private void HavaniGuncelle()
    {
        if (havanGorseli != null)
        {
            havanGorseli.sprite =
                model.Ezildi ? doluHavan : bosHavan;
        }

        if (havanOnKatmanGorseli != null)
        {
            havanOnKatmanGorseli.sprite =
                model.Ezildi ? doluHavanOnKatman : bosHavanOnKatman;
        }
    }
}