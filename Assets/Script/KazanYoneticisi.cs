using UnityEngine;
using System.Collections.Generic;

public class KazanYoneticisi : MonoBehaviour
{
   private Stack<Malzeme> kazandakiMalzemeler = new Stack<Malzeme>();

   public EnvanterYoneticisi envanterYoneticisi;

   public void KazanaMalzemeEkle(Malzeme yeniMalzeme)
   { 

      if(yeniMalzeme != null)
      {
         kazandakiMalzemeler.Push(yeniMalzeme);
      }
   }

   public void SonMalzemeyiGeriAl()
   {
      if(kazandakiMalzemeler.Count > 0)
      {
         Malzeme sonMalzeme = kazandakiMalzemeler.Peek();
         
         bool eklendi = envanterYoneticisi.MalzemeEkle(sonMalzeme);
         if(eklendi == true)
         {
            kazandakiMalzemeler.Pop();
         }
      }
   }
    
}
