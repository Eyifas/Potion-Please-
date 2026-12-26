using UnityEngine;

public class OdaYoneticisi : MonoBehaviour
{
    public GameObject[] odalar;

    public GameObject[] karsilamaArayuzleri;
    public GameObject[] iksirArayuzleri;

    private int aktifOda = 0;

    private void Start()
    {
        OdalariGuncelle();
    }

    private void OdalariGuncelle()
    {
        for (int i = 0; i < odalar.Length; i++)
        {
            odalar[i].SetActive(i == aktifOda);
        }

        foreach (GameObject arayuz in karsilamaArayuzleri)
        {
            if (arayuz != null)
            {
                arayuz.SetActive(aktifOda == 0);
            }
        }

        foreach (GameObject arayuz in iksirArayuzleri)
        {
            if (arayuz != null)
            {
                arayuz.SetActive(aktifOda == 2);
            }
        }
    }

    public void SonrakiOda()
    {
        if (aktifOda < odalar.Length - 1)
        {
            aktifOda++;
            OdalariGuncelle();
        }
    }

    public void OncekiOda()
    {
        if (aktifOda > 0)
        {
            aktifOda--;
            OdalariGuncelle();
        }
    }
}