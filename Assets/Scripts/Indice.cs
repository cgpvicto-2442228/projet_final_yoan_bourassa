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

    public override void Interagir(string texte)
    {
        controleurJeu.indice.SetActive(true);
        // code appris grâce à la documentation d'unity https://docs.unity.com/en-us/engine/6000.7/script-reference/unityengine/cursor/lockstate
        Cursor.lockState = CursorLockMode.None;
        controleurJeu.enInteraction = true;
        texteIndice.text = texte;
    }

    public void Fermer()
    {
        controleurJeu.indice.SetActive(false);
        // code appris grâce à la documentation d'unity https://docs.unity.com/en-us/engine/6000.7/script-reference/unityengine/cursor/lockstate
        Cursor.lockState = CursorLockMode.Locked;
        controleurJeu.enInteraction = false;
    }
}