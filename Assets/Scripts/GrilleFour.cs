using System.Collections;
using System.Runtime.CompilerServices;
using UnityEngine;

public class GrilleFour : Interactif
{
    [SerializeField]
    private Animator EntrerSortirGrilleFour;

    private bool sortie = false;

    /// <summary>
    /// Fait sortir ou entrer la grille du four.
    /// </summary>
    public override void Interagir()
    {
        if (!sortie)
        {
            Debug.Log("Sortir");
            EntrerSortirGrilleFour.SetBool("GrilleFourSortie", true);
            sortie = true;
        }
        else
        {
            Debug.Log("Entrer");
            EntrerSortirGrilleFour.SetBool("GrilleFourSortie", false);
            sortie = false;
        }
    }
}