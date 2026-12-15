using System;
using UnityEngine;
using UnityEngine.InputSystem;

// Provient des notes de cours.
public class ControleurJeu : MonoBehaviour
{
    /// <summary>
    /// Singleton du contrôleur de jeu.
    /// </summary>
    public static ControleurJeu Instance { get; private set; }

    [field: SerializeField, Tooltip("Référence au PlayerInput pour gérer les entrées")]
    public PlayerInput Controles { get; private set; }

    [field: SerializeField, Tooltip("Référence à la caméra principale")]
    public Camera CameraPrincipale { get; private set; }

    [SerializeField]
    public GameObject centre;

    [SerializeField]
    public Sprite spriteCentre;

    [SerializeField]
    public Sprite spriteCentreInteragir;

    [SerializeField]
    public GameObject cadenas;

    [SerializeField]
    public GameObject cadenas3D;

    public string codeCadenas;
    public string codeFin;
    public bool cadenasOuvert = false;
    public bool fin = false;
    public bool enInteraction = false;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        // Random.Range provient des notes de cours
        char[] alphabet = {'A', 'B', 'C', 'D', 'E', 'F', 'G', 'H', 'I', 'J', 'K', 'L', 'M', 'N', 'O', 'P', 'Q', 'R', 'S', 'T', 'U', 'V', 'W', 'X', 'Y', 'Z'};

        for (int i = 0; i < 5; i++)
        {
            codeFin += alphabet[UnityEngine.Random.Range(0, alphabet.Length)];
        }

        Debug.Log("Code Alphabet : " + codeFin);

        for (int i = 0; i < 4; i++)
        {
            codeCadenas += UnityEngine.Random.Range(0, 10).ToString();
        }
        
        Debug.Log("Code Numérique : " + codeCadenas);
    }
}
