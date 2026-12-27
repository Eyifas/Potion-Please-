using System;

public sealed class KazanModeli<T> where T : class
{
    private readonly DiziYigini<T> malzemeler = new DiziYigini<T>();

    public bool BosMu => malzemeler.ElemanSayisi == 0;

    public void Ekle(T malzeme)
    {
        if (malzeme != null) malzemeler.Ekle(malzeme);
    }

    public bool SonMalzemeyiGeriAl(Func<T, bool> kabulEt)
    {
        if (BosMu || kabulEt == null) return false;
        T malzeme = malzemeler.SonElemaniGetir();
        if (!kabulEt(malzeme)) return false;

        malzemeler.Cikar();
        return true;
    }

    public bool MalzemelerDogruMu(string[] gerekliMalzemeler, Func<T, string> adGetir)
    {
        if (gerekliMalzemeler == null || adGetir == null ||
            malzemeler.ElemanSayisi != gerekliMalzemeler.Length)
            return false;

        bool[] eslesenler = new bool[gerekliMalzemeler.Length];

        for (int j = 0; j < malzemeler.ElemanSayisi; j++)
        {
            string ad = adGetir(malzemeler.ElemaniGetir(j));
            if (ad == null) return false;

            bool bulundu = false;

            for (int i = 0; i < gerekliMalzemeler.Length; i++)
            {
                if (!eslesenler[i] && ad == gerekliMalzemeler[i])
                {
                    eslesenler[i] = true;
                    bulundu = true;
                    break;
                }
            }
            if (!bulundu) return false;
        }

        return true;
    }

    public void Temizle()
    {
        malzemeler.Temizle();
    }
}
