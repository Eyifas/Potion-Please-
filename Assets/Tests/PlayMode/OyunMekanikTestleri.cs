using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class OyunMekanikTestleri
{
    private GameObject testKoku;

    [SetUp]
    public void Hazirlik()
    {
        testKoku = new GameObject("Potion Please Test Ortami");
    }

    [UnityTearDown]
    public IEnumerator Temizlik()
    {
        Object.Destroy(testKoku);
        yield return null;
    }

    private GameObject NesneOlustur(string ad)
    {
        GameObject nesne = new GameObject(ad);
        nesne.transform.SetParent(testKoku.transform, false);
        return nesne;
    }

    private GameObject[] GorsellerOlustur(string ad)
    {
        return new GameObject[]
        {
            NesneOlustur(ad + " Vampir"),
            NesneOlustur(ad + " Koylu"),
            NesneOlustur(ad + " Kurt Adam")
        };
    }

    private EnvanterYoneticisi EnvanterOlustur()
    {
        EnvanterYoneticisi envanter =
            NesneOlustur("Envanter").AddComponent<EnvanterYoneticisi>();

        envanter.malzemeGorselleri = new Image[6];

        for (int i = 0; i < 6; i++)
        {
            GameObject kutucuk = new GameObject(
                "Kutucuk " + i, typeof(RectTransform), typeof(Image));
            kutucuk.transform.SetParent(testKoku.transform, false);
            envanter.malzemeGorselleri[i] = kutucuk.GetComponent<Image>();
        }

        return envanter;
    }

    private Malzeme MalzemeOlustur(string ad)
    {
        Malzeme malzeme = NesneOlustur(ad).AddComponent<Malzeme>();
        malzeme.malzemeAdi = ad;
        return malzeme;
    }

    private IksirYoneticisi IksirSistemiOlustur()
    {
        KazanYoneticisi kazan =
            NesneOlustur("Kazan").AddComponent<KazanYoneticisi>();

        TarifKitabiYoneticisi kitap =
            NesneOlustur("Tarif Yoneticisi").AddComponent<TarifKitabiYoneticisi>();

        kitap.tarifKitabi = NesneOlustur("Tarif Kitabi");

        IksirYoneticisi iksir =
            NesneOlustur("Iksir Yoneticisi").AddComponent<IksirYoneticisi>();

        iksir.kazanYoneticisi = kazan;
        iksir.tarifKitabiYoneticisi = kitap;
        kazan.iksirYoneticisi = iksir;
        kitap.iksirYoneticisi = iksir;

        return iksir;
    }

    private void UykuIksiriHazirla(IksirYoneticisi iksir, bool dogruSira)
    {
        iksir.kazanYoneticisi.KazanaMalzemeEkle(MalzemeOlustur("Gece Zambagi"));
        iksir.kazanYoneticisi.KazanaMalzemeEkle(MalzemeOlustur("Lavanta"));

        if (dogruSira)
        {
            iksir.IslemYap("Karistirma");
            iksir.IslemYap("Kaynatma");
        }
        else
        {
            iksir.IslemYap("Kaynatma");
            iksir.IslemYap("Karistirma");
        }

        iksir.IslemYap("Sisele");
    }

    [UnityTest]
    public IEnumerator Odalar_VeArayuzler_DogruGecisYapar()
    {
        OdaYoneticisi yonetici =
            NesneOlustur("Oda Yoneticisi").AddComponent<OdaYoneticisi>();

        yonetici.odalar = new GameObject[]
        {
            NesneOlustur("Karsilama"),
            NesneOlustur("Malzemeler"),
            NesneOlustur("Iksir")
        };
        yonetici.karsilamaArayuzleri = new GameObject[]
        {
            NesneOlustur("Teslim Butonu")
        };
        yonetici.iksirArayuzleri = new GameObject[]
        {
            NesneOlustur("Geri Al Butonu")
        };

        // Start ve Unity'nin aktiflik durumlari calissin.
        yield return null;

        Assert.IsTrue(yonetici.odalar[0].activeSelf);
        Assert.IsFalse(yonetici.odalar[1].activeSelf);
        Assert.IsFalse(yonetici.odalar[2].activeSelf);
        Assert.IsTrue(yonetici.karsilamaArayuzleri[0].activeSelf);
        Assert.IsFalse(yonetici.iksirArayuzleri[0].activeSelf);

        yonetici.OncekiOda();
        Assert.IsTrue(yonetici.odalar[0].activeSelf);

        yonetici.SonrakiOda();
        Assert.IsTrue(yonetici.odalar[1].activeSelf);
        Assert.IsFalse(yonetici.karsilamaArayuzleri[0].activeSelf);

        yonetici.SonrakiOda();
        yonetici.SonrakiOda();
        Assert.IsFalse(yonetici.odalar[0].activeSelf);
        Assert.IsFalse(yonetici.odalar[1].activeSelf);
        Assert.IsTrue(yonetici.odalar[2].activeSelf);
        Assert.IsTrue(yonetici.iksirArayuzleri[0].activeSelf);

        yonetici.OncekiOda();
        yonetici.OncekiOda();
        Assert.IsTrue(yonetici.odalar[0].activeSelf);
        Assert.IsFalse(yonetici.iksirArayuzleri[0].activeSelf);
    }

    [UnityTest]
    public IEnumerator Envanter_DolulukVeGorselGuncelleme()
    {
        EnvanterYoneticisi envanter = EnvanterOlustur();
        yield return null;

        for (int i = 0; i < 6; i++)
        {
            Assert.IsFalse(envanter.malzemeGorselleri[i].enabled);
            Malzeme malzeme = MalzemeOlustur("Malzeme " + i);
            Assert.IsTrue(envanter.MalzemeEkle(malzeme));
            Assert.AreSame(malzeme, envanter.MalzemeyiGetir(i));
            Assert.IsTrue(envanter.malzemeGorselleri[i].enabled);
        }

        Malzeme yeni = MalzemeOlustur("Fazla Malzeme");
        Assert.IsFalse(envanter.MalzemeEkle(yeni));
        envanter.MalzemeCikar(2);
        Assert.IsNull(envanter.MalzemeyiGetir(2));
        Assert.IsFalse(envanter.malzemeGorselleri[2].enabled);

        Assert.IsTrue(envanter.MalzemeEkle(yeni));
        Assert.AreSame(yeni, envanter.MalzemeyiGetir(2));
        Assert.IsTrue(envanter.malzemeGorselleri[2].enabled);
    }

    [UnityTest]
    public IEnumerator Kazan_DoluEnvantereGeriAlmaMalzemeKaybettirmez()
    {
        EnvanterYoneticisi envanter = EnvanterOlustur();
        KazanYoneticisi kazan =
            NesneOlustur("Kazan").AddComponent<KazanYoneticisi>();
        kazan.envanterYoneticisi = envanter;

        yield return null;

        for (int i = 0; i < 6; i++)
            Assert.IsTrue(envanter.MalzemeEkle(MalzemeOlustur("Dolu " + i)));

        Malzeme mantar = MalzemeOlustur("Mantar");
        Malzeme lavanta = MalzemeOlustur("Lavanta");

        kazan.KazanaMalzemeEkle(mantar);
        kazan.KazanaMalzemeEkle(lavanta);
        kazan.SonMalzemeyiGeriAl();

        Assert.IsTrue(kazan.MalzemelerDogruMu(new string[] { "Mantar", "Lavanta" }));

        envanter.MalzemeCikar(4);
        kazan.SonMalzemeyiGeriAl();

        Assert.AreSame(lavanta, envanter.MalzemeyiGetir(4));
        Assert.IsTrue(kazan.MalzemelerDogruMu(new string[] { "Mantar" }));
    }

    [UnityTest]
    public IEnumerator SurukleBirak_KazanColliderinaMalzemeyiAktarir()
    {
        EnvanterYoneticisi envanter = EnvanterOlustur();
        KazanYoneticisi kazan =
            NesneOlustur("Kazan").AddComponent<KazanYoneticisi>();

        Camera kamera = Camera.main;
        if (kamera == null)
        {
            GameObject kameraObjesi = NesneOlustur("Test Kamera");
            kameraObjesi.tag = "MainCamera";
            kamera = kameraObjesi.AddComponent<Camera>();
            kamera.orthographic = true;
            kamera.transform.position = new Vector3(0, 0, -10);
        }

        GameObject canvasObjesi = new GameObject(
            "Test Canvas", typeof(RectTransform), typeof(Canvas));
        canvasObjesi.transform.SetParent(testKoku.transform, false);

        RectTransform kutucuk = envanter.malzemeGorselleri[0].rectTransform;
        kutucuk.SetParent(canvasObjesi.transform, false);

        MalzemeSurukle surukleme = kutucuk.gameObject.AddComponent<MalzemeSurukle>();
        surukleme.envanterYoneticisi = envanter;
        surukleme.kazanYoneticisi = kazan;
        surukleme.kutucukIndeksi = 0;

        GameObject hedef = NesneOlustur("Kazan Collider");
        BoxCollider2D collider = hedef.AddComponent<BoxCollider2D>();
        collider.size = new Vector2(2, 2);
        surukleme.kazanAlani = collider;

        yield return null;

        Assert.IsTrue(envanter.MalzemeEkle(MalzemeOlustur("Lavanta")));
        PointerEventData olay = new PointerEventData(null);
        olay.position = new Vector2(100, 100);

        // Fare koordinatini oyunun kullandigi ayni 2D uzaya cevir.
        Vector2 hedefKonumu = Camera.main.ScreenToWorldPoint(olay.position);
        hedef.transform.position = new Vector3(hedefKonumu.x, hedefKonumu.y, 0);
        Physics2D.SyncTransforms();

        surukleme.OnBeginDrag(olay);
        surukleme.OnEndDrag(olay);

        Assert.IsNull(envanter.MalzemeyiGetir(0));
        Assert.IsTrue(kazan.MalzemelerDogruMu(new string[] { "Lavanta" }));
    }

    [UnityTest]
    public IEnumerator Havan_EzmeTozAktarmaVeGorunmezlikIksiri()
    {
        EnvanterYoneticisi envanter = EnvanterOlustur();
        IksirYoneticisi iksir = IksirSistemiOlustur();

        HavanYoneticisi havan =
            NesneOlustur("Havan").AddComponent<HavanYoneticisi>();
        havan.envanterYoneticisi = envanter;
        havan.kazanYoneticisi = iksir.kazanYoneticisi;
        havan.iksirYoneticisi = iksir;

        yield return null;

        Assert.IsFalse(havan.EzmeyiBaslat());
        Assert.IsTrue(havan.HavanaMalzemeEkle(MalzemeOlustur("Gece Zambagi")));
        Assert.IsTrue(havan.HavanaMalzemeEkle(MalzemeOlustur("Karga Tuyu")));
        Assert.IsTrue(havan.HavanaMalzemeEkle(MalzemeOlustur("Peri Tozu")));

        Assert.IsTrue(havan.EzmeyiBaslat());
        Assert.IsFalse(havan.EzmeyiBaslat());
        havan.MalzemeyiEz();
        havan.TozuAl();

        Malzeme toz = envanter.MalzemeyiGetir(0);
        Assert.IsNotNull(toz);
        Assert.IsTrue(toz.TozMu());
        Assert.AreEqual(3, toz.tozIcerigi.Length);

        Assert.IsTrue(havan.TozuKazanaAktar(toz));
        envanter.MalzemeCikar(0);

        iksir.IslemYap("Karistirma");
        iksir.IslemYap("Sisele");

        Assert.AreEqual("Gorunmezlik Iksiri", iksir.HazirIksiriAl());
        Assert.IsTrue(iksir.kazanYoneticisi.KazanBosMu());
    }

    [UnityTest]
    public IEnumerator Iksir_DogruTarifUretilirVeYalnizBirKezAlinir()
    {
        IksirYoneticisi iksir = IksirSistemiOlustur();
        yield return null;

        UykuIksiriHazirla(iksir, true);

        Assert.IsTrue(iksir.kazanYoneticisi.KazanBosMu());
        Assert.AreEqual("Uyku Iksiri", iksir.HazirIksiriAl());
        Assert.IsNull(iksir.HazirIksiriAl());
    }

    [UnityTest]
    public IEnumerator Iksir_YanlisIslemSirasiBasarisizOlur()
    {
        IksirYoneticisi iksir = IksirSistemiOlustur();
        yield return null;

        UykuIksiriHazirla(iksir, false);

        Assert.AreEqual("Hatali Iksir", iksir.HazirIksiriAl());
        Assert.IsTrue(iksir.kazanYoneticisi.KazanBosMu());
    }

    [UnityTest]
    public IEnumerator Ates_BosKazandaYanmazVeSureSonundaSoner()
    {
        IksirYoneticisi iksir = IksirSistemiOlustur();
        AtesYoneticisi ates =
            NesneOlustur("Ates Yoneticisi").AddComponent<AtesYoneticisi>();
        ates.atesGorseli = NesneOlustur("Ates Gorseli");
        ates.iksirYoneticisi = iksir;
        ates.kazanYoneticisi = iksir.kazanYoneticisi;
        ates.yanmaSuresi = 0.05f;

        yield return null;

        Assert.IsFalse(ates.atesGorseli.activeSelf);
        ates.gameObject.SendMessage("OnMouseDown");
        Assert.IsFalse(ates.atesGorseli.activeSelf);

        ates.kazanYoneticisi.KazanaMalzemeEkle(MalzemeOlustur("Lavanta"));
        ates.gameObject.SendMessage("OnMouseDown");
        Assert.IsTrue(ates.atesGorseli.activeSelf);

        float sonZaman = Time.realtimeSinceStartup + 3f;
        while (ates.atesGorseli.activeSelf && Time.realtimeSinceStartup < sonZaman)
            yield return null;

        Assert.IsFalse(ates.atesGorseli.activeSelf);
    }

    [UnityTest]
    public IEnumerator Musteriler_DortNormalSonraAcilOnceligiUygulanir()
    {
        MusteriYoneticisi musteri =
            NesneOlustur("Musteri Yoneticisi").AddComponent<MusteriYoneticisi>();
        yield return null;

        string[] beklenenIksirler = new string[]
        {
            "Uyku Iksiri", "Gorunmezlik Iksiri", "Saglik Iksiri",
            "Lanet Cozucu Iksir", "Uyku Iksiri", "Saglik Iksiri",
            "Uyku Iksiri", "Gorunmezlik Iksiri"
        };

        for (int i = 0; i < beklenenIksirler.Length; i++)
        {
            Assert.IsNotNull(musteri.AktifMusteriyiGetir());
            Assert.AreEqual(beklenenIksirler[i],
                musteri.AktifMusteriyiGetir().istenenIksir);
            musteri.SonrakiMusteri();
        }
    }

    [UnityTest]
    public IEnumerator Teslim_DogruIksirMutluTepkiVeSonrakiMusteri()
    {
        IksirYoneticisi iksir = IksirSistemiOlustur();
        MusteriYoneticisi musteri =
            NesneOlustur("Musteri Yoneticisi").AddComponent<MusteriYoneticisi>();
        musteri.iksirYoneticisi = iksir;
        musteri.karsilamaOdasi = NesneOlustur("Karsilama");
        musteri.musteriGorselleri = GorsellerOlustur("Normal");
        musteri.mutluMusteriGorselleri = GorsellerOlustur("Mutlu");
        musteri.kizginMusteriGorselleri = GorsellerOlustur("Kizgin");
        musteri.ayrilmaSuresi = 0.05f;

        yield return null;

        UykuIksiriHazirla(iksir, true);
        LogAssert.Expect(LogType.Log, "+10 Gold");
        musteri.IksiriTeslimEt();

        Assert.IsTrue(musteri.mutluMusteriGorselleri[0].activeSelf);
        Assert.IsFalse(musteri.kizginMusteriGorselleri[0].activeSelf);
        Assert.IsNull(iksir.HazirIksiriAl());

        float sonZaman = Time.realtimeSinceStartup + 3f;
        while (musteri.AktifMusteriyiGetir().istenenIksir == "Uyku Iksiri" &&
               Time.realtimeSinceStartup < sonZaman)
            yield return null;

        Assert.AreEqual("Gorunmezlik Iksiri",
            musteri.AktifMusteriyiGetir().istenenIksir);
        Assert.IsTrue(musteri.musteriGorselleri[1].activeSelf);
    }

    [UnityTest]
    public IEnumerator Teslim_YanlisIksirKizginTepkiVeOdemeYok()
    {
        IksirYoneticisi iksir = IksirSistemiOlustur();
        MusteriYoneticisi musteri =
            NesneOlustur("Musteri Yoneticisi").AddComponent<MusteriYoneticisi>();
        musteri.iksirYoneticisi = iksir;
        musteri.karsilamaOdasi = NesneOlustur("Karsilama");
        musteri.musteriGorselleri = GorsellerOlustur("Normal");
        musteri.mutluMusteriGorselleri = GorsellerOlustur("Mutlu");
        musteri.kizginMusteriGorselleri = GorsellerOlustur("Kizgin");

        yield return null;

        UykuIksiriHazirla(iksir, false);
        LogAssert.Expect(LogType.Log, "No payment");
        musteri.IksiriTeslimEt();

        Assert.IsTrue(musteri.kizginMusteriGorselleri[0].activeSelf);
        Assert.IsFalse(musteri.mutluMusteriGorselleri[0].activeSelf);
        Assert.IsNull(iksir.HazirIksiriAl());
    }
}
