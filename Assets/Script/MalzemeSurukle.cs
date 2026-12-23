using UnityEngine;
using UnityEngine.EventSystems;

public class MalzemeSurukle : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
   private RectTransform malzemeKonumu;
   private Vector2 baslangicKonumu;
   private Canvas anaCanvas;

   public EnvanterYoneticisi envanterYoneticisi;
   public KazanYoneticisi kazanYoneticisi;
   public int kutucukIndeksi;
   public Collider2D kazanAlani;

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
      malzemeKonumu.anchoredPosition += eventData.delta/anaCanvas.scaleFactor;
   }

   public void OnEndDrag(PointerEventData eventData)
   {
      Vector2 bırakmaKonumu = Camera.main.ScreenToWorldPoint(eventData.position);

      if(kazanAlani.isActiveAndEnabled && kazanAlani.OverlapPoint(bırakmaKonumu))
      {
         Debug.Log("Malzeme kazana birakildi!");
         Malzeme suruklenenMalzeme = envanterYoneticisi.MalzemeyiGetir(kutucukIndeksi);

         if(suruklenenMalzeme != null)
         {
            kazanYoneticisi.KazanaMalzemeEkle(suruklenenMalzeme);
            envanterYoneticisi.MalzemeCikar(kutucukIndeksi);
         }
      }
      malzemeKonumu.anchoredPosition = baslangicKonumu;
   }
    
}
