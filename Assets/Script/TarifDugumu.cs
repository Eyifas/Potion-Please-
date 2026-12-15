public class TarifDugumu
{
    public string tarifAdi;

    public TarifDugumu onceki;
    public TarifDugumu sonraki;

    public TarifDugumu(string ad)
    {
        tarifAdi = ad;
    }
}