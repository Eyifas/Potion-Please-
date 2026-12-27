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

        if (suruklenenMalzeme != null)
        {
            if (havanAlani != null &&
                havanAlani.isActiveAndEnabled &&
                havanAlani.OverlapPoint(birakmaKonumu))
            {
                if (havanYoneticisi != null &&
                    havanYoneticisi.HavanaMalzemeEkle(suruklenenMalzeme))
                {
                    envanterYoneticisi.MalzemeCikar(kutucukIndeksi);
                }
            }
            else if (kazanAlani != null &&
                     kazanAlani.isActiveAndEnabled &&
                     kazanAlani.OverlapPoint(birakmaKonumu))
            {
                if (suruklenenMalzeme.TozMu())
                {
                    if (havanYoneticisi != null &&
                        havanYoneticisi.TozuKazanaAktar(suruklenenMalzeme))
                    {
                        envanterYoneticisi.MalzemeCikar(kutucukIndeksi);

                        Destroy(suruklenenMalzeme.gameObject);
                    }
                }
                else if (kazanYoneticisi != null)
                {
                    kazanYoneticisi.KazanaMalzemeEkle(suruklenenMalzeme);

                    envanterYoneticisi.MalzemeCikar(kutucukIndeksi);
                }
            }
        }

        malzemeKonumu.anchoredPosition = baslangicKonumu;
    }
}