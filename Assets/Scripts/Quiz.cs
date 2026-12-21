using System;
using System.Collections;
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

    private string[,] question = new string[2, 6];
    private string[] question1 = { "Qu'y a-t-il dans le four?", "Pâté", "Tarte", "Pizza", "Lasagne", "Tarte" };
    private string[,] questionHasard =
    {
        { "Combien y a-t-il de girafe sur les cadres?", "1", "2", "3", "4", "2" },
        { "Combien de tête d'antilopes sont visibles sur les cadres?", "5", "6", "7", "8", "8" },
        { "Combien de panneaux forme le cadre du coucher de soleil près du jeu d'échec?", "3", "4", "5", "6", "5" },
        { "Que voit-on sur le cadre composé de 3 panneaux dans la petite chambre?", "Une plage avec des palmiers", "Une forêt en montagne", "Un désert de nuit", "Une ville sous la pluie", "Une plage avec des palmiers" },
        { "Quel est le nom de la ville dans la chambre à deux lits?", "Shanghai", "Tokyo", "Singapour", "Hong Kong", "Shanghai" },
        { "Quel paysage montre le cadre carré près du lampadaire?", "Un coucher de soleil sur l'eau", "Une cascade", "Des montagnes enneigées", "Une ruelle pavée", "Un coucher de soleil sur l'eau" },
        { "Dans le couloir, de quelle couleur sont surtout les lumières sur le tableau?", "Rouges et jaunes", "Bleues et violettes", "Vertes et turquoise", "Grises et noires", "Rouges et jaunes" }
    };

    private int indexQuestionActuelle = 0;

    private bool bonneReponse;

    private ControleurJeu controleurJeu;

    private void Start()
    {
        for (int i = 0; i < question.GetLength(1); i++)
        {
            question[0, i] = question1[i];
        }

        int indexQuestionHasard = UnityEngine.Random.Range(0, questionHasard.GetLength(0));

        for (int i = 0; i < questionHasard.GetLength(1); i++)
        {
            question[1, i] = questionHasard[indexQuestionHasard, i];
        }

        AfficherQuestion();
    }

    private void OnEnable()
    {
        controleurJeu = ControleurJeu.Instance;
        StartCoroutine(ChangerQuestion());
    }

    private IEnumerator ChangerQuestion()
    {
        
        yield return new WaitUntil(() => controleurJeu.finClignotementLumiere == true);
        if (bonneReponse && indexQuestionActuelle < 1)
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

        controleurJeu.finClignotementLumiere = false;
    }

    private void AfficherQuestion()
    {
        for (int i = 0; i < texteQuestion.Length; i++)
        {
            texteQuestion[i].text = question[indexQuestionActuelle, i];
        }
    }

    
    public void ReponseQuestion(int numeroChoix)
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

    private void BonneReponse()
    {
        Color couleur = Color.green;
        texteQuestion[0].color = couleur;
        texteQuestion[0].text = "Bonne réponse!";

        controleurJeu.finClignotementLumiere = false;
        controleurJeu.LancerClignotementLumiere(globesSalon, lumiereSalon.GetComponent<Light>(), couleur);

        bonneReponse = true;

        StartCoroutine(ChangerQuestion());
    }

    private void MauvaiseReponse()
    {
        Color couleur = Color.red;
        texteQuestion[0].color = couleur;
        texteQuestion[0].text = "Mauvaise réponse!";

        controleurJeu.LancerClignotementLumiere(globesSalon, lumiereSalon.GetComponent<Light>(), couleur);

        bonneReponse = false;

        StartCoroutine(ChangerQuestion());
    }
}