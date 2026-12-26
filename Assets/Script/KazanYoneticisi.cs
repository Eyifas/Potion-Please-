using UnityEngine;

public class KazanYoneticisi : MonoBehaviour
{
    private DiziYigini<Malzeme> kazandakiMalzemeler =
        new DiziYigini<Malzeme>();

    public EnvanterYoneticisi envanterYoneticisi;
    public IksirYoneticisi iksirYoneticisi;

    public void KazanaMalzemeEkle(Malzeme yeniMalzeme)
    {
        if (yeniMalzeme != null)
        {
            kazandakiMalzemeler.Ekle(yeniMalzeme);
        }
    }

    public void SonMalzemeyiGeriAl()
    {
        if (kazandakiMalzemeler.ElemanSayisi > 0)
        {
            Malzeme sonMalzeme =
                kazandakiMalzemeler.SonElemaniGetir();

            bool eklendi =
                envanterYoneticisi.MalzemeEkle(sonMalzeme);

            if (eklendi)
            {
                kazandakiMalzemeler.Cikar();

                if (iksirYoneticisi != null)
                {
                    iksirYoneticisi.IslemleriSifirla();
                }
            }
        }
    }

    public bool MalzemelerDogruMu(string[] gerekliMalzemeler)
    {
        if (gerekliMalzemeler == null ||
            kazandakiMalzemeler.ElemanSayisi != gerekliMalzemeler.Length)
        {
            return false;
        }

        bool[] eslesenler = new bool[gerekliMalzemeler.Length];

        for (int j = 0; j < kazandakiMalzemeler.ElemanSayisi; j++)
        {
            Malzeme malzeme =
                kazandakiMalzemeler.ElemaniGetir(j);

            if (malzeme == null)
            {
                return false;
            }

            bool bulundu = false;

            for (int i = 0; i < gerekliMalzemeler.Length; i++)
            {
                if (!eslesenler[i] &&
                    malzeme.malzemeAdi == gerekliMalzemeler[i])
                {
                    eslesenler[i] = true;
                    bulundu = true;
                    break;
                }
            }

            if (!bulundu)
            {
                return false;
            }
        }

        return true;
    }

    public void KazaniTemizle()
    {
        kazandakiMalzemeler.Temizle();
    }

    public bool KazanBosMu()
    {
        return kazandakiMalzemeler.ElemanSayisi == 0;
    }
}