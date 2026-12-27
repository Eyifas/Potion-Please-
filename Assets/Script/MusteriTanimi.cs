using UnityEngine;

[CreateAssetMenu(menuName = "Potion Please/Musteri Tanimi")]
public sealed class MusteriTanimi : ScriptableObject
{
    [SerializeField] private string musteriAdi;
    [SerializeField] private TarifTanimi istenenTarif;
    [SerializeField] private int gorselIndeksi;
    [SerializeField] private int oncelik;
    [SerializeField, TextArea] private string siparisRepligi;
    [SerializeField, TextArea] private string dogruReplik;
    [SerializeField, TextArea] private string yanlisReplik;

    public int Oncelik => oncelik;

    // Asset'ten ayri bir calisma zamani nesnesi olusturulur.
    public Musteri MusteriOlustur()
    {
        if (istenenTarif == null) return null;

        return new Musteri(musteriAdi, istenenTarif.TarifAdi, gorselIndeksi,
            siparisRepligi, dogruReplik, yanlisReplik);
    }

#if UNITY_EDITOR
    public void EditorKur(string ad, TarifTanimi tarif, int indeks, int sira,
        string siparis, string dogru, string yanlis)
    {
        musteriAdi = ad;
        istenenTarif = tarif;
        gorselIndeksi = indeks;
        oncelik = sira;
        siparisRepligi = siparis;
        dogruReplik = dogru;
        yanlisReplik = yanlis;
    }
#endif
}
