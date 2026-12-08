using UnityEngine;

public class OdaYoneticisi : MonoBehaviour
{
    public GameObject[] odalar;

    private int aktifOda = 0;
    
    private void Start()
    {
      OdalariGuncelle();
    }

    private void OdalariGuncelle()
    {
      for (int i=0; i < odalar.Length;i++)
      {
         odalar[i].SetActive(i == aktifOda);
      }
    }

    public void SonrakiOda()
    {
      if(aktifOda < odalar.Length-1)
      {
         aktifOda++;
         OdalariGuncelle();
      }
    }
    
    public void OncekiOda()
    {
      if(aktifOda > 0)
      {
         aktifOda--;
         OdalariGuncelle();
      }
    }
}