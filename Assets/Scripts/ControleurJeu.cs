using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.InputSystem;
using UnityEngine.UI;

// Provient des notes de cours.
public class ControleurJeu : MonoBehaviour
{
    /// <summary>
    /// Singleton du contrôleur de jeu.
    /// </summary>
    public static ControleurJeu Instance { get; private set; }

    public event Action OuvrirCadenas;

    public event Action FinJeu;

    [field: SerializeField, Tooltip("Référence au PlayerInput pour gérer les entrées")]
    public PlayerInput Controles { get; private set; }

    [field: SerializeField, Tooltip("Référence à la caméra principale")]
    public Camera CameraPrincipale { get; private set; }

    public GameObject centre;

    public Sprite spriteCentre;

    public Sprite spriteCentreInteragir;

    public Sprite imageParametresAvecSon;

    public Sprite imageParametresSansSon;

    public GameObject quiz;

    public GameObject quizcodeFinal;

    public GameObject parametres;

    public GameObject fenetreFin;

    public GameObject indice;

    public GameObject cadenas;

    public GameObject cadenas3D;

    public TMP_Text[] indicesCode;

    public string codeCadenas;
    public string codeFinal;
    public bool cadenasOuvert = false;
    public bool fin = false;
    public bool enInteraction = false;
    public bool lumierePasEnClignotement = true;
    public bool enValidationQuestion = false;

    public AudioSource musiqueFond;
    public AudioSource effetSonore;
    public AudioClip musiqueFin;
    public AudioClip bonneReponse;
    public AudioClip mauvaiseReponse;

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

    private void OnEnable()
    {
        OuvrirCadenas += QuizcodeFinal;
        FinJeu += Fin;
    }

    private void OnDisable()
    {
        OuvrirCadenas -= QuizcodeFinal;
        FinJeu -= Fin;
    }

    private void Start()
    {
        // Random.Range provient des notes de cours
        char[] alphabet = {'A', 'B', 'C', 'D', 'E', 'F', 'G', 'H', 'I', 'J', 'K', 'L', 'M', 'N', 'O', 'P', 'Q', 'R', 'S', 'T', 'U', 'V', 'W', 'X', 'Y', 'Z'};

        for (int i = 0; i < 5; i++)
        {
            codeFinal += alphabet[UnityEngine.Random.Range(0, alphabet.Length)];
        }

        Debug.Log("Code Alphabet : " + codeFinal);

        for (int i = 0; i < 4; i++)
        {
            codeCadenas += UnityEngine.Random.Range(0, 10).ToString();
        }
        
        Debug.Log("Code Numérique : " + codeCadenas);

        indicesCode[0].text = "_ _ " + codeCadenas[2] + " " + codeCadenas[3];
        indicesCode[1].text = codeFinal[0] + " _ _ _ _";
        indicesCode[2].text = "_ " + codeFinal[1] + " _ _ " + codeFinal[4];
        indicesCode[3].text = "_ _ " + codeFinal[2] + " _ _";
        indicesCode[4].text = "_ _ _ " + codeFinal[3] + " _";
    }

    /// <summary>
    /// Change le bool cadenasOuvert pour qu'on puisse maintenant ouvrir le quiz du code final.
    /// </summary>
    public void QuizcodeFinal()
    {
        cadenasOuvert = true;
    }

    /// <summary>
    /// Informe que le cadenas est ouvert.
    /// </summary>
    public void InformerCadenasOuvert()
    {
        OuvrirCadenas.Invoke();
    }

    /// <summary>
    /// Change le bool fin pour finir le jeu.
    /// </summary>
    public void Fin()
    {
        fin = true;
        musiqueFond.generator = musiqueFin;
        musiqueFond.Play();
    }

    /// <summary>
    /// Informe que le jeu est finit.
    /// </summary>
    public void InformerFin()
    {
        FinJeu.Invoke();
    }

    /// <summary>
    /// Lance la coroutine du clignotement des lumières.
    /// </summary>
    /// <param name="globes">Le GameObject de globes à faire clignoter.</param>
    /// <param name="lumiere">La lumière à faire clignoter.</param>
    /// <param name="couleur">La couleur à mettre aux globes et à la lumière.</param>
    /// <returns></returns>
    public Coroutine LancerClignotementLumiere(GameObject[] globes, Light lumiere, Color couleur)
    {
        return StartCoroutine(Lumiere(globes, lumiere, couleur));
    }

    /// <summary>
    /// Fait clignoter la lumières et les globes de la couleur demandée.
    /// </summary>
    /// <param name="globes">Le GameObject de globes à faire clignoter.</param>
    /// <param name="lumiere">La lumière à faire clignoter.</param>
    /// <param name="couleur">La couleur à mettre aux globes et à la lumière.</param>
    /// <returns></returns>
    private IEnumerator Lumiere(GameObject[] globes, Light lumiere, Color couleur)
    {
        lumiere.intensity = 0;
        lumiere.color = couleur;

        for (int i = 0; i < 5; i++)
        {
            yield return new WaitForSeconds(0.5f);
            lumiere.intensity = 10;

            LumiereGlobes(globes, couleur == Color.red ? couleur * 20 : couleur * 1.5f);
            yield return new WaitForSeconds(0.5f);
            lumiere.intensity = 0;
            LumiereGlobes(globes, Color.black);
        }

        lumiere.intensity = 1;
        lumiere.color = Color.white;
        LumiereGlobes(globes, Color.white);
        lumierePasEnClignotement = true;
    }

    /// <summary>
    /// Change la couleur des globes.
    /// </summary>
    /// <param name="globes">Le GameObject de globes à faire clignoter.</param>
    /// <param name="couleur">La couleur à mettre aux globes et à la lumière.</param>
    private void LumiereGlobes(GameObject[] globes, Color couleur)
    {
        foreach (GameObject globe in globes)
        {
            // setColor provenant de https://docs.unity.com/en-us/engine/6000.6/script-reference/unityengine/material/setcolor
            globe.GetComponent<MeshRenderer>().material.SetColor("_EmissionColor", couleur);
        }
    }
}