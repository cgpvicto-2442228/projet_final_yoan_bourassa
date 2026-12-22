using TMPro;
using UnityEngine;

public class QuizcodeFinal : MonoBehaviour
{
    [SerializeField]
    private TMP_InputField codeInput;

    [SerializeField]
    private TMP_Text texteQuestion;
    private ControleurJeu controleurJeu;

    private void OnEnable()
    {
        controleurJeu = ControleurJeu.Instance;
        codeInput.onValueChanged.AddListener(AuChangement);
    }

    private void OnDisable()
    {
        codeInput.onValueChanged.RemoveListener(AuChangement);
    }

    /// <summary>
    /// Quand le code final entrez change, réaffiche le message de base en blanc.
    /// </summary>
    private void AuChangement(string texte)
    {
        if (texteQuestion.text != "Entrez le code final")
        {
            texteQuestion.text = "Entrez le code final";
            texteQuestion.color = Color.white;
        }
    }

    /// <summary>
    /// Vérifie si le code est bon et affiche le message correspondant.
    /// </summary>
    public void ValiderCodeFinal()
    {
        if (controleurJeu.codeFinal == codeInput.text.ToUpper())
        {
            controleurJeu.InformerFin();
            texteQuestion.text = "Bonne réponse!";
            texteQuestion.color = Color.green;
        }
        else
        {
            texteQuestion.text = "Mauvaise réponse!";
            texteQuestion.color = Color.red;
        }
    }
}