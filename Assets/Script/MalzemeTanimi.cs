using UnityEngine;

[CreateAssetMenu(menuName = "Potion Please/Malzeme Tanimi")]
public sealed class MalzemeTanimi : ScriptableObject
{
    [SerializeField] private string malzemeAdi;
    [SerializeField] private string gorunenAd;
    [SerializeField] private Sprite malzemeGorseli;

    public string MalzemeAdi => malzemeAdi;
    public string GorunenAd => gorunenAd;
    public Sprite MalzemeGorseli => malzemeGorseli;

#if UNITY_EDITOR
    public void EditorKur(string ad, string ingilizceAd, Sprite gorsel)
    {
        malzemeAdi = ad;
        gorunenAd = ingilizceAd;
        malzemeGorseli = gorsel;
    }
#endif
}
