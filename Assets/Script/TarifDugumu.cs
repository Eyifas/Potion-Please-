public class TarifDugumu
{
    public string tarifAdi;

    public TarifDugumu onceki;
    public TarifDugumu sonraki;
    public IksirAdimlari ilkAdim;
    public string[] gerekliMalzemeler;

    public TarifDugumu(string ad)
    {
        tarifAdi = ad;
    }
}