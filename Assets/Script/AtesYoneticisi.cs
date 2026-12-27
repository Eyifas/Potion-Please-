using UnityEngine;

public class AtesYoneticisi : MonoBehaviour
{
    public GameObject atesGorseli;
    public IksirYoneticisi iksirYoneticisi;
    public KazanYoneticisi kazanYoneticisi;

    public float yanmaSuresi = 2f;

    private void Start()
    {
        AtesiSondur();
    }

    private void OnMouseDown()
    {
        if (atesGorseli == null ||
            iksirYoneticisi == null ||
            kazanYoneticisi == null)
        {
            return;
        }

        if (kazanYoneticisi.KazanBosMu())
        {
            Debug.Log("Kazan bos!");
            return;
        }

        if (atesGorseli.activeSelf)
        {
            return;
        }

        atesGorseli.SetActive(true);

        iksirYoneticisi.IslemYap("Kaynatma");

        Invoke(nameof(AtesiSondur), yanmaSuresi);
    }

    private void AtesiSondur()
    {
        if (atesGorseli != null)
        {
            atesGorseli.SetActive(false);
        }
    }

    private void OnDisable()
    {
        CancelInvoke();
        AtesiSondur();
    }
}