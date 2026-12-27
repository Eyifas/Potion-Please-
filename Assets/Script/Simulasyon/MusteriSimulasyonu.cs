public sealed class MusteriSimulasyonu
{
    private readonly DaireselKuyruk<Musteri> musteriler = new DaireselKuyruk<Musteri>();
    private readonly OncelikKuyrugu<Musteri> acilMusteriler = new OncelikKuyrugu<Musteri>();

    private readonly Musteri[] acilSablonlari;
    private readonly int[] acilOncelikleri;
    private int normalMusteriSayisi;
    private bool teslimEdildi;

    public Musteri AktifMusteri { get; private set; }
    public bool AktifMusteriAcil { get; private set; }
    public int Para { get; private set; }

    public MusteriSimulasyonu(Musteri[] normal, Musteri[] acil, int[] oncelikler)
    {
        acilSablonlari = acil;
        acilOncelikleri = oncelikler;

        if (normal != null)
        {
            foreach (Musteri musteri in normal)
                if (musteri != null) musteriler.Ekle(musteri);
        }
        SiradakiMusteriyiSec();
    }

    private void AcilMusterileriOlustur()
    {
        if (acilSablonlari == null || acilOncelikleri == null) return;

        for (int i = 0; i < acilSablonlari.Length && i < acilOncelikleri.Length; i++)
        {
            Musteri sablon = acilSablonlari[i];
            if (sablon == null) continue;

            Musteri yeniMusteri = new Musteri(sablon.musteriAdi,
                sablon.istenenIksir, sablon.gorselIndeksi,
                sablon.siparisRepligi, sablon.dogruReplik, sablon.yanlisReplik);
            acilMusteriler.Ekle(yeniMusteri, acilOncelikleri[i]);
        }
    }

    private void SiradakiMusteriyiSec()
    {
        if (acilMusteriler.ElemanSayisi > 0)
        {
            AktifMusteri = acilMusteriler.IlkElemaniGetir();
            AktifMusteriAcil = true;
        }
        else if (musteriler.ElemanSayisi > 0)
        {
            AktifMusteri = musteriler.IlkElemaniGetir();
            AktifMusteriAcil = false;
        }
        else
        {
            AktifMusteri = null;
            AktifMusteriAcil = false;
        }
    }

    public bool IksiriTeslimEt(string iksirAdi)
    {
        if (AktifMusteri == null || teslimEdildi || string.IsNullOrEmpty(iksirAdi))
            return false;
        teslimEdildi = true;
        bool dogru = AktifMusteri.istenenIksir == iksirAdi;
        if (dogru) Para += 10;
        return dogru;
    }

    public void SonrakiMusteri()
    {
        if (AktifMusteri == null) return;

        if (AktifMusteriAcil)
            acilMusteriler.Cikar();
        else
        {
            Musteri ayrilan = musteriler.Cikar();
            musteriler.Ekle(ayrilan);
            normalMusteriSayisi++;
            if (normalMusteriSayisi >= 4)
            {
                AcilMusterileriOlustur();
                normalMusteriSayisi = 0;
            }
        }
        teslimEdildi = false;
        SiradakiMusteriyiSec();
    }
}
