using UnityEngine;

[CreateAssetMenu(menuName = "Potion Please/Oyun Verileri")]
public sealed class OyunVerileri : ScriptableObject
{
    [SerializeField] private TarifTanimi[] tarifler;
    [SerializeField] private MalzemeTanimi[] malzemeler;
    [SerializeField] private MusteriTanimi[] normalMusteriler;
    [SerializeField] private MusteriTanimi[] acilMusteriler;

    public TarifTanimi[] Tarifler => tarifler;
    public MalzemeTanimi[] Malzemeler => malzemeler;
    public MusteriTanimi[] NormalMusteriler => normalMusteriler;
    public MusteriTanimi[] AcilMusteriler => acilMusteriler;

    public static OyunVerileri Yukle()
    {
        return Resources.Load<OyunVerileri>("PotionPlease/OyunVerileri");
    }

    public TarifTanimi TarifiBul(string ad)
    {
        if (tarifler == null) return null;
        foreach (TarifTanimi tarif in tarifler)
            if (tarif != null && tarif.TarifAdi == ad) return tarif;
        return null;
    }

    public MalzemeTanimi MalzemeyiBul(string ad)
    {
        if (malzemeler == null) return null;
        foreach (MalzemeTanimi malzeme in malzemeler)
            if (malzeme != null && malzeme.MalzemeAdi == ad) return malzeme;
        return null;
    }

#if UNITY_EDITOR
    public void EditorKur(TarifTanimi[] yeniTarifler,
        MalzemeTanimi[] yeniMalzemeler,
        MusteriTanimi[] normal, MusteriTanimi[] acil)
    {
        tarifler = yeniTarifler;
        malzemeler = yeniMalzemeler;
        normalMusteriler = normal;
        acilMusteriler = acil;
    }
#endif
}
