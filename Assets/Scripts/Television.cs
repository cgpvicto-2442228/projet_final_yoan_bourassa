using UnityEngine;

/// <summary>
/// La télévision.
/// Configuration de la machine à état comme dans les notes de cours.
/// </summary>
public class Television : Interactif
{
    private EtatTelevision etatPrecedent;

    private EtatTelevision prochainEtat;

    [SerializeField]
    public Material[] materials;

    public bool changerEtat = false;

    private void Start()
    {
        etatPrecedent = null;
        prochainEtat = new EtatEteinte();
    }

    private void Update()
    {
        if (etatPrecedent != prochainEtat && prochainEtat != null)
        {
            prochainEtat.OnEntrer(this);
        }

        etatPrecedent = prochainEtat;
        prochainEtat = prochainEtat.OnExecuter(this);

        if (etatPrecedent != prochainEtat && etatPrecedent != null)
        {
            etatPrecedent.OnSortir(this);
        }
    }

    /// <summary>
    /// Change l'état de la télévision.
    /// </summary>
    public override void Interagir()
    {
        changerEtat = true;
    }
}