using TMPro;
using UnityEngine;

public class Indice : Interactif
{
    [SerializeField]
    private TMP_Text texteIndice;

    private ControleurJeu controleurJeu;
    private void Start()
    {
        controleurJeu = ControleurJeu.Instance;
    }

    /// <summary>
    /// Affiche le message de l'indice sur un image 2D
    /// </summary>
    /// <param name="texte"></param>
    public override void Interagir(string texte)
    {
        controleurJeu.indice.SetActive(true);
        // code appris grâce à la documentation d'unity https://docs.unity.com/en-us/engine/6000.7/script-reference/unityengine/cursor/lockstate
        Cursor.lockState = CursorLockMode.None;
        controleurJeu.enInteraction = true;
        texteIndice.text = texte;
    }

    /// <summary>
    /// Ferme l'indice 2D
    /// </summary>
    public void Fermer()
    {
        controleurJeu.indice.SetActive(false);
        // code appris grâce à la documentation d'unity https://docs.unity.com/en-us/engine/6000.7/script-reference/unityengine/cursor/lockstate
        Cursor.lockState = CursorLockMode.Locked;
        controleurJeu.enInteraction = false;
    }
}