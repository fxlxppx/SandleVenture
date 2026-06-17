using UnityEngine;
using UnityEngine.SceneManagement;

public class FinalMenuManager : MonoBehaviour
{
    public void VoltarParaMenu()
    {
        // Carrega a cena do menu principal
        SceneManager.LoadScene("menu");
    }

    public void FecharJogo()
    {
        Debug.Log("Fechando o jogo a partir da tela final...");

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}