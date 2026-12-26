using System;

public class DaireselKuyruk<T>
{
    private T[] elemanlar = new T[4];

    private int basIndeks = 0;
    private int sonIndeks = 0;

    public int ElemanSayisi { get; private set; }

    public void Ekle(T yeniEleman)
    {
        if (ElemanSayisi == elemanlar.Length)
        {
            KapasiteyiBuyut();
        }

        elemanlar[sonIndeks] = yeniEleman;

        sonIndeks = (sonIndeks + 1) % elemanlar.Length;

        ElemanSayisi++;
    }

    public T IlkElemaniGetir()
    {
        if (ElemanSayisi == 0)
        {
            throw new InvalidOperationException("Kuyruk bos!");
        }

        return elemanlar[basIndeks];
    }

    public T Cikar()
    {
        T ilkEleman = IlkElemaniGetir();

        elemanlar[basIndeks] = default(T);

        basIndeks = (basIndeks + 1) % elemanlar.Length;

        ElemanSayisi--;

        return ilkEleman;
    }

    private void KapasiteyiBuyut()
    {
        T[] yeniDizi = new T[elemanlar.Length * 2];

        for (int i = 0; i < ElemanSayisi; i++)
        {
            yeniDizi[i] =
                elemanlar[(basIndeks + i) % elemanlar.Length];
        }

        elemanlar = yeniDizi;

        basIndeks = 0;
        sonIndeks = ElemanSayisi;
    }
}