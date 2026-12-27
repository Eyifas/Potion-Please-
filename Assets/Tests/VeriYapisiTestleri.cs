using System;
using NUnit.Framework;

public class VeriYapisiTestleri
{
    [Test]
    public void Yigin_SonGirenIlkCikar()
    {
        DiziYigini<int> yigin = new DiziYigini<int>();

        yigin.Ekle(1);
        yigin.Ekle(2);
        yigin.Ekle(3);

        Assert.AreEqual(3, yigin.Cikar());
        Assert.AreEqual(2, yigin.Cikar());
        Assert.AreEqual(1, yigin.Cikar());
    }

    [Test]
    public void Yigin_KapasiteBuyutme()
    {
        DiziYigini<int> yigin = new DiziYigini<int>();

        for (int i = 0; i < 20; i++)
        {
            yigin.Ekle(i);
        }

        Assert.AreEqual(20, yigin.ElemanSayisi);
        Assert.AreEqual(19, yigin.Cikar());
    }

    [Test]
    public void Yigin_BosKontrolu()
    {
        DiziYigini<int> yigin = new DiziYigini<int>();

        Assert.Throws<InvalidOperationException>(
            () => yigin.Cikar()
        );
    }

    [Test]
    public void Yigin_Temizleme()
    {
        DiziYigini<int> yigin = new DiziYigini<int>();

        yigin.Ekle(1);
        yigin.Ekle(2);
        yigin.Temizle();

        Assert.AreEqual(0, yigin.ElemanSayisi);
    }

    [Test]
    public void Kuyruk_IlkGirenIlkCikar()
    {
        DaireselKuyruk<int> kuyruk =
            new DaireselKuyruk<int>();

        kuyruk.Ekle(1);
        kuyruk.Ekle(2);
        kuyruk.Ekle(3);

        Assert.AreEqual(1, kuyruk.Cikar());
        Assert.AreEqual(2, kuyruk.Cikar());
        Assert.AreEqual(3, kuyruk.Cikar());
    }

    [Test]
    public void Kuyruk_DaireselGecisVeKapasite()
    {
        DaireselKuyruk<int> kuyruk =
            new DaireselKuyruk<int>();

        kuyruk.Ekle(1);
        kuyruk.Ekle(2);
        kuyruk.Ekle(3);
        kuyruk.Ekle(4);

        kuyruk.Cikar();
        kuyruk.Cikar();

        kuyruk.Ekle(5);
        kuyruk.Ekle(6);
        kuyruk.Ekle(7);

        for (int i = 3; i <= 7; i++)
        {
            Assert.AreEqual(i, kuyruk.Cikar());
        }
    }

    [Test]
    public void Kuyruk_BosKontrolu()
    {
        DaireselKuyruk<int> kuyruk =
            new DaireselKuyruk<int>();

        Assert.Throws<InvalidOperationException>(
            () => kuyruk.Cikar()
        );
    }

    [Test]
    public void CiftBagliListe_ReferansKontrolu()
    {
        CiftBagliTarifListesi liste =
            new CiftBagliTarifListesi();

        TarifDugumu tarif1 = liste.Ekle("Saglik");
        TarifDugumu tarif2 = liste.Ekle("Guc");

        Assert.AreEqual(tarif2, tarif1.sonraki);
        Assert.AreEqual(tarif1, tarif2.onceki);

        Assert.AreEqual(tarif1, liste.IlkTarif);
        Assert.AreEqual(tarif2, liste.SonTarif);

        Assert.AreEqual(2, liste.ElemanSayisi);
        Assert.IsNull(tarif1.onceki);
        Assert.IsNull(tarif2.sonraki);
    }

    [Test]
    public void TekBagliListe_AdimBaglantilari()
    {
        IksirAdimlari adim1 = new IksirAdimlari("Ezme");
        IksirAdimlari adim2 = new IksirAdimlari("Karistirma");
        IksirAdimlari adim3 = new IksirAdimlari("Kaynatma");

        adim1.sonraki = adim2;
        adim2.sonraki = adim3;

        Assert.AreEqual(adim2, adim1.sonraki);
        Assert.AreEqual(adim3, adim2.sonraki);
        Assert.IsNull(adim3.sonraki);
    }

    [Test]
    public void OncelikKuyrugu_OnceligeGoreCikar()
    {
        OncelikKuyrugu<string> kuyruk =
            new OncelikKuyrugu<string>();

        kuyruk.Ekle("Kurt Adam", 2);
        kuyruk.Ekle("Vampir", 1);
        kuyruk.Ekle("Koylu", 3);

        Assert.AreEqual("Vampir", kuyruk.IlkElemaniGetir());
        Assert.AreEqual(3, kuyruk.ElemanSayisi);

        Assert.AreEqual("Vampir", kuyruk.Cikar());
        Assert.AreEqual("Kurt Adam", kuyruk.Cikar());
        Assert.AreEqual("Koylu", kuyruk.Cikar());
    }

    [Test]
    public void OncelikKuyrugu_EsitOncelikteFIFO()
    {
        OncelikKuyrugu<string> kuyruk =
            new OncelikKuyrugu<string>();

        kuyruk.Ekle("Vampir", 1);
        kuyruk.Ekle("Koylu", 1);
        kuyruk.Ekle("Kurt Adam", 1);

        Assert.AreEqual("Vampir", kuyruk.Cikar());
        Assert.AreEqual("Koylu", kuyruk.Cikar());
        Assert.AreEqual("Kurt Adam", kuyruk.Cikar());
    }

    [Test]
    public void OncelikKuyrugu_KapasiteBuyutme()
    {
        OncelikKuyrugu<int> kuyruk =
            new OncelikKuyrugu<int>();

        for (int i = 20; i > 0; i--)
        {
            kuyruk.Ekle(i, i);
        }

        Assert.AreEqual(20, kuyruk.ElemanSayisi);

        for (int i = 1; i <= 20; i++)
        {
            Assert.AreEqual(i, kuyruk.Cikar());
        }

        Assert.AreEqual(0, kuyruk.ElemanSayisi);
    }

    [Test]
    public void OncelikKuyrugu_BosKontrolu()
    {
        OncelikKuyrugu<int> kuyruk =
            new OncelikKuyrugu<int>();

        Assert.Throws<InvalidOperationException>(
            () => kuyruk.Cikar()
        );

        Assert.Throws<InvalidOperationException>(
            () => kuyruk.IlkElemaniGetir()
        );
    }
}