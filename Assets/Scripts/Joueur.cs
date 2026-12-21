using SojaExiles;
using System;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SearchService;
using UnityEngine.UI;

public class Joueur : MonoBehaviour
{
    [SerializeField, Tooltip("Vitesse de déplacement du joueur en m/s")]
    private float vitesseDeplacement;

    [SerializeField, Tooltip("La sensibilité de la souris")]
    private float sensibilite;

    [SerializeField, Tooltip("Angles d'inclinaison limites de la caméra(têtes). Doit être plus petit que le premier angle ou plus grand que le second")]
    private Vector2 limitesInclinaison;

    /// <summary>
    /// Le déplacement actuel du joueur.
    /// </summary>
    private Vector2 deplacement;

    /// <summary>
    /// Alias pour accès rapide au singleton du contrôleur de jeu.
    /// </summary>
    private ControleurJeu controleurJeu;

    private void Start()
    {
        controleurJeu = ControleurJeu.Instance;

        InputActionAsset actions = controleurJeu.Controles.actions;
        actions["Deplacement"].performed += CommencerDeplacementJoueur;
        actions["Deplacement"].canceled += TerminerDeplacementJoueur;
        actions["Interagir"].performed += Interagir;
        actions["Parametres"].performed += Parametres;

        OuvrirParametres();
    }

    private void Update()
    {
        DeplacerJoueur();
        TournerJoueur();
        InclinerJoueur();
        VerifierObjetInteractif();
    }

    private void OnDestroy()
    {
        if (controleurJeu != null && controleurJeu.Controles != null && controleurJeu.Controles.actions != null)
        {
            InputActionAsset actions = controleurJeu.Controles.actions;
            actions["Deplacement"].performed -= CommencerDeplacementJoueur;
            actions["Deplacement"].canceled -= TerminerDeplacementJoueur;
            actions["Interagir"].performed -= Interagir;
            actions["Parametres"].performed -= Parametres;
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
    /// Code inspiré des notes de cours.
    /// </summary>
    private void DeplacerJoueur()
    {
        if (!controleurJeu.enInteraction && deplacement.sqrMagnitude > 0.0f)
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
    /// Code inspiré des notes de cours.
    /// </summary>
    private void TournerJoueur()
    {
        if (!controleurJeu.enInteraction)
        {
            float mouvementSourisX = controleurJeu.Controles.actions["TournerTete"].ReadValue<float>();
            transform.Rotate(new Vector3(0.0f, mouvementSourisX * sensibilite, 0.0f), Space.World);
        }
    }
    #endregion

    #region Inclinaison
    /// <summary>
    /// Gère la rotation du joueur en fonction de l'input du joueur.
    /// Code inspiré des notes de cours.
    /// </summary>
    private void InclinerJoueur()
    {
        if (!controleurJeu.enInteraction)
        {
            float mouvementSourisY = controleurJeu.Controles.actions["InclinerTete"].ReadValue<float>();

            float ajoutAngle = -mouvementSourisY * sensibilite;
            float angle = (controleurJeu.CameraPrincipale.transform.localEulerAngles.x + ajoutAngle) % 360;

            if (angle < limitesInclinaison.x || angle > limitesInclinaison.y)
            {
                controleurJeu.CameraPrincipale.transform.Rotate(new Vector3(ajoutAngle, 0.0f, 0.0f), Space.Self);
            }
        }
    }
    #endregion

    #region Interagir
    /// <summary>
    /// Vérifie si l'objet que le joueur regarde est interactif, si oui il change le cercle du centre par un carré.
    /// La logique du raycast provient des notes de cours.
    /// </summary>
    private void VerifierObjetInteractif()
    {
        Ray rayon = controleurJeu.CameraPrincipale.ScreenPointToRay(Mouse.current.position.ReadValue());

        if (Physics.Raycast(rayon, out RaycastHit infoRaycast, Mathf.Infinity))
        {
            string tag = infoRaycast.collider.tag;
            if (tag == "Porte" || tag == "PorteCadenas" || tag == "Interactif" || tag == "Indice")
            {
                GameObject objet = infoRaycast.collider.gameObject;

                if (Vector3.Distance(transform.position, objet.transform.position) < 4)
                {
                    controleurJeu.centre.GetComponent<Image>().sprite = controleurJeu.spriteCentreInteragir;
                }
            }
            else
            {
                controleurJeu.centre.GetComponent<Image>().sprite = controleurJeu.spriteCentre;
            }
        }
    }

    /// <summary>
    /// Interagis avec l'objet sous le curseur s'il est interactif.
    /// La logique du raycast provient des notes de cours.
    /// </summary>
    private void Interagir(InputAction.CallbackContext contexte)
    {
        Ray rayon = controleurJeu.CameraPrincipale.ScreenPointToRay(Mouse.current.position.ReadValue());

        if (Physics.Raycast(rayon, out  RaycastHit infoRaycast, Mathf.Infinity) && !controleurJeu.enInteraction)
        {
            string tag = infoRaycast.collider.tag;
            if (tag == "Interactif" || tag == "Indice")
            {
                GameObject objet = infoRaycast.collider.gameObject;

                if (Vector3.Distance(transform.position, objet.transform.position) < 4)
                {
                    if (tag == "Indice")
                    {
                        objet.GetComponent<Interactif>().Interagir(objet.GetComponentInChildren<TMP_Text>().text);
                    }
                    else
                    {
                        objet.GetComponent<Interactif>().Interagir();
                    }
                }
            }
        }
    }
    #endregion

    #region Paramètres
    /// <summary>
    /// Appelle OuvrirParametres.
    /// </summary>
    private void Parametres(InputAction.CallbackContext contexte)
    {
        if (!controleurJeu.enInteraction)
            OuvrirParametres();
    }

    /// <summary>
    /// Affiche l'interface 2D des paramètres, libère le curseur et bloque les déplacements, la rotation de la caméra et les autres interactions du joueur.
    /// </summary>
    private void OuvrirParametres()
    {
        controleurJeu.parametres.SetActive(true);
        // code appris grâce à la documentation d'unity https://docs.unity.com/en-us/engine/6000.7/script-reference/unityengine/cursor/lockstate
        Cursor.lockState = CursorLockMode.None;
        controleurJeu.enInteraction = true;
    }
    #endregion
}
