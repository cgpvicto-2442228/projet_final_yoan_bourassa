using TMPro;
using UnityEngine;

public class Cadenas : MonoBehaviour
{
    /// <summary>
    /// Alias pour accès rapide au singleton du contrôleur de jeu.
    /// </summary>
    private ControleurJeu controleurJeu;

    private int[,] chiffres = new int[3, 4];

    // Code appris de la documentation d'unity https://docs.unity.com/en-us/engine/6000.5/manual/scripting/compilation-and-code-reload/script-serialization/analyzer#uac1009
    [System.Serializable]
    public class TextesChiffresColonne
    {
        public TMP_Text[] textes = new TMP_Text[3];
    }
    public TextesChiffresColonne[] textesChiffresColonne = new TextesChiffresColonne[4];

    private void Start()
    {
        controleurJeu = ControleurJeu.Instance;

        for (int i = 0; i < chiffres.GetLength(1); i++)
        {
            chiffres[0, i] = 9;
            chiffres[1, i] = 0;
            chiffres[2, i] = 1;
        }
    }

    public void InteragirCadenas()
    {
        controleurJeu.cadenas.SetActive(true);
        // code appris grâce à la documentation d'unity https://docs.unity.com/en-us/engine/6000.7/script-reference/unityengine/cursor/lockstate
        Cursor.lockState = CursorLockMode.None;
        controleurJeu.enInteraction = true;
    }

    public void FermerCadenas()
    {
        controleurJeu.cadenas.SetActive(false);
        // code appris grâce à la documentation d'unity https://docs.unity.com/en-us/engine/6000.7/script-reference/unityengine/cursor/lockstate
        Cursor.lockState = CursorLockMode.Locked;
        controleurJeu.enInteraction = false;
        Debug.Log(chiffres[1, 0] + " " + chiffres[1, 1] + " " + chiffres[1, 2] + " " + chiffres[1, 3]);
        string code = chiffres[1, 0].ToString() + chiffres[1, 1].ToString() + chiffres[1, 2].ToString() + chiffres[1, 3].ToString();
        if (controleurJeu.codeCadenas == code)
        {
            controleurJeu.cadenasOuvert = true;
            controleurJeu.cadenas3D.SetActive(false);
        }
    }

    public void changerChiffreVersHaut(int positionChiffre)
    {
        if (positionChiffre >= 0 && positionChiffre < 4)
        {
            for (int i = 0; i < chiffres.GetLength(0); i++)
            {
                if (chiffres[i, positionChiffre] == 0)
                {
                    chiffres[i, positionChiffre] = 9;
                }
                else
                {
                    chiffres[i, positionChiffre]--;
                }
                textesChiffresColonne[positionChiffre].textes[i].text = chiffres[i, positionChiffre].ToString();
            }
        }
    }

    public void changerChiffreVersBas(int positionChiffre)
    {
        if (positionChiffre >= 0 && positionChiffre < 4)
        {
            for (int i = 0; i < chiffres.GetLength(0); i++)
            {
                if (chiffres[i, positionChiffre] == 9)
                {
                    chiffres[i, positionChiffre] = 0;
                }
                else
                {
                    chiffres[i, positionChiffre]++;
                }
                textesChiffresColonne[positionChiffre].textes[i].text = chiffres[i, positionChiffre].ToString();
            }
        }
    }
}