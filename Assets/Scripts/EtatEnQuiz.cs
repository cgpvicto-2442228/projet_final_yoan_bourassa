using Unity.VisualScripting;
using UnityEngine;

/// <summary>
/// État de la télévision lorsqu'elle est en quiz.
/// </summary>
public class EtatEnQuiz : EtatTelevision
{
    private ControleurJeu controleurJeu;

    /// <summary>
    /// Effectue des traitements pour que la télévision soit en quiz.
    /// </summary>
    /// <param name="television">La télévision qui est en quiz.</param>
    public override void OnEntrer(Television television)
    {
        controleurJeu = ControleurJeu.Instance;

        if (!controleurJeu.cadenasOuvert)
        {
            controleurJeu.quiz.SetActive(true);
        }
        else
        {
            controleurJeu.quizcodeFinal.SetActive(true);
        }
        // code appris grâce à la documentation d'unity https://docs.unity.com/en-us/engine/6000.7/script-reference/unityengine/cursor/lockstate
        Cursor.lockState = CursorLockMode.None;
        controleurJeu.enInteraction = true;
    }

    /// <summary>
    /// Effectue les traitements lorsque la télévision est en quiz.
    /// </summary>
    /// <param name="television">La télévision qui est en quiz.</param>
    /// <returns>L'état de la télévision à la prochaine frame.</returns>
    public override EtatTelevision OnExecuter(Television television)
    {
        if (television.changerEtat)
        {
            television.changerEtat = false;

            return new EtatAllume();
        }

        return this;
    }

    /// <summary>
    /// Effectue des traitements pour que la télévision quitte l'état en quiz.
    /// </summary>
    /// <param name="television"></param>
    public override void OnSortir(Television television)
    {
        if (!controleurJeu.cadenasOuvert)
        {
            controleurJeu.quiz.SetActive(false);
        }
        else
        {
            controleurJeu.quizcodeFinal.SetActive(false);
        }
        // code appris grâce à la documentation d'unity https://docs.unity.com/en-us/engine/6000.7/script-reference/unityengine/cursor/lockstate
        Cursor.lockState = CursorLockMode.Locked;
        controleurJeu.enInteraction = false;
    }
}