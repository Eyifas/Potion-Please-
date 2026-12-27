using System;

public sealed class HavanModeli<T> where T : class
{
    private readonly DiziYigini<T> malzemeler = new DiziYigini<T>();

    public bool Ezildi { get; private set; }
    public bool Eziliyor { get; private set; }

    public bool Ekle(T malzeme, int kapasite)
    {
        if (malzeme == null || Ezildi || Eziliyor ||
            malzemeler.ElemanSayisi >= kapasite)
            return false;

        malzemeler.Ekle(malzeme);
        return true;
    }

    public bool EzmeyiBaslat()
    {
        if (malzemeler.ElemanSayisi == 0 || Ezildi || Eziliyor)
            return false;

        Eziliyor = true;
        return true;
    }

    public bool MalzemeyiEz()
    {
        Eziliyor = false;
        if (malzemeler.ElemanSayisi == 0) return false;
        Ezildi = true;
        return true;
    }

    public void EzmeyiIptalEt()
    {
        Eziliyor = false;
    }

    public T[] TozIceriginiGetir()
    {
        if (!Ezildi || Eziliyor) return null;

        T[] icerik = new T[malzemeler.ElemanSayisi];
        for (int i = 0; i < icerik.Length; i++)
            icerik[i] = malzemeler.ElemaniGetir(i);
        return icerik;
    }

    public void TozAlindi()
    {
        malzemeler.Temizle();
        Ezildi = false;
        Eziliyor = false;
    }

    public bool SonMalzemeyiGeriAl(Func<T, bool> kabulEt)
    {
        if (Ezildi || Eziliyor || malzemeler.ElemanSayisi == 0 || kabulEt == null)
            return false;

        if (!kabulEt(malzemeler.SonElemaniGetir()))
            return false;

        malzemeler.Cikar();
        return true;
    }
}
