using System;

public sealed class EnvanterModeli<T> where T : class
{
    private readonly T[] malzemeler;
    private readonly Func<T, bool> bosMu;

    public int Kapasite => malzemeler.Length;

    public EnvanterModeli(int kapasite, Func<T, bool> bosMu)
    {
        malzemeler = new T[kapasite];
        this.bosMu = bosMu;
    }

    public bool Ekle(T yeniMalzeme)
    {
        if (bosMu(yeniMalzeme)) return false;

        for (int i = 0; i < malzemeler.Length; i++)
        {
            if (bosMu(malzemeler[i]))
            {
                malzemeler[i] = yeniMalzeme;
                return true;
            }
        }
        return false;
    }

    public bool Cikar(int indeks)
    {
        if (indeks < 0 || indeks >= malzemeler.Length ||
            bosMu(malzemeler[indeks])) return false;

        malzemeler[indeks] = null;
        return true;
    }

    public T Getir(int indeks)
    {
        return indeks >= 0 && indeks < malzemeler.Length
            ? malzemeler[indeks] : null;
    }
}
