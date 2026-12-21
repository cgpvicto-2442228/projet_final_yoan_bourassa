using System;
using System.Collections;
using TMPro;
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

    public GameObject centre;

    public Sprite spriteCentre;

    public Sprite spriteCentreInteragir;

    public GameObject quiz;

    public GameObject indice;

    public GameObject cadenas;

    public GameObject cadenas3D;

    public TMP_Text[] indicesCode;

    public string codeCadenas;
    public string codeFin;
    public bool cadenasOuvert = false;
    public bool fin = false;
    public bool enInteraction = false;

    public bool finClignotementLumiere = false;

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

        foreach (TMP_Text indiceCode in indicesCode)
        {
            indiceCode.text = "_ _ " + codeCadenas[2] + " " + codeCadenas[3];
        }
    }

    public Coroutine LancerClignotementLumiere(GameObject[] globes, Light lumiere, Color couleur)
    {
        return StartCoroutine(Lumiere(globes, lumiere, couleur));
    }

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
        finClignotementLumiere = true;
    }

    private void LumiereGlobes(GameObject[] globes, Color couleur)
    {
        foreach (GameObject globe in globes)
        {
            // setColor provenant de https://docs.unity.com/en-us/engine/6000.6/script-reference/unityengine/material/setcolor
            globe.GetComponent<MeshRenderer>().material.SetColor("_EmissionColor", couleur);
        }
    }
}