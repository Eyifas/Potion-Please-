using UnityEngine;
using UnityEngine.EventSystems;

public class MalzemeSurukle : MonoBehaviour,
    IBeginDragHandler, IDragHandler, IEndDragHandler
{
    private RectTransform malzemeKonumu;
    private Vector2 baslangicKonumu;
    private Canvas anaCanvas;

    public EnvanterYoneticisi envanterYoneticisi;
    public KazanYoneticisi kazanYoneticisi;
    public HavanYoneticisi havanYoneticisi;

    public int kutucukIndeksi;

    public Collider2D kazanAlani;
    public Collider2D havanAlani;

    public void Start()
    {
        malzemeKonumu = GetComponent<RectTransform>();
        anaCanvas = GetComponentInParent<Canvas>();
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        baslangicKonumu = malzemeKonumu.anchoredPosition;
    }

    public void OnDrag(PointerEventData eventData)
    {
        malzemeKonumu.anchoredPosition +=
            eventData.delta / anaCanvas.scaleFactor;
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        Vector2 birakmaKonumu =
            Camera.main.ScreenToWorldPoint(eventData.position);

        Malzeme suruklenenMalzeme =
            envanterYoneticisi.MalzemeyiGetir(kutucukIndeksi);

        Debug.Log(
            "Havan alani: " + (havanAlani != null) +
            " | Aktif: " + (havanAlani != null && havanAlani.isActiveAndEnabled) +
            " | Algilandi: " + (havanAlani != null && havanAlani.OverlapPoint(birakmaKonumu)) +
            " | Yonetici: " + (havanYoneticisi != null) +
            " | Malzeme: " + (suruklenenMalzeme != null)
        );

        if (suruklenenMalzeme != null)
        {
            if (havanAlani != null &&
                havanAlani.isActiveAndEnabled &&
                havanAlani.OverlapPoint(birakmaKonumu))
            {
                Debug.Log("Havan algilandi!");

                if (havanYoneticisi != null &&
                    havanYoneticisi.HavanaMalzemeEkle(suruklenenMalzeme))
                {
                    envanterYoneticisi.MalzemeCikar(kutucukIndeksi);
                }
                else
                {
                    Debug.Log("Havana malzeme eklenemedi!");
                }
            }
            else if (kazanAlani != null &&
                     kazanAlani.isActiveAndEnabled &&
                     kazanAlani.OverlapPoint(birakmaKonumu))
            {
                kazanYoneticisi.KazanaMalzemeEkle(suruklenenMalzeme);

                envanterYoneticisi.MalzemeCikar(kutucukIndeksi);

                Debug.Log("Malzeme kazana birakildi!");
            }
        }

        malzemeKonumu.anchoredPosition = baslangicKonumu;
    }
}