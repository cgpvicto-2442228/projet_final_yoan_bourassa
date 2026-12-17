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
        // Opérations pour mettre à jour television afin qu'il s'exécute dans l'état définit.
        // Par exemple : démarrer une animation, jouer un son, trouver la référence d'un autre objet, 
        // s'abonner à des événements...
    }

    /// <summary>
    /// Effectue des traitements pour chacune des frames où l'objet télévision est dans cet état.
    /// </summary>
    /// <param name="television">La télévision qui est dans cet état.</param>
    /// <return>L'état de la télévision à la prochaine frame.</return>
    public virtual EtatTelevision OnExecuter(Television television)
    {
        // Opérations pour mettre à jour television afin qu'il s'exécute dans l'état définit.
        // Par exemple : mettre à jour des variables, déplacer l'objet, mettre à jour des références...

        // On vérifie aussi dans cette méthode si les conditions pour changer d'état sont rencontrées.
        // La méthode retourne l'état de l'objet lors de la prochaine frame. Si l'état ne change pas, 
        // il est important de retourner this.
        return this;
    }

    /// <summary>
    /// Effectue des traitements dans la dernière frame où la télévision est dans cet état.
    /// </summary>
    /// <param name="television">La télévision qui sort dans l'état.</param>
    public virtual void OnSortir(Television television)
    {
        // Opérations pour mettre à jour television afin qu'il cesse d'être dans l'état définit.
        // Par exemple : arrêter une animation, arrêter un son, se désabonner d'événements...
    }
}