using UnityEngine;

/// <summary>
/// Classe de base pour les objets interactif.
/// </summary>
public abstract class Interactif : MonoBehaviour
{
    /// <summary>
    /// L'action qui va arriver lorsqu'on va interagir avec l'objet.
    /// </summary>
    public virtual void Interagir() { }

    /// <summary>
    /// L'action qui va arriver lorsqu'on va interagir avec l'objet.
    /// </summary>
    /// <param name="texte">Pour avoir un texte (indice)</param>
    public virtual void Interagir(string texte) { }
}