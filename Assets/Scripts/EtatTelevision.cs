/// <summary>
/// Classe de base pour définir un état de l'objet Television.
/// Configuration de la machine à état comme dans les notes de cours.
/// </summary>
public abstract class EtatTelevision
{
    /// <summary>
    /// Effectue des traitements dans la première frame où l'objet télévision est dans cet état.
    /// </summary>
    /// <param name="television">La télévision qui entre dans l'état.</param>
    public virtual void OnEntrer(Television television)
    {
        
    }

    /// <summary>
    /// Effectue des traitements pour chacune des frames où l'objet télévision est dans cet état.
    /// </summary>
    /// <param name="television">La télévision qui est dans cet état.</param>
    /// <return>L'état de la télévision à la prochaine frame.</return>
    public virtual EtatTelevision OnExecuter(Television television)
    {
        return this;
    }

    /// <summary>
    /// Effectue des traitements dans la dernière frame où la télévision est dans cet état.
    /// </summary>
    /// <param name="television">La télévision qui sort dans l'état.</param>
    public virtual void OnSortir(Television television)
    {
        
    }
}