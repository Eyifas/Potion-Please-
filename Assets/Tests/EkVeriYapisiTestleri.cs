using System;
using NUnit.Framework;

public class EkVeriYapisiTestleri
{
    [Test]
    public void Yigin_ElemanSayisiEklemeCikarmadaDegisir()
    {
        DiziYigini<int> yigin = new DiziYigini<int>();
        Assert.AreEqual(0, yigin.ElemanSayisi);

        yigin.Ekle(10);
        yigin.Ekle(20);
        Assert.AreEqual(2, yigin.ElemanSayisi);

        Assert.AreEqual(20, yigin.Cikar());
        Assert.AreEqual(1, yigin.ElemanSayisi);
        Assert.AreEqual(10, yigin.Cikar());
        Assert.AreEqual(0, yigin.ElemanSayisi);
    }

    [Test]
    public void Yigin_SonElemanaBakmakYiginiDegistirmez()
    {
        DiziYigini<int> yigin = new DiziYigini<int>();
        yigin.Ekle(10);
        yigin.Ekle(20);

        Assert.AreEqual(20, yigin.SonElemaniGetir());
        Assert.AreEqual(20, yigin.SonElemaniGetir());
        Assert.AreEqual(2, yigin.ElemanSayisi);
        Assert.AreEqual(20, yigin.Cikar());
    }

    [Test]
    public void Yigin_IndeksleOkumaElemanlariKorur()
    {
        DiziYigini<string> yigin = new DiziYigini<string>();
        yigin.Ekle("Mantar");
        yigin.Ekle("Lavanta");
        yigin.Ekle("Kaya Tuzu");

        Assert.AreEqual("Mantar", yigin.ElemaniGetir(0));
        Assert.AreEqual("Lavanta", yigin.ElemaniGetir(1));
        Assert.AreEqual("Kaya Tuzu", yigin.ElemaniGetir(2));
        Assert.AreEqual(3, yigin.ElemanSayisi);
        Assert.AreEqual("Kaya Tuzu", yigin.Cikar());
    }

    [Test]
    public void Yigin_TemizliktenSonraTekrarKullanilabilir()
    {
        DiziYigini<int> yigin = new DiziYigini<int>();
        yigin.Ekle(10);
        yigin.Ekle(20);
        yigin.Temizle();
        yigin.Temizle();

        yigin.Ekle(30);
        yigin.Ekle(40);

        Assert.AreEqual(40, yigin.Cikar());
        Assert.AreEqual(30, yigin.Cikar());
        Assert.AreEqual(0, yigin.ElemanSayisi);
    }

    [Test]
    public void Yigin_BuyuduktenSonraTumElemanlarKorunur()
    {
        DiziYigini<int> yigin = new DiziYigini<int>();
        for (int i = 0; i < 128; i++)
            yigin.Ekle(i);

        Assert.AreEqual(128, yigin.ElemanSayisi);

        for (int i = 127; i >= 0; i--)
            Assert.AreEqual(i, yigin.Cikar());

        Assert.AreEqual(0, yigin.ElemanSayisi);
    }

    [Test]
    public void Kuyruk_IlkElemanaBakmakKuyruguDegistirmez()
    {
        DaireselKuyruk<string> kuyruk = new DaireselKuyruk<string>();
        kuyruk.Ekle("Vampir");
        kuyruk.Ekle("Koylu");

        Assert.AreEqual("Vampir", kuyruk.IlkElemaniGetir());
        Assert.AreEqual("Vampir", kuyruk.IlkElemaniGetir());
        Assert.AreEqual(2, kuyruk.ElemanSayisi);

        Assert.AreEqual("Vampir", kuyruk.Cikar());
        Assert.AreEqual("Koylu", kuyruk.IlkElemaniGetir());
        Assert.AreEqual(1, kuyruk.ElemanSayisi);
    }

    [Test]
    public void Kuyruk_TekElemanVeBosaldiktanSonraEkleme()
    {
        DaireselKuyruk<int> kuyruk = new DaireselKuyruk<int>();
        Assert.AreEqual(0, kuyruk.ElemanSayisi);

        kuyruk.Ekle(1);
        Assert.AreEqual(1, kuyruk.ElemanSayisi);
        Assert.AreEqual(1, kuyruk.Cikar());
        Assert.AreEqual(0, kuyruk.ElemanSayisi);

        kuyruk.Ekle(2);
        Assert.AreEqual(2, kuyruk.Cikar());
        Assert.AreEqual(0, kuyruk.ElemanSayisi);
    }

