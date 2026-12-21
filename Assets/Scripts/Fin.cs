using UnityEngine;

public class Fin : MonoBehaviour
{
    ControleurJeu controleurJeu;

    private void Start()
    {
        controleurJeu = ControleurJeu.Instance;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            Debug.Log("Joueur mur blanc");
            controleurJeu.fenetreFin.SetActive(true);
            // code appris grâce à la documentation d'unity https://docs.unity.com/en-us/engine/6000.7/script-reference/unityengine/cursor/lockstate
            Cursor.lockState = CursorLockMode.None;
            controleurJeu.enInteraction = true;
        }
    }

    /// <summary>
    /// Ferme le jeu.
    /// Application.Quit() provient de https://docs.unity.com/en-us/engine/6000.3/script-reference/unityengine/application/quit
    /// Le #if UNITY_EDITOR provient de https://discussions.unity.com/t/start-stop-playmode-from-editor-script/27701/3
    /// </summary>
    public void Quitter()
    {
    
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}
