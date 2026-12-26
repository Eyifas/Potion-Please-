using System;

public class DiziYigini<T>
{
    private T[] elemanlar = new T[8];

    public int ElemanSayisi { get; private set; }

    public void Ekle(T yeniEleman)
    {
        if (ElemanSayisi == elemanlar.Length)
        {
            KapasiteyiBuyut();
        }

        elemanlar[ElemanSayisi] = yeniEleman;
        ElemanSayisi++;
    }

    public T SonElemaniGetir()
    {
        if (ElemanSayisi == 0)
        {
            throw new InvalidOperationException("Yigin bos!");
        }

        return elemanlar[ElemanSayisi - 1];
    }

    public T Cikar()
    {
        T sonEleman = SonElemaniGetir();

        ElemanSayisi--;
        elemanlar[ElemanSayisi] = default(T);

        return sonEleman;
    }

    public T ElemaniGetir(int indeks)
    {
        if (indeks < 0 || indeks >= ElemanSayisi)
        {
            throw new ArgumentOutOfRangeException(nameof(indeks));
        }

        return elemanlar[indeks];
    }

    public void Temizle()
    {
        for (int i = 0; i < ElemanSayisi; i++)
        {
            elemanlar[i] = default(T);
        }

        ElemanSayisi = 0;
    }

    private void KapasiteyiBuyut()
    {
        T[] yeniDizi = new T[elemanlar.Length * 2];

        for (int i = 0; i < ElemanSayisi; i++)
        {
            yeniDizi[i] = elemanlar[i];
        }

        elemanlar = yeniDizi;
    }
}