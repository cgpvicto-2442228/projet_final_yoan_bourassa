using UnityEngine;
using UnityEngine.UI;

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

    /// <summary>
    /// Bascule le volume du son entre 0 et 0.3
    /// </summary>
    public void Son()
    {
        if (controleurJeu.musiqueFond.volume == 0)
        {
            controleurJeu.musiqueFond.volume = 0.3f;
            controleurJeu.effetSonore.volume = 1;
            controleurJeu.parametres.GetComponent<Image>().sprite = controleurJeu.imageParametresAvecSon;
        }
        else
        {
            controleurJeu.musiqueFond.volume = 0;
            controleurJeu.effetSonore.volume = 0;
            controleurJeu.parametres.GetComponent<Image>().sprite = controleurJeu.imageParametresSansSon;
        }
    }
}