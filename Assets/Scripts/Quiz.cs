using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;

public class Quiz : MonoBehaviour
{
    [SerializeField]
    private GameObject lumiereSalon;

    [SerializeField]
    private GameObject[] globesSalon;

    [SerializeField]
    private TMP_Text[] texteQuestion = new TMP_Text[5];

    [SerializeField]
    private TMP_Text texteNumeroQuestion;

    private string[,] question = new string[4, 6];
    private string[] question1 = { "Qu'y a-t-il dans le four?", "Pâté", "Tarte", "Pizza", "Lasagne", "Tarte" };
    private List<string[]> questionHasard = new List<string[]>
    { 
        new [] { "Combien y a-t-il de girafe sur les cadres?", "1", "2", "3", "4", "2" },
        new [] { "Combien de tête d'antilopes sont visibles sur les cadres?", "5", "6", "7", "8", "8" },
        new [] { "Combien de panneaux forme le cadre du coucher de soleil près du jeu d'échec?", "3", "4", "5", "6", "5" },
        new [] { "Que voit-on sur le cadre composé de 3 panneaux dans la petite chambre?", "Une plage avec des palmiers", "Une forêt en montagne", "Un désert de nuit", "Une ville sous la pluie", "Une plage avec des palmiers" },
        new [] { "Quel est le nom de la ville dans la chambre à deux lits?", "Shanghai", "Tokyo", "Singapour", "Hong Kong", "Shanghai" },
        new [] { "Quel paysage montre le cadre carré près du lampadaire?", "Un coucher de soleil sur l'eau", "Une cascade", "Des montagnes enneigées", "Une ruelle pavée", "Un coucher de soleil sur l'eau" },
        new [] { "Dans la salle à manger, de quelle couleur sont les lumières sur le tableau?", "Rouges et jaunes", "Bleues et violettes", "Vertes et turquoise", "Grises et noires", "Rouges et jaunes" }
    };

    private string[] codeNumerique;

    private int indexQuestionActuelle = 0;

    private bool bonneReponse;

    private ControleurJeu controleurJeu;

    private void Start()
    {
        codeNumerique = new string[] { controleurJeu.codeCadenas[0].ToString() + " " + controleurJeu.codeCadenas[1].ToString() + " _ _", "", "", "", "", null};

        for (int i = 0; i < question.GetLength(1); i++)
        {
            question[0, i] = question1[i];
        }

        for (int j = 1; j < 3; j++)
        {
            int indexQuestionHasard = UnityEngine.Random.Range(0, questionHasard.Count);
            for (int i = 0; i < question.GetLength(1); i++)
            {
                question[j, i] = questionHasard.ElementAt(indexQuestionHasard)[i];
            }
            questionHasard.RemoveAt(indexQuestionHasard);
        }

        for (int i = 0; i < question.GetLength(1); i++)
        {
            question[3, i] = codeNumerique[i];
        }

        AfficherQuestion();
    }

    private void OnEnable()
    {
        controleurJeu = ControleurJeu.Instance;
        StartCoroutine(ChangerQuestion());
    }

    /// <summary>
    /// Change la question si la réponse est bonne et met le texte en blanc et affiche la question.
    /// </summary>
    /// <returns></returns>
    private IEnumerator ChangerQuestion()
    {
        yield return new WaitUntil(() => controleurJeu.lumierePasEnClignotement && controleurJeu.enValidationQuestion);
        if (bonneReponse && indexQuestionActuelle < 3)
        {
            if (int.TryParse(texteNumeroQuestion.text, out int numeroQuestion))
            {
                numeroQuestion++;
                texteNumeroQuestion.text = numeroQuestion.ToString();
            }
            indexQuestionActuelle++;
        }
        texteQuestion[0].color = Color.white;

        AfficherQuestion();

        controleurJeu.enValidationQuestion = false;
    }

    /// <summary>
    /// Affiche la question actuelle
    /// </summary>
    private void AfficherQuestion()
    {
        for (int i = 0; i < texteQuestion.Length; i++)
        {
            texteQuestion[i].text = question[indexQuestionActuelle, i];
        }
    }

    /// <summary>
    /// Si la réponse est bonne, appelle la méthode BonneReponse, sinon appelle la méthode MauvaiseReponse.
    /// </summary>
    /// <param name="numeroChoix"></param>
    public void ReponseQuestion(int numeroChoix)
    {
        if (controleurJeu.enValidationQuestion == false && indexQuestionActuelle < 3)
        {
            if (question[indexQuestionActuelle, numeroChoix] == question[indexQuestionActuelle, question.GetLength(1) - 1])
            {
                BonneReponse();
            }
            else
            {
                MauvaiseReponse();
            }
        }
    }

    /// <summary>
    /// Change la couleur du texte pour "Bonne réponse!" en vert. 
    /// Appelle une méthode pour faire clignoter les lumières en vert et une autre pour réafficher la question.
    /// </summary>
    private void BonneReponse()
    {
        controleurJeu.enValidationQuestion = true;
        controleurJeu.effetSonore.generator = controleurJeu.bonneReponse;
        controleurJeu.effetSonore.Play();

        Color couleur = Color.green;
        texteQuestion[0].color = couleur;
        texteQuestion[0].text = "Bonne réponse!";

        controleurJeu.lumierePasEnClignotement = false;
        controleurJeu.LancerClignotementLumiere(globesSalon, lumiereSalon.GetComponent<Light>(), couleur);

        bonneReponse = true;

        StartCoroutine(ChangerQuestion());
    }

    /// <summary>
    /// Change la couleur du texte pour "Mauvaise réponse!" en rouge. 
    /// Appelle une méthode pour faire clignoter les lumières en rouge et une autre pour réafficher la question.
    /// </summary>
    private void MauvaiseReponse()
    {
        controleurJeu.enValidationQuestion = true;
        controleurJeu.effetSonore.generator = controleurJeu.mauvaiseReponse;
        controleurJeu.effetSonore.Play();

        Color couleur = Color.red;
        texteQuestion[0].color = couleur;
        texteQuestion[0].text = "Mauvaise réponse!";

        controleurJeu.lumierePasEnClignotement = false;
        controleurJeu.LancerClignotementLumiere(globesSalon, lumiereSalon.GetComponent<Light>(), couleur);

        bonneReponse = false;

        StartCoroutine(ChangerQuestion());
    }
}