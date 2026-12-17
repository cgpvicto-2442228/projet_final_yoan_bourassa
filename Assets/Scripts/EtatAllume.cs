using UnityEngine;

/// <summary>
/// État de la télévision lorsqu'elle est allumée.
/// </summary>
public class EtatAllume : EtatTelevision
{
    /// <summary>
    /// Effectue des traitements pour que la télévision soit allumée.
    /// </summary>
    /// <param name="television">La télévision qui est allumée.</param>
    public override void OnEntrer(Television television)
    {
        television.GetComponent<MeshRenderer>().material = television.materials[1];
    }

    /// <summary>
    /// Effectue les traitements lorsque la télévision est allumée.
    /// </summary>
    /// <param name="television">La télévision qui est allumée.</param>
    /// <returns>L'état de la télévision à la prochaine frame.</returns>
    public override EtatTelevision OnExecuter(Television television)
    {
        if (television.changerEtat)
        {
            television.changerEtat = false;

            return new EtatEnQuiz();
        }

        return this;
    }

    /// <summary>
    /// Effectue des traitements pour que la télévision quitte l'état allumée.
    /// </summary>
    /// <param name="television"></param>
    public override void OnSortir(Television television)
    {

    }
}