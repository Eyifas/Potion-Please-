using UnityEngine;

[CreateAssetMenu(menuName = "Potion Please/Tarif Tanimi")]
public sealed class TarifTanimi : ScriptableObject
{
    [SerializeField] private string tarifAdi;
    [SerializeField] private string gorunenAd;
    [SerializeField, TextArea] private string aciklama;
    [SerializeField] private Sprite gorsel;
    [SerializeField] private string[] gerekliMalzemeler;
    [SerializeField] private string[] islemler;

    public string TarifAdi => tarifAdi;
    public string GorunenAd => gorunenAd;
    public string Aciklama => aciklama;
    public Sprite Gorsel => gorsel;
    public string[] GerekliMalzemeler => gerekliMalzemeler;
    public string[] Islemler => islemler;

#if UNITY_EDITOR
    public void EditorKur(string ad, string ingilizceAd, string metin,
        Sprite sprite, string[] malzemeler, string[] adimlar)
    {
        tarifAdi = ad;
        gorunenAd = ingilizceAd;
        aciklama = metin;
        gorsel = sprite;
        gerekliMalzemeler = malzemeler;
        islemler = adimlar;
    }
#endif
}
