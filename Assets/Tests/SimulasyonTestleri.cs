using NUnit.Framework;

public class SimulasyonTestleri
{
    [Test]
    public void Envanter_BosYerVeKapasite()
    {
        EnvanterModeli<string> envanter = new EnvanterModeli<string>(2, m => m == null);
        Assert.IsFalse(envanter.Ekle(null));
        Assert.IsTrue(envanter.Ekle("Mantar"));
        Assert.IsTrue(envanter.Ekle("Lavanta"));
        Assert.IsFalse(envanter.Ekle("Kaya Tuzu"));
        Assert.IsFalse(envanter.Cikar(-1));
        Assert.IsNull(envanter.Getir(2));
        Assert.IsTrue(envanter.Cikar(0));
        Assert.IsTrue(envanter.Ekle("Kaya Tuzu"));
        Assert.AreEqual("Kaya Tuzu", envanter.Getir(0));
    }

    [Test]
    public void Kazan_GeriAlmaReddedilirseYiginKorunur()
    {
        KazanModeli<string> kazan = new KazanModeli<string>();
        kazan.Ekle("Mantar");
        kazan.Ekle("Lavanta");
        Assert.IsFalse(kazan.SonMalzemeyiGeriAl(m => false));
        Assert.IsTrue(kazan.MalzemelerDogruMu(
            new[] { "Mantar", "Lavanta" }, m => m));
        string alinan = null;
        Assert.IsTrue(kazan.SonMalzemeyiGeriAl(m => { alinan = m; return true; }));
        Assert.AreEqual("Lavanta", alinan);
        Assert.IsTrue(kazan.MalzemelerDogruMu(new[] { "Mantar" }, m => m));
    }

    [Test]
    public void Kazan_AyniMalzemeSayisiniDogruEsler()
    {
        KazanModeli<string> kazan = new KazanModeli<string>();
        kazan.Ekle("Mantar");
        kazan.Ekle("Mantar");
        Assert.IsTrue(kazan.MalzemelerDogruMu(new[] { "Mantar", "Mantar" }, m => m));
        Assert.IsFalse(kazan.MalzemelerDogruMu(new[] { "Mantar", "Lavanta" }, m => m));
    }

    [Test]
    public void Havan_EzmeDurumuVeTozIcerigi()
    {
        HavanModeli<string> havan = new HavanModeli<string>();
        Assert.IsFalse(havan.EzmeyiBaslat());
        Assert.IsTrue(havan.Ekle("Lavanta", 1));
        Assert.IsFalse(havan.Ekle("Mantar", 1));
        Assert.IsTrue(havan.EzmeyiBaslat());
        Assert.IsFalse(havan.EzmeyiBaslat());
        Assert.IsFalse(havan.SonMalzemeyiGeriAl(m => true));
        Assert.IsTrue(havan.MalzemeyiEz());
        Assert.AreEqual(new[] { "Lavanta" }, havan.TozIceriginiGetir());
        havan.TozAlindi();
        Assert.IsFalse(havan.Ezildi);
        Assert.IsNull(havan.TozIceriginiGetir());
    }

    [Test]
    public void Iksir_DogruSiraVeTekTeslim()
    {
        TarifDugumu tarif = new TarifDugumu("Uyku Iksiri");
        tarif.gerekliMalzemeler = new[] { "Lavanta", "Gece Zambagi" };
        tarif.ilkAdim = new IksirAdimlari("Karistirma");
        tarif.ilkAdim.sonraki = new IksirAdimlari("Kaynatma");
        IksirSimulasyonu simulasyon = new IksirSimulasyonu();
        simulasyon.IslemEkle("Karistirma");
        simulasyon.IslemEkle("Kaynatma");
        Assert.AreEqual("Uyku Iksiri", simulasyon.IksiriOlustur(tarif, m => true));
        Assert.AreEqual("Uyku Iksiri", simulasyon.HazirIksiriAl());
        Assert.IsNull(simulasyon.HazirIksiriAl());
    }

    [Test]
    public void Iksir_YanlisSiraVeIslemSifirlama()
    {
        TarifDugumu tarif = new TarifDugumu("Uyku Iksiri");
        tarif.gerekliMalzemeler = new[] { "Lavanta", "Gece Zambagi" };
        tarif.ilkAdim = new IksirAdimlari("Karistirma");
        tarif.ilkAdim.sonraki = new IksirAdimlari("Kaynatma");

        IksirSimulasyonu simulasyon = new IksirSimulasyonu();
        simulasyon.IslemEkle("Kaynatma");
        simulasyon.IslemEkle("Karistirma");
        Assert.AreEqual("Hatali Iksir", simulasyon.IksiriOlustur(tarif, m => true));
        simulasyon.HazirIksiriAl();
        simulasyon.IslemleriSifirla();

        simulasyon.IslemEkle("Karistirma");
        simulasyon.IslemEkle("Kaynatma");
        Assert.AreEqual("Uyku Iksiri", simulasyon.IksiriOlustur(tarif, m => true));
    }

    [Test]
    public void Musteri_OncelikVeOdemeSafCSharp()
    {
        Musteri[] normal = {
            new Musteri("Vampir", "Uyku", 0),
            new Musteri("Koylu", "Gorunmezlik", 1),
            new Musteri("Kurt Adam", "Saglik", 2),
            new Musteri("Koylu", "Lanet", 1)
        };
        Musteri[] acil = {
            new Musteri("Acil Kurt Adam", "Saglik", 2),
            new Musteri("Acil Vampir", "Uyku", 0)
        };

        MusteriSimulasyonu s = new MusteriSimulasyonu(normal, acil, new[] { 2, 1 });
        Assert.IsTrue(s.IksiriTeslimEt("Uyku"));
        Assert.IsFalse(s.IksiriTeslimEt("Uyku"));
        Assert.AreEqual(10, s.Para);

        s.SonrakiMusteri();
        Assert.IsFalse(s.IksiriTeslimEt("Uyku"));
        Assert.AreEqual(10, s.Para);
        s.SonrakiMusteri();
        s.SonrakiMusteri();
        s.SonrakiMusteri();

        Assert.IsTrue(s.AktifMusteriAcil);
        Assert.AreEqual("Acil Vampir", s.AktifMusteri.musteriAdi);
        s.SonrakiMusteri();
        Assert.AreEqual("Acil Kurt Adam", s.AktifMusteri.musteriAdi);
        s.SonrakiMusteri();
        Assert.IsFalse(s.AktifMusteriAcil);
        Assert.AreEqual("Vampir", s.AktifMusteri.musteriAdi);
    }
}
