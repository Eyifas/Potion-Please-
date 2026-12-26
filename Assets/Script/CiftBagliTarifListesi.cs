public class CiftBagliTarifListesi
{
    public TarifDugumu IlkTarif { get; private set; }
    public TarifDugumu SonTarif { get; private set; }
    public int ElemanSayisi { get; private set; }

    public TarifDugumu Ekle(string ad)
    {
        TarifDugumu yeniTarif = new TarifDugumu(ad);

        if (IlkTarif == null)
        {
            IlkTarif = yeniTarif;
            SonTarif = yeniTarif;
        }
        else
        {
            SonTarif.sonraki = yeniTarif;
            yeniTarif.onceki = SonTarif;

            SonTarif = yeniTarif;
        }

        ElemanSayisi++;

        return yeniTarif;
    }
}