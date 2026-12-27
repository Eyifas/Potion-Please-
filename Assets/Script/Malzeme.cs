using UnityEngine;

public class Malzeme : MonoBehaviour
{
    [SerializeField] private MalzemeTanimi tanim;

    // Eski Inspector verileri ve sadece oyun sirasinda uretilen toz icin.
    public string malzemeAdi;
    public Sprite malzemeGorseli;
    public EnvanterYoneticisi envanterYoneticisi;

    [HideInInspector]
    public Malzeme[] tozIcerigi;

    public MalzemeTanimi Tanim => tanim;
    public string MalzemeAdi => tanim != null ? tanim.MalzemeAdi : malzemeAdi;
    public Sprite MalzemeGorseli => tanim != null ? tanim.MalzemeGorseli : malzemeGorseli;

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