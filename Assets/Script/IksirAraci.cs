using UnityEngine;
using System.Collections;

public class IksirAraci : MonoBehaviour
{
    public string islemAdi;

    public IksirYoneticisi iksirYoneticisi;
    public HavanYoneticisi havanYoneticisi;

    public Transform hareketEdecekArac;

    public float animasyonSuresi = 1f;
    public float hareketMiktari = 0.15f;
    public float sallanmaAcisi = 15f;

    private bool animasyonOynuyor;

    private Vector3 baslangicKonumu;
    private Quaternion baslangicDonusu;

    public void OnMouseDown()
    {
        if (animasyonOynuyor)
        {
            return;
        }

        if (islemAdi == "TozuAl")
        {
            if (havanYoneticisi != null)
            {
                havanYoneticisi.TozuAl();
            }

            return;
        }

        if (islemAdi == "Ezme")
        {
            if (havanYoneticisi != null &&
                havanYoneticisi.EzmeyiBaslat())
            {
                if (hareketEdecekArac != null &&
                    animasyonSuresi > 0)
                {
                    StartCoroutine(AraciHareketEttir());
                }
                else
                {
                    havanYoneticisi.MalzemeyiEz();
                }
            }
        }
        else if (iksirYoneticisi != null)
        {
            if (islemAdi == "Karistirma")
            {
                if (iksirYoneticisi.kazanYoneticisi == null ||
                    iksirYoneticisi.kazanYoneticisi.KazanBosMu())
                {
                    return;
                }

                iksirYoneticisi.IslemYap(islemAdi);

                if (hareketEdecekArac != null &&
                    animasyonSuresi > 0)
                {
                    StartCoroutine(AraciHareketEttir());
                }
            }
            else
            {
                iksirYoneticisi.IslemYap(islemAdi);
            }
        }
    }

    private IEnumerator AraciHareketEttir()
    {
        animasyonOynuyor = true;

        baslangicKonumu = hareketEdecekArac.localPosition;
        baslangicDonusu = hareketEdecekArac.localRotation;

        float gecenSure = 0f;

        while (gecenSure < animasyonSuresi)
        {
            float ilerleme = gecenSure / animasyonSuresi;

            if (islemAdi == "Ezme")
            {
                float hareket = Mathf.Abs(
                    Mathf.Sin(ilerleme * Mathf.PI * 3f));

                hareketEdecekArac.localPosition =
                    baslangicKonumu -
                    Vector3.up * hareket * hareketMiktari;
            }
            else if (islemAdi == "Karistirma")
            {
                float hareket = Mathf.Sin(
                    ilerleme * Mathf.PI * 6f);

                hareketEdecekArac.localRotation =
                    baslangicDonusu *
                    Quaternion.Euler(0, 0,
                        hareket * sallanmaAcisi);

                hareketEdecekArac.localPosition =
                    baslangicKonumu +
                    Vector3.right * hareket * hareketMiktari;
            }

            gecenSure += Time.deltaTime;

            yield return null;
        }

        HareketiSifirla();

        if (islemAdi == "Ezme" && havanYoneticisi != null)
        {
            havanYoneticisi.MalzemeyiEz();
        }
    }

    private void HareketiSifirla()
    {
        if (hareketEdecekArac != null)
        {
            hareketEdecekArac.localPosition = baslangicKonumu;
            hareketEdecekArac.localRotation = baslangicDonusu;
        }

        animasyonOynuyor = false;
    }

    private void OnDisable()
    {
        if (animasyonOynuyor)
        {
            StopAllCoroutines();
            HareketiSifirla();

            if (islemAdi == "Ezme" && havanYoneticisi != null)
            {
                havanYoneticisi.EzmeyiIptalEt();
            }
        }
    }
}