using UnityEngine;

/// <summary>
/// Classe de base pour les objets interactif.
/// </summary>
public abstract class Interactif : MonoBehaviour
{
    /// <summary>
    /// L'action qui va arriver lorsqu'on va interagir avec l'objet.
    /// </summary>
    public abstract void Interagir();
}