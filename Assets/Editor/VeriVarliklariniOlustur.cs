using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using Object = UnityEngine.Object;

// Bir defalik editor araci: mevcut sahne referanslarini ve oyun verilerini
// ScriptableObject asset'lerine aktarir. Oyunun Build'ine dahil edilmez.
public static class VeriVarliklariniOlustur
{
    private const string Kok = "Assets/Resources/PotionPlease";

    [MenuItem("Potion Please/Veri Varliklarini Olustur ve Bagla")]
    public static void OlusturVeBagla()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode)
        {
            EditorUtility.DisplayDialog("Potion Please",
                "Once Play modundan cik.", "Tamam");
            return;
        }

        TarifKitabiYoneticisi[] kitaplar =
            Object.FindObjectsByType<TarifKitabiYoneticisi>(
                FindObjectsInactive.Include, FindObjectsSortMode.None);
        MusteriYoneticisi[] musteriler =
            Object.FindObjectsByType<MusteriYoneticisi>(
                FindObjectsInactive.Include, FindObjectsSortMode.None);
        Malzeme[] sahneMalzemeleri =
            Object.FindObjectsByType<Malzeme>(
                FindObjectsInactive.Include, FindObjectsSortMode.None);

        if (kitaplar.Length == 0 || musteriler.Length == 0 || sahneMalzemeleri.Length == 0)
        {
            EditorUtility.DisplayDialog("Potion Please",
                "Oyun sahnesini ac (tarif kitabi, musteriler ve malzemeler sahnede olmali).",
                "Tamam");
            return;
        }

        TarifKitabiYoneticisi kitap = kitaplar[0];
        KlasorOlustur("Assets", "Resources");
        KlasorOlustur("Assets/Resources", "PotionPlease");
        KlasorOlustur(Kok, "Tarifler");
        KlasorOlustur(Kok, "Malzemeler");
        KlasorOlustur(Kok, "Musteriler");

        TarifTanimi gorunmezlik = TarifOlustur("01_Gorunmezlik",
            "Gorunmezlik Iksiri", "Invisibility Potion",
            "Perfect for avoiding awkward conversations.",
            kitap.gorunmezlikIksiri,
            new string[] { "Gece Zambagi", "Karga Tuyu", "Peri Tozu" },
            new string[] { "Ezme", "Karistirma" });

        TarifTanimi lanet = TarifOlustur("02_Lanet",
            "Lanet Cozucu Iksir", "Curse-Breaking Potion",
            "Because not every curse is a family tradition.",
            kitap.lanetCozucuIksir,
            new string[] { "Kaya Tuzu", "Ejderha Pulu", "Karga Tuyu" },
            new string[] { "Ezme", "Kaynatma" });

        TarifTanimi uyku = TarifOlustur("03_Uyku",
            "Uyku Iksiri", "Sleep Potion",
            "Even creatures of the night need their beauty sleep.",
            kitap.uykuIksiri,
            new string[] { "Lavanta", "Gece Zambagi" },
            new string[] { "Karistirma", "Kaynatma" });

        TarifTanimi saglik = TarifOlustur("04_Saglik",
            "Saglik Iksiri", "Healing Potion",
            "For wounds, bruises and unfortunate full moons.",
            kitap.saglikIksiri,
            new string[] { "Mantar", "Sifali Ot", "Ejderha Pulu" },
            new string[] { "Ezme", "Karistirma", "Kaynatma" });

        TarifTanimi[] tarifler = { gorunmezlik, lanet, uyku, saglik };

        MusteriTanimi[] normal =
        {
            MusteriOlustur("01_Vampir", "Vampir", uyku, 0, 0,
                "I haven't slept in 300 years. A Sleep Potion, please.",
                "Finally, I'll sleep like the dead!",
                "Are you trying to kill me? Again?"),

            MusteriOlustur("02_Koylu", "Köylü", gorunmezlik, 1, 0,
                "My neighbors are unbearable. An Invisibility Potion, please.",
                "Finally, some peace and quiet!",
                "Oh, what a brilliant alchemist you are!"),

            MusteriOlustur("03_KurtAdam", "Kurt Adam", saglik, 2, 0,
                "Rough full moon last night. I need a Healing Potion.",
                "Good as new! Awooo!",
                "You know I could kill you, right?"),

            MusteriOlustur("04_KoyluLanet", "Köylü", lanet, 1, 0,
                "My mother-in-law cursed me. A Curse-Breaking Potion, please.",
                "Much better! Now I just need a new mother-in-law.",
                "Congratulations. I think I'm cursed twice.")
        };

        // Kurt adam once eklenir, vampir daha yuksek oncelige sahiptir.
        MusteriTanimi[] acil =
        {
            MusteriOlustur("05_AcilKurtAdam", "Kurt Adam", saglik, 2, 2,
                "Emergency! I need a Healing Potion. That full moon was brutal!",
                "Good as new! Awooo!",
                "You know I could kill you, right?"),

            MusteriOlustur("06_AcilVampir", "Vampir", uyku, 0, 1,
                "Emergency! The sun is rising! A Sleep Potion, quickly!",
                "Finally, I'll sleep like the dead!",
                "Are you trying to kill me? Again?")
        };

        List<MalzemeTanimi> malzemeTanimlari = new List<MalzemeTanimi>();
        string[] temelAdlar = {
            "Gece Zambagi", "Karga Tuyu", "Peri Tozu", "Kaya Tuzu",
            "Ejderha Pulu", "Lavanta", "Mantar", "Sifali Ot"
        };

        foreach (string ad in temelAdlar)
        {
            Sprite gorsel = null;
            bool sahnedeVar = false;

            foreach (Malzeme malzeme in sahneMalzemeleri)
            {
                if (malzeme.MalzemeAdi != ad || malzeme.TozMu()) continue;
                sahnedeVar = true;
                if (malzeme.MalzemeGorseli != null)
                    gorsel = malzeme.MalzemeGorseli;
            }

            if (!sahnedeVar)
                Debug.LogWarning("Beklenen malzeme sahnede bulunamadi: " + ad);

            malzemeTanimlari.Add(MalzemeOlustur(ad, gorsel));
        }

        int baglananMalzemeSayisi = 0;
        foreach (Malzeme malzeme in sahneMalzemeleri)
        {
            if (malzeme.TozMu() || string.IsNullOrEmpty(malzeme.MalzemeAdi))
                continue;

            string ad = malzeme.MalzemeAdi;
            MalzemeTanimi tanim = malzemeTanimlari.Find(x => x.MalzemeAdi == ad);
            if (tanim == null)
            {
                tanim = MalzemeOlustur(ad, malzeme.MalzemeGorseli);
                malzemeTanimlari.Add(tanim);
            }

            ReferansBagla(malzeme, "tanim", tanim);
            baglananMalzemeSayisi++;
        }

        OyunVerileri veri = VarlikAl<OyunVerileri>(Kok + "/OyunVerileri.asset",
            out bool yeniVeri);
        // Liste ve mevcut referanslar yenilenir; var olan tekil asset'lerin
        // kullanici tarafindan yapilan icerik degisiklikleri ezilmez.
        veri.EditorKur(tarifler, malzemeTanimlari.ToArray(), normal, acil);
        EditorUtility.SetDirty(veri);

        foreach (TarifKitabiYoneticisi yonetici in kitaplar)
            ReferansBagla(yonetici, "oyunVerileri", veri);
        foreach (MusteriYoneticisi yonetici in musteriler)
            ReferansBagla(yonetici, "oyunVerileri", veri);

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Selection.activeObject = veri;

        string sonuc = "4 tarif, " + malzemeTanimlari.Count +
            " malzeme tanimi ve 6 musteri tanimi hazir. " +
            baglananMalzemeSayisi + " sahne malzemesi baglandi.\n" +
            "Sahneyi Cmd+S ile kaydet.";
        Debug.Log(sonuc);
        EditorUtility.DisplayDialog("Potion Please", sonuc, "Tamam");
    }

    private static void KlasorOlustur(string ust, string ad)
    {
        if (!AssetDatabase.IsValidFolder(ust + "/" + ad))
            AssetDatabase.CreateFolder(ust, ad);
    }

    private static T VarlikAl<T>(string yol, out bool yeni) where T : ScriptableObject
    {
        T varlik = AssetDatabase.LoadAssetAtPath<T>(yol);
        yeni = varlik == null;
        if (yeni)
        {
            varlik = ScriptableObject.CreateInstance<T>();
            AssetDatabase.CreateAsset(varlik, yol);
        }
        return varlik;
    }

    private static TarifTanimi TarifOlustur(string dosya, string ad,
        string ingilizceAd, string aciklama, Sprite gorsel,
        string[] malzemeler, string[] adimlar)
    {
        TarifTanimi tarif = VarlikAl<TarifTanimi>(Kok + "/Tarifler/" + dosya + ".asset",
            out bool yeni);
        if (yeni || (tarif.Gorsel == null && gorsel != null))
        {
            if (yeni)
                tarif.EditorKur(ad, ingilizceAd, aciklama, gorsel, malzemeler, adimlar);
            else
                tarif.EditorKur(tarif.TarifAdi, tarif.GorunenAd, tarif.Aciklama,
                    gorsel, tarif.GerekliMalzemeler, tarif.Islemler);
            EditorUtility.SetDirty(tarif);
        }
        return tarif;
    }

    private static MusteriTanimi MusteriOlustur(string dosya, string ad,
        TarifTanimi tarif, int indeks, int oncelik,
        string siparis, string dogru, string yanlis)
    {
        MusteriTanimi musteri = VarlikAl<MusteriTanimi>(
            Kok + "/Musteriler/" + dosya + ".asset", out bool yeni);
        if (yeni)
        {
            musteri.EditorKur(ad, tarif, indeks, oncelik, siparis, dogru, yanlis);
            EditorUtility.SetDirty(musteri);
        }
        return musteri;
    }

    private static MalzemeTanimi MalzemeOlustur(string ad, Sprite gorsel)
    {
        string dosya = ad.Replace(' ', '_');
        foreach (char gecersiz in System.IO.Path.GetInvalidFileNameChars())
            dosya = dosya.Replace(gecersiz, '_');

        MalzemeTanimi malzeme = VarlikAl<MalzemeTanimi>(
            Kok + "/Malzemeler/" + dosya + ".asset", out bool yeni);
        if (yeni || (malzeme.MalzemeGorseli == null && gorsel != null))
        {
            string gorunenAd = yeni ?
                TarifKitabiYoneticisi.MalzemeAdiIngilizce(ad) : malzeme.GorunenAd;
            malzeme.EditorKur(ad, gorunenAd, gorsel);
            EditorUtility.SetDirty(malzeme);
        }
        return malzeme;
    }

    private static void ReferansBagla(Component bilesen, string alan, Object veri)
    {
        SerializedObject duzenlenen = new SerializedObject(bilesen);
        SerializedProperty ozellik = duzenlenen.FindProperty(alan);
        if (ozellik == null)
        {
            Debug.LogError("Baglanacak alan bulunamadi: " + alan, bilesen);
            return;
        }

        ozellik.objectReferenceValue = veri;
        duzenlenen.ApplyModifiedProperties();
        PrefabUtility.RecordPrefabInstancePropertyModifications(bilesen);
        if (bilesen.gameObject.scene.IsValid())
            EditorSceneManager.MarkSceneDirty(bilesen.gameObject.scene);
    }
}
