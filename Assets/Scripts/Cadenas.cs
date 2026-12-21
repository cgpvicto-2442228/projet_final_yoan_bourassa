using TMPro;
using UnityEngine;

/// <summary>
/// Le cadenas.
/// </summary>
public class Cadenas : Interactif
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

    /// <summary>
    /// Affiche l'interface 2D du cadenas, libère le curseur et bloque les déplacements, la rotation de la caméra et les autres interactions du joueur.
    /// </summary>
    public override void Interagir()
    {
        controleurJeu.cadenas.SetActive(true);
        // code appris grâce à la documentation d'unity https://docs.unity.com/en-us/engine/6000.7/script-reference/unityengine/cursor/lockstate
        Cursor.lockState = CursorLockMode.None;
        controleurJeu.enInteraction = true;
    }

    /// <summary>
    /// Ferme l'interface 2D du cadenas, reverrouille le curseur et redonne la possibilité au joueur de se déplacer, tourner la caméra et interagir.
    /// De plus, si le code entré est correct, marque le cadenas comme ouvert et fait disparaître le cadenas 3D ce qui débloque la porte.
    /// </summary>
    public void Fermer()
    {
        controleurJeu.cadenas.SetActive(false);
        // code appris grâce à la documentation d'unity https://docs.unity.com/en-us/engine/6000.7/script-reference/unityengine/cursor/lockstate
        Cursor.lockState = CursorLockMode.Locked;
        controleurJeu.enInteraction = false;
        Debug.Log(chiffres[1, 0] + " " + chiffres[1, 1] + " " + chiffres[1, 2] + " " + chiffres[1, 3]);
        string code = chiffres[1, 0].ToString() + chiffres[1, 1].ToString() + chiffres[1, 2].ToString() + chiffres[1, 3].ToString();
        if (controleurJeu.codeCadenas == code)
        {
            controleurJeu.InformerCadenasOuvert();
            controleurJeu.cadenas3D.SetActive(false);
        }
    }

    /// <summary>
    /// Fait baisser de 1 la valeur des chiffres de la colonne du cadenas correspondant au bouton cliqué 
    /// (0 devient 9) et met à jour l'affichage des textes sur l'interface 2D du cadenas.
    /// </summary>
    /// <param name="positionChiffre">Index de la colonne où le bouton a été cliqué.</param>
    public void ChangerChiffreVersHaut(int positionChiffre)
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

    /// <summary>
    /// Fait augmenter de 1 la valeur des chiffres de la colonne du cadenas correspondant au bouton cliqué 
    /// (9 devient 0) et met à jour l'affichage des textes sur l'interface 2D du cadenas.
    /// </summary>
    /// <param name="positionChiffre">Index de la colonne où le bouton a été cliqué.</param>
    public void ChangerChiffreVersBas(int positionChiffre)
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