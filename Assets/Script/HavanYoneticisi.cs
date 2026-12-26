using UnityEngine;

public class HavanYoneticisi : MonoBehaviour
{
    private DiziYigini<Malzeme> havandakiMalzemeler =
        new DiziYigini<Malzeme>();

    public KazanYoneticisi kazanYoneticisi;
    public IksirYoneticisi iksirYoneticisi;
    public EnvanterYoneticisi envanterYoneticisi;

    public int havanKapasitesi = 6;

    public bool HavanaMalzemeEkle(Malzeme yeniMalzeme)
    {
        if (yeniMalzeme == null ||
            havandakiMalzemeler.ElemanSayisi >= havanKapasitesi)
        {
            return false;
        }

        havandakiMalzemeler.Ekle(yeniMalzeme);

        Debug.Log("Havandaki malzeme sayisi: " +
            havandakiMalzemeler.ElemanSayisi);

        return true;
    }

    public void MalzemeyiEz()
    {
        if (havandakiMalzemeler.ElemanSayisi == 0)
        {
            Debug.Log("Havan bos!");
            return;
        }

        if (kazanYoneticisi == null || iksirYoneticisi == null)
        {
            Debug.LogError("Havan baglantilari eksik!");
            return;
        }

        for (int i = 0; i < havandakiMalzemeler.ElemanSayisi; i++)
        {
            kazanYoneticisi.KazanaMalzemeEkle(
                havandakiMalzemeler.ElemaniGetir(i)
            );
        }

        havandakiMalzemeler.Temizle();

        iksirYoneticisi.IslemYap("Ezme");

        Debug.Log("Malzemeler ezildi ve kazana aktarildi!");
    }

   public void SonMalzemeyiGeriAl()
   {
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
}