    [Test]
    public void Kuyruk_CokSayidaDaireselGecisSirayiKorur()
    {
        DaireselKuyruk<int> kuyruk = new DaireselKuyruk<int>();
        kuyruk.Ekle(0);
        kuyruk.Ekle(1);
        kuyruk.Ekle(2);

        for (int i = 0; i < 100; i++)
        {
            Assert.AreEqual(i, kuyruk.Cikar());
            kuyruk.Ekle(i + 3);
            Assert.AreEqual(3, kuyruk.ElemanSayisi);
        }

        Assert.AreEqual(100, kuyruk.Cikar());
        Assert.AreEqual(101, kuyruk.Cikar());
        Assert.AreEqual(102, kuyruk.Cikar());
        Assert.AreEqual(0, kuyruk.ElemanSayisi);
    }

    [Test]
    public void Kuyruk_CikarmaSonrasiBuyumeSirayiKorur()
    {
        DaireselKuyruk<int> kuyruk = new DaireselKuyruk<int>();
        for (int i = 0; i < 32; i++)
            kuyruk.Ekle(i);

        for (int i = 0; i < 17; i++)
            Assert.AreEqual(i, kuyruk.Cikar());

        for (int i = 32; i < 128; i++)
            kuyruk.Ekle(i);

        Assert.AreEqual(111, kuyruk.ElemanSayisi);

        for (int i = 17; i < 128; i++)
            Assert.AreEqual(i, kuyruk.Cikar());

        Assert.AreEqual(0, kuyruk.ElemanSayisi);
    }

    [Test]
    public void CiftBagliListe_BosListeSinirlari()
    {
        CiftBagliTarifListesi liste = new CiftBagliTarifListesi();
        Assert.AreEqual(0, liste.ElemanSayisi);
        Assert.IsNull(liste.IlkTarif);
        Assert.IsNull(liste.SonTarif);
    }

    [Test]
    public void CiftBagliListe_TekDugumHemIlkHemSon()
    {
        CiftBagliTarifListesi liste = new CiftBagliTarifListesi();
        TarifDugumu tarif = liste.Ekle("Uyku");

        Assert.AreSame(tarif, liste.IlkTarif);
        Assert.AreSame(tarif, liste.SonTarif);
        Assert.IsNull(tarif.onceki);
        Assert.IsNull(tarif.sonraki);
        Assert.AreEqual(1, liste.ElemanSayisi);
    }

    [Test]
    public void CiftBagliListe_CiftYonluTamDolasim()
    {
        CiftBagliTarifListesi liste = new CiftBagliTarifListesi();
        TarifDugumu[] dugumler = new TarifDugumu[12];

        for (int i = 0; i < dugumler.Length; i++)
            dugumler[i] = liste.Ekle("Tarif " + i);

        TarifDugumu ileri = liste.IlkTarif;
        for (int i = 0; i < dugumler.Length; i++)
        {
            Assert.AreSame(dugumler[i], ileri);
            ileri = ileri.sonraki;
        }
        Assert.IsNull(ileri);

        TarifDugumu geri = liste.SonTarif;
        for (int i = dugumler.Length - 1; i >= 0; i--)
        {
            Assert.AreSame(dugumler[i], geri);
            geri = geri.onceki;
        }
        Assert.IsNull(geri);
        Assert.AreEqual(12, liste.ElemanSayisi);
    }

    [Test]
    public void CiftBagliListe_AyniAdliTariflerAyriDugumlerdir()
    {
        CiftBagliTarifListesi liste = new CiftBagliTarifListesi();
        TarifDugumu ilk = liste.Ekle("Uyku");
        TarifDugumu ikinci = liste.Ekle("Uyku");

        Assert.AreNotSame(ilk, ikinci);
        Assert.AreSame(ikinci, ilk.sonraki);
        Assert.AreSame(ilk, ikinci.onceki);
        Assert.AreEqual(2, liste.ElemanSayisi);
    }

    [Test]
    public void TekBagliListe_YeniDugumunAdiVeSonu()
    {
        IksirAdimlari adim = new IksirAdimlari("Ezme");
        Assert.AreEqual("Ezme", adim.islemAdi);
        Assert.IsNull(adim.sonraki);
    }

    [Test]
    public void OncelikKuyrugu_BakmaVeCikarmaSayiyiKorur()
    {
        OncelikKuyrugu<string> kuyruk = new OncelikKuyrugu<string>();
        kuyruk.Ekle("Normal", 3);
        kuyruk.Ekle("Acil", 1);
        kuyruk.Ekle("Orta", 2);

        Assert.AreEqual("Acil", kuyruk.IlkElemaniGetir());
        Assert.AreEqual("Acil", kuyruk.IlkElemaniGetir());
        Assert.AreEqual(3, kuyruk.ElemanSayisi);
        Assert.AreEqual("Acil", kuyruk.Cikar());
        Assert.AreEqual(2, kuyruk.ElemanSayisi);
        Assert.AreEqual("Orta", kuyruk.IlkElemaniGetir());
    }

