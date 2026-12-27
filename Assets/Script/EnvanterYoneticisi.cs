using UnityEngine;
using UnityEngine.UI;

public class EnvanterYoneticisi : MonoBehaviour
{
    private Malzeme[] malzemeler = new Malzeme[6];

    public Image[] malzemeGorselleri;

    private void Start()
    {
      EnvanteriGuncelle();
    }

    public bool MalzemeEkle(Malzeme yeniMalzeme)
    {
      for(int i=0; i <malzemeler.Length; i++)
      {
         if(malzemeler[i] == null)
         {
            malzemeler[i] = yeniMalzeme;
            EnvanteriGuncelle();
            return true;
         }
      }
      return false;
    }

    private void EnvanteriGuncelle()
    {
      for(int i=0; i < malzemeler.Length; i++)
      {
         if(malzemeler[i] !=null)
         {
            malzemeGorselleri[i].sprite = malzemeler[i].MalzemeGorseli;
            malzemeGorselleri[i].enabled = true;
         }
         else
         {
         malzemeGorselleri[i].sprite = null;
         malzemeGorselleri[i].enabled = false;
         }
      }
    }
   
    public void MalzemeCikar(int indeks)
    {
      if(indeks < malzemeler.Length && indeks >= 0 && malzemeler[indeks] != null)
      {
         malzemeler[indeks] = null;
         EnvanteriGuncelle();
      }   
    }

    public Malzeme MalzemeyiGetir(int indeks)
    {
      if(indeks < malzemeler.Length && indeks >= 0 )
      {
         return malzemeler[indeks];
      }
      
      return null;
    }
}