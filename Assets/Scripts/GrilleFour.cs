using System.Collections;
using System.Runtime.CompilerServices;
using UnityEngine;

public class GrilleFour : MonoBehaviour
{
    [SerializeField]
    private Animator EntrerSortirGrilleFour;

    private bool sortie = false;

    public void InteragirGrilleFour()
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