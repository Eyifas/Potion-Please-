using UnityEngine;
using System.Collections.Generic;

public class KazanYoneticisi : MonoBehaviour
{
    private Stack<Malzeme> kazandakiMalzemeler =
        new Stack<Malzeme>();

    public EnvanterYoneticisi envanterYoneticisi;

    public void KazanaMalzemeEkle(Malzeme yeniMalzeme)
    {
        if (yeniMalzeme != null)
        {
            kazandakiMalzemeler.Push(yeniMalzeme);
        }
    }

    public void SonMalzemeyiGeriAl()
    {
        if (kazandakiMalzemeler.Count > 0)
        {
            Malzeme sonMalzeme = kazandakiMalzemeler.Peek();

            bool eklendi = envanterYoneticisi.MalzemeEkle(sonMalzeme);

            if (eklendi == true)
            {
                kazandakiMalzemeler.Pop();
            }
        }
    }

    public bool MalzemelerDogruMu(string[] gerekliMalzemeler)
    {
        if (gerekliMalzemeler == null ||
            kazandakiMalzemeler.Count != gerekliMalzemeler.Length)
        {
            return false;
        }

        bool[] eslesenler = new bool[gerekliMalzemeler.Length];

        foreach (Malzeme malzeme in kazandakiMalzemeler)
        {
            if (malzeme == null)
            {
                return false;
            }

            bool bulundu = false;

            for (int i = 0; i < gerekliMalzemeler.Length; i++)
            {
                if (!eslesenler[i] &&
                    malzeme.malzemeAdi == gerekliMalzemeler[i])
                {
                    eslesenler[i] = true;
                    bulundu = true;
                    break;
                }
            }

            if (!bulundu)
            {
                return false;
            }
        }

        return true;
    }

    public void KazaniTemizle()
    {
        kazandakiMalzemeler.Clear();
    }

    public bool KazanBosMu()
    {
        return kazandakiMalzemeler.Count == 0;
    }
}