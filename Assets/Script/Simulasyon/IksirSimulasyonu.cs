using System;

public sealed class IksirSimulasyonu
{
    private IksirAdimlari ilkYapilanAdim;
    private IksirAdimlari sonYapilanAdim;

    public string HazirlananIksirAdi { get; private set; }

    public void IslemEkle(string yapilanIslem)
    {
        IksirAdimlari yeniAdim = new IksirAdimlari(yapilanIslem);
        if (ilkYapilanAdim == null)
            ilkYapilanAdim = yeniAdim;
        else
            sonYapilanAdim.sonraki = yeniAdim;

        sonYapilanAdim = yeniAdim;
    }

    public bool IslemlerDogruMu(IksirAdimlari beklenenIlkAdim)
    {
        if (beklenenIlkAdim == null) return false;

        IksirAdimlari beklenen = beklenenIlkAdim;
        IksirAdimlari yapilan = ilkYapilanAdim;
        while (beklenen != null && yapilan != null)
        {
            if (beklenen.islemAdi != yapilan.islemAdi) return false;
            beklenen = beklenen.sonraki;
            yapilan = yapilan.sonraki;
        }
        return beklenen == null && yapilan == null;
    }

    public string IksiriOlustur(TarifDugumu ilkTarif,
        Func<string[], bool> malzemelerDogruMu)
    {
        if (!string.IsNullOrEmpty(HazirlananIksirAdi))
            return HazirlananIksirAdi;

        HazirlananIksirAdi = "Hatali Iksir";
        TarifDugumu tarif = ilkTarif;

        while (tarif != null)
        {
            if (malzemelerDogruMu(tarif.gerekliMalzemeler) &&
                IslemlerDogruMu(tarif.ilkAdim))
            {
                HazirlananIksirAdi = tarif.tarifAdi;
                break;
            }

            tarif = tarif.sonraki;
        }
        return HazirlananIksirAdi;
    }

    public void IslemleriSifirla()
    {
        ilkYapilanAdim = null;
        sonYapilanAdim = null;
    }

    public string HazirIksiriAl()
    {
        string alinan = HazirlananIksirAdi;
        HazirlananIksirAdi = null;
        return alinan;
    }
}
