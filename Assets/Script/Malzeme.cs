using UnityEngine;

public class Malzeme : MonoBehaviour
{
    public string malzemeAdi;
    public Sprite malzemeGorseli;
    public EnvanterYoneticisi envanterYoneticisi;

    [HideInInspector]
    public Malzeme[] tozIcerigi;

    public bool TozMu()
    {
        return tozIcerigi != null && tozIcerigi.Length > 0;
    }

    private void OnMouseDown()
    {
        if (envanterYoneticisi != null && !TozMu())
        {
            envanterYoneticisi.MalzemeEkle(this);
        }
    }
}