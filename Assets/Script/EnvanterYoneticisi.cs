using UnityEngine;
using UnityEngine.UI;

public class EnvanterYoneticisi : MonoBehaviour
{
    private readonly EnvanterModeli<Malzeme> model =
        new EnvanterModeli<Malzeme>(6, malzeme => malzeme == null);

    public Image[] malzemeGorselleri;

    private void Start()
    {
      EnvanteriGuncelle();
    }

    public bool MalzemeEkle(Malzeme yeniMalzeme)
    {
        bool eklendi = model.Ekle(yeniMalzeme);
        if (eklendi) EnvanteriGuncelle();
        return eklendi;
    }

    private void EnvanteriGuncelle()
    {
        for (int i = 0; i < model.Kapasite; i++)
        {
            Malzeme malzeme = model.Getir(i);
            malzemeGorselleri[i].sprite = malzeme != null ?
                malzeme.MalzemeGorseli : null;
            malzemeGorselleri[i].enabled = malzeme != null;
        }
    }

    public void MalzemeCikar(int indeks)
    {
        if (model.Cikar(indeks)) EnvanteriGuncelle();
    }

    public Malzeme MalzemeyiGetir(int indeks)
    {
        return model.Getir(indeks);
    }
}