    [Test]
    public void OncelikKuyrugu_KarisikOnceliklerdeEsitlikSirasi()
    {
        OncelikKuyrugu<string> kuyruk = new OncelikKuyrugu<string>();
        kuyruk.Ekle("A", 2);
        kuyruk.Ekle("B", 1);
        kuyruk.Ekle("C", 2);
        kuyruk.Ekle("D", 3);
        kuyruk.Ekle("E", 1);

        Assert.AreEqual("B", kuyruk.Cikar());
        Assert.AreEqual("E", kuyruk.Cikar());
        Assert.AreEqual("A", kuyruk.Cikar());
        Assert.AreEqual("C", kuyruk.Cikar());
        Assert.AreEqual("D", kuyruk.Cikar());
        Assert.AreEqual(0, kuyruk.ElemanSayisi);
    }

    [Test]
    public void OncelikKuyrugu_BuyumeEsitOncelikteGelisiKorur()
    {
        OncelikKuyrugu<int> kuyruk = new OncelikKuyrugu<int>();
        for (int i = 0; i < 128; i++)
            kuyruk.Ekle(i, 1);

        for (int i = 0; i < 128; i++)
            Assert.AreEqual(i, kuyruk.Cikar());

        Assert.AreEqual(0, kuyruk.ElemanSayisi);
    }

    [Test]
    public void OncelikKuyrugu_CikarmaSonrasiYeniAcilMusteri()
    {
        OncelikKuyrugu<string> kuyruk = new OncelikKuyrugu<string>();
        kuyruk.Ekle("A", 2);
        kuyruk.Ekle("B", 1);
        kuyruk.Ekle("C", 2);

        Assert.AreEqual("B", kuyruk.Cikar());

        kuyruk.Ekle("D", 1);
        kuyruk.Ekle("E", 2);

        Assert.AreEqual("D", kuyruk.Cikar());
        Assert.AreEqual("A", kuyruk.Cikar());
        Assert.AreEqual("C", kuyruk.Cikar());
        Assert.AreEqual("E", kuyruk.Cikar());
        Assert.AreEqual(0, kuyruk.ElemanSayisi);

        kuyruk.Ekle("F", 1);
        Assert.AreEqual("F", kuyruk.Cikar());
        Assert.AreEqual(0, kuyruk.ElemanSayisi);
    }

    [Test]
    public void Yigin_GecersizIndeksteHataVerir()
    {
        DiziYigini<int> yigin = new DiziYigini<int>();
        Assert.Throws<ArgumentOutOfRangeException>(() => yigin.ElemaniGetir(0));

        yigin.Ekle(10);
        Assert.Throws<ArgumentOutOfRangeException>(() => yigin.ElemaniGetir(-1));
        Assert.Throws<ArgumentOutOfRangeException>(() => yigin.ElemaniGetir(1));

        Assert.AreEqual(1, yigin.ElemanSayisi);
        Assert.AreEqual(10, yigin.SonElemaniGetir());
    }

    [Test]
    public void Yigin_BosYigindaSonElemanaBakilamaz()
    {
        DiziYigini<int> yigin = new DiziYigini<int>();
        Assert.Throws<InvalidOperationException>(() => yigin.SonElemaniGetir());

        yigin.Ekle(10);
        yigin.Cikar();
        Assert.Throws<InvalidOperationException>(() => yigin.SonElemaniGetir());
    }

    [Test]
    public void Kuyruk_BosKuyruktaIlkElemanaBakilamaz()
    {
        DaireselKuyruk<int> kuyruk = new DaireselKuyruk<int>();
        Assert.Throws<InvalidOperationException>(() => kuyruk.IlkElemaniGetir());

        kuyruk.Ekle(10);
        kuyruk.Cikar();
        Assert.Throws<InvalidOperationException>(() => kuyruk.IlkElemaniGetir());
    }

    [Test]
    public void OncelikKuyrugu_TamSayiSinirlarindaKarsilastirma()
    {
        OncelikKuyrugu<string> kuyruk = new OncelikKuyrugu<string>();
        kuyruk.Ekle("En dusuk", int.MaxValue);
        kuyruk.Ekle("Orta", 0);
        kuyruk.Ekle("En yuksek", int.MinValue);

        Assert.AreEqual("En yuksek", kuyruk.Cikar());
        Assert.AreEqual("Orta", kuyruk.Cikar());
        Assert.AreEqual("En dusuk", kuyruk.Cikar());
    }
}
