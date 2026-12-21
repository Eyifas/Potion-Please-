using UnityEngine;

public class Malzeme : MonoBehaviour
{
    public string malzemeAdi;
    public Sprite malzemeGorseli;
    public EnvanterYoneticisi envanterYoneticisi;

    private void OnMouseDown()
    {
      Debug.Log("malzeme eklendi" + malzemeAdi);
      envanterYoneticisi.MalzemeEkle(this);
    }
}