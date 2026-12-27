public class Musteri
{
    public string musteriAdi;
    public string istenenIksir;
    public int gorselIndeksi;
    public string siparisRepligi;
    public string dogruReplik;
    public string yanlisReplik;

    public Musteri(string ad, string iksir, int indeks,
        string siparis = "", string dogru = "", string yanlis = "")
    {
        musteriAdi = ad;
        istenenIksir = iksir;
        gorselIndeksi = indeks;
        siparisRepligi = siparis;
        dogruReplik = dogru;
        yanlisReplik = yanlis;
    }
}