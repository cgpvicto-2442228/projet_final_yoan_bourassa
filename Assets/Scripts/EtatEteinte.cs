using UnityEngine;

/// <summary>
/// État de la télévision lorsqu'elle est éteinte.
/// </summary>
public class EtatEteinte : EtatTelevision
{
    /// <summary>
    /// Effectue des traitements pour que la télévision soit éteinte.
    /// </summary>
    /// <param name="television">La télévision qui est éteinte.</param>
    public override void OnEntrer(Television television)
    {
        television.GetComponent<MeshRenderer>().material = television.materials[0];
    }

    /// <summary>
    /// Effectue les traitements lorsque la télévision est éteinte.
    /// </summary>
    /// <param name="television">La télévision qui est éteinte.</param>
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
    /// Effectue des traitements pour que la télévision quitte l'état éteinte.
    /// </summary>
    /// <param name="television"></param>
    public override void OnSortir(Television television)
    {
        
    }
}