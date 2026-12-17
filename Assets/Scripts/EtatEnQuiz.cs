using UnityEngine;

/// <summary>
/// État de la télévision lorsqu'elle est en quiz.
/// </summary>
public class EtatEnQuiz : EtatTelevision
{
    /// <summary>
    /// Effectue des traitements pour que la télévision soit en quiz.
    /// </summary>
    /// <param name="television">La télévision qui est en quiz.</param>
    public override void OnEntrer(Television television)
    {
        television.GetComponent<MeshRenderer>().material = television.materials[1];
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

            return new EtatEteinte();
        }

        return this;
    }

    /// <summary>
    /// Effectue des traitements pour que la télévision quitte l'état en quiz.
    /// </summary>
    /// <param name="television"></param>
    public override void OnSortir(Television television)
    {

    }
}