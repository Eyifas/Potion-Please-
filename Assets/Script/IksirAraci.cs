using UnityEngine;

public class IksirAraci : MonoBehaviour
{
    public string islemAdi;
    public IksirYoneticisi iksirYoneticisi;

    public void OnMouseDown()
    {
      iksirYoneticisi.IslemYap(islemAdi);
      Debug.Log("Tiklanan arac: " + islemAdi);
    }
}
