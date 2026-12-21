using UnityEngine;

public class Parametres : MonoBehaviour
{
    ControleurJeu controleurJeu;

    private void Start()
    {
        controleurJeu = ControleurJeu.Instance;
    }

    /// <summary>
    /// Ferme l'interface 2D des paramètres, reverrouille le curseur et redonne la possibilité au joueur de se déplacer, tourner la caméra et interagir.
    /// </summary>
    public void Fermer()
    {
        controleurJeu.parametres.SetActive(false);
        // code appris grâce à la documentation d'unity https://docs.unity.com/en-us/engine/6000.7/script-reference/unityengine/cursor/lockstate
        Cursor.lockState = CursorLockMode.Locked;
        controleurJeu.enInteraction = false;
    }
}