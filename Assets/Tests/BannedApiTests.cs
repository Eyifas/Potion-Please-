using System;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using NUnit.Framework;
using UnityEngine;

// Oyun kodlarinda hazir veri yapisi ve hazir siralama kullanilmasini denetler.
// Yalnizca Assets/Script altindaki C# kaynak dosyalari taranir.
public class BannedApiTests
{
    private const string YasakKoleksiyonDeseni =
        @"\b(?:Stack|Queue|LinkedList|PriorityQueue)\b";

    // Kullaniciya ait siralama metotlari Turkce adlandirildigi icin
    // .Sort cagrilarini da guvenli tarafta kalarak yasakliyoruz.
    private const string YasakSiralamaDeseni =
        @"\.\s*Sort\s*(?:<[^>]+>\s*)?\(|\b(?:OrderBy|OrderByDescending)\s*(?:<[^>]+>\s*)?\(|\borderby\b";

    // Yorumlar, normal/verbatim string'ler ve karakter sabitleri
    // testin hatali eslesme uretmemesi icin yok sayilir.
    private const string YorumVeMetinDeseni =
        @"//[^\r\n]*|/\*[\s\S]*?\*/|@""(?:""""|[^""])*""|""(?:\\.|[^""\\\r\n])*""|'(?:\\.|[^'\\\r\n])*'";

    private static string KodMetniniHazirla(string kaynak)
    {
        return Regex.Replace(
            kaynak,
            YorumVeMetinDeseni,
            eslesme => Regex.Replace(eslesme.Value, @"[^\r\n]", " ")
        );
    }

    private static void YasakCagrilariKontrolEt(string desen)
    {
        string oyunKlasoru = Path.Combine(Application.dataPath, "Script");

        Assert.IsTrue(Directory.Exists(oyunKlasoru),
            "Oyun kodu klasoru bulunamadi: " + oyunKlasoru);

        string[] dosyalar = Directory.GetFiles(
            oyunKlasoru, "*.cs", SearchOption.AllDirectories);

        int tarananDosyaSayisi = 0;
        StringBuilder hatalar = new StringBuilder();

        foreach (string dosya in dosyalar)
        {
            string yol = dosya.Replace('\\', '/');
            if (yol.Contains("/Editor/") || yol.Contains("/Tests/"))
                continue;

            tarananDosyaSayisi++;

            string kaynak = KodMetniniHazirla(File.ReadAllText(dosya));

            foreach (Match eslesme in Regex.Matches(kaynak, desen))
            {
                int satir = 1;
                for (int i = 0; i < eslesme.Index; i++)
                {
                    if (kaynak[i] == '\n')
                        satir++;
                }

                hatalar.AppendLine(
                    yol + ":" + satir + " -> " + eslesme.Value.Trim()
                );
            }
        }

        Assert.Greater(tarananDosyaSayisi, 0,
            "Hicbir oyun kodu taranmadi!");

        Assert.IsTrue(hatalar.Length == 0,
            "Yasak API kullanimi bulundu:\n" + hatalar.ToString());
    }

    [Test]
    public void HazirKoleksiyonlarKullanilmiyor()
    {
        YasakCagrilariKontrolEt(YasakKoleksiyonDeseni);
    }

    [Test]
    public void HazirSiralamaMetotlariKullanilmiyor()
    {
        YasakCagrilariKontrolEt(YasakSiralamaDeseni);
    }

    [Test]
    public void Tarayici_YasakKodlariYakalayipYorumlariYokSayar()
    {
        Assert.IsTrue(Regex.IsMatch(
            KodMetniniHazirla("new System.Collections.Generic.Stack<int>();"),
            YasakKoleksiyonDeseni));

        Assert.IsTrue(Regex.IsMatch(
            KodMetniniHazirla("new Queue<int>();"),
            YasakKoleksiyonDeseni));

        Assert.IsTrue(Regex.IsMatch(
            KodMetniniHazirla("new LinkedList<int>();"),
            YasakKoleksiyonDeseni));

        Assert.IsTrue(Regex.IsMatch(
            KodMetniniHazirla("new PriorityQueue<int, int>();"),
            YasakKoleksiyonDeseni));

        Assert.IsTrue(Regex.IsMatch(
            KodMetniniHazirla("liste.Sort();"), YasakSiralamaDeseni));

        Assert.IsTrue(Regex.IsMatch(
            KodMetniniHazirla("Array.Sort(dizi);"), YasakSiralamaDeseni));

        Assert.IsTrue(Regex.IsMatch(
            KodMetniniHazirla("dizi.OrderBy(x => x);"), YasakSiralamaDeseni));

        Assert.IsFalse(Regex.IsMatch(
            KodMetniniHazirla("// Stack<int> hazir yigin\nDiziYigini<int> yigin;"),
            YasakKoleksiyonDeseni));

        Assert.IsFalse(Regex.IsMatch(
            KodMetniniHazirla("string metin = \"Array.Sort(dizi);\";"),
            YasakSiralamaDeseni));
    }
}
