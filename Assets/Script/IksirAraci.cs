using UnityEngine;

public class IksirAraci : MonoBehaviour
{
    public string islemAdi;

    public IksirYoneticisi iksirYoneticisi;
    public HavanYoneticisi havanYoneticisi;

    public void OnMouseDown()
    {
        if (islemAdi == "Ezme")
        {
            if (havanYoneticisi != null)
            {
                havanYoneticisi.MalzemeyiEz();
            }
        }
        else
        {
            iksirYoneticisi.IslemYap(islemAdi);
        }
    }
}