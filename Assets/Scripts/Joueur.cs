using System;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class Joueur : MonoBehaviour
{
    [SerializeField, Tooltip("Vitesse de déplacement du joueur en m/s")]
    private float vitesseDeplacement;

    [SerializeField, Tooltip("La sensibilité de la souris")]
    private float sensibilite;

    [SerializeField, Tooltip("Angles d'inclinaison limites de la caméra(têtes). Doit être plus petit que le premier angle ou plus grand que le second")]
    private Vector2 limitesInclinaison;

    [SerializeField, Tooltip("Le PlayerInput qui gère les actions de la personne qui joue")]
    private PlayerInput controles;

    [SerializeField, Tooltip("La caméra(tête) à tourner")]
    private GameObject tete;

    /// <summary>
    /// Le déplacement actuel du joueur.
    /// </summary>
    private Vector2 deplacement;

    private void Awake()
    {
        // code apris grâce à la documentation d'unity https://docs.unity.com/en-us/engine/6000.7/script-reference/unityengine/cursor/lockstate
        Cursor.lockState = CursorLockMode.Locked;
    }

    private void Start()
    {
        controles.actions.FindAction("Deplacement").performed += CommencerDeplacementJoueur;
        controles.actions.FindAction("Deplacement").canceled += TerminerDeplacementJoueur;
    }

    private void Update()
    {
        DeplacerJoueur();
        TournerJoueur();
        InclinerJoueur();
    }

    private void OnDestroy()
    {
        if (controles != null && controles.actions != null)
        {
            controles.actions.FindAction("Deplacement").performed -= CommencerDeplacementJoueur;
            controles.actions.FindAction("Deplacement").canceled -= TerminerDeplacementJoueur;
        }
    }

    #region Déplacement
    /// <summary>
    /// Commence le déplacement du joueur.
    /// </summary>
    /// <param name="contexte">Information du callback de l'action</param>
    private void CommencerDeplacementJoueur(InputAction.CallbackContext contexte)
    {
            deplacement = vitesseDeplacement * contexte.ReadValue<Vector2>();
    }

    /// <summary>
    /// Termine le déplacement du joueur.
    /// </summary>
    /// <param name="contexte">Information du callback de l'action</param>
    private void TerminerDeplacementJoueur(InputAction.CallbackContext contexte)
    {
        deplacement = Vector2.zero;
    }

    /// <summary>
    /// Gère le déplacement du joueur en fonction de l'input du joueur.
    /// </summary>
    private void DeplacerJoueur()
    {
        if (deplacement.sqrMagnitude > 0.0f)
        {
            Vector3 prochainePosition = transform.position +
                transform.right * deplacement.x * Time.deltaTime +
                transform.forward * deplacement.y * Time.deltaTime;
            prochainePosition = Vector3.Scale(prochainePosition, new Vector3(1.0f, 1.0f, 1.0f));
            
            transform.position = prochainePosition;
        }
    }
    #endregion

    #region Rotation
    /// <summary>
    /// Gère la rotation du joueur en fonction de l'input du joueur.
    /// </summary>
    private void TournerJoueur()
    {
        float mouvementSourisX = controles.actions.FindAction("TournerTete").ReadValue<float>();
        transform.Rotate(new Vector3(0.0f, mouvementSourisX * sensibilite, 0.0f), Space.World);
    }
    #endregion

    #region Inclinaison
    /// <summary>
    /// Gère la rotation du joueur en fonction de l'input du joueur.
    /// </summary>
    private void InclinerJoueur()
    {
        float mouvementSourisY = controles.actions.FindAction("InclinerTete").ReadValue<float>();

        float ajoutAngle = -mouvementSourisY * sensibilite;
        float angle = (tete.transform.localEulerAngles.x + ajoutAngle) % 360;

        if (angle < limitesInclinaison.x || angle > limitesInclinaison.y)
        {
            tete.transform.Rotate(new Vector3(ajoutAngle, 0.0f, 0.0f), Space.Self);
        }
    }
    #endregion
}
