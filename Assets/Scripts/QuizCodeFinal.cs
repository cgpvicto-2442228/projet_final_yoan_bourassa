using TMPro;
using UnityEngine;

public class QuizcodeFinal : MonoBehaviour
{
    [SerializeField]
    private TMP_InputField codeInput;
    private ControleurJeu controleurJeu;

    private void OnEnable()
    {
        controleurJeu = ControleurJeu.Instance;
    }

    public void ValiderCodeFinal()
    {
        if (controleurJeu.codeFinal == codeInput.text.ToUpper())
        {
            controleurJeu.InformerFin();
        }
        else
        {
            
        }
    }
}