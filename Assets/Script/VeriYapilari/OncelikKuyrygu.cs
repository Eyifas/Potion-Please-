using System;

public class OncelikKuyrugu<T>
{
    private struct Dugum
    {
        public T deger;
        public int oncelik;
        public long eklemeSirasi;
    }

    private Dugum[] dugumler = new Dugum[4];

    private int elemanSayisi;
    private long siradakiNumara;

    public int ElemanSayisi
    {
        get { return elemanSayisi; }
    }

    public void Ekle(T yeniDeger, int oncelik)
    {
        if (elemanSayisi == dugumler.Length)
        {
            KapasiteBuyut();
        }

        Dugum yeniDugum = new Dugum
        {
            deger = yeniDeger,
            oncelik = oncelik,
            eklemeSirasi = siradakiNumara++
        };

        int indeks = elemanSayisi;

        dugumler[indeks] = yeniDugum;

        elemanSayisi++;

        YukariTasi(indeks);
    }

    public T IlkElemaniGetir()
    {
        if (elemanSayisi == 0)
        {
            throw new InvalidOperationException("Kuyruk bos!");
        }

        return dugumler[0].deger;
    }

    public T Cikar()
    {
        if (elemanSayisi == 0)
        {
            throw new InvalidOperationException("Kuyruk bos!");
        }

        T cikarilanDeger = dugumler[0].deger;

        elemanSayisi--;

        dugumler[0] = dugumler[elemanSayisi];
        dugumler[elemanSayisi] = default(Dugum);

        if (elemanSayisi > 0)
        {
            AsagiTasi(0);
        }

        return cikarilanDeger;
    }

    private void YukariTasi(int indeks)
    {
        while (indeks > 0)
        {
            int ebeveyn = (indeks - 1) / 2;

            if (!DahaOncelikliMi(indeks, ebeveyn))
            {
                break;
            }

            YerDegistir(indeks, ebeveyn);

            indeks = ebeveyn;
        }
    }

    private void AsagiTasi(int indeks)
    {
        while (true)
        {
            int sol = indeks * 2 + 1;
            int sag = indeks * 2 + 2;

            int enOncelikli = indeks;

            if (sol < elemanSayisi &&
                DahaOncelikliMi(sol, enOncelikli))
            {
                enOncelikli = sol;
            }

            if (sag < elemanSayisi &&
                DahaOncelikliMi(sag, enOncelikli))
            {
                enOncelikli = sag;
            }

            if (enOncelikli == indeks)
            {
                break;
            }

            YerDegistir(indeks, enOncelikli);

            indeks = enOncelikli;
        }
    }

    private bool DahaOncelikliMi(int birinci, int ikinci)
    {
        if (dugumler[birinci].oncelik ==
            dugumler[ikinci].oncelik)
        {
            return dugumler[birinci].eklemeSirasi <
                   dugumler[ikinci].eklemeSirasi;
        }

        return dugumler[birinci].oncelik <
               dugumler[ikinci].oncelik;
    }

    private void YerDegistir(int birinci, int ikinci)
    {
        Dugum gecici = dugumler[birinci];

        dugumler[birinci] = dugumler[ikinci];
        dugumler[ikinci] = gecici;
    }

    private void KapasiteBuyut()
    {
        Dugum[] yeniDizi = new Dugum[dugumler.Length * 2];

        for (int i = 0; i < elemanSayisi; i++)
        {
            yeniDizi[i] = dugumler[i];
        }

        dugumler = yeniDizi;
    }
}