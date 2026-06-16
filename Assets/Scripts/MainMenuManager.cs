using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuManager : MonoBehaviour
{
    [Header("Painéis do Menu")]
    public GameObject telaMenuPrincipal;
    public GameObject telaHistoria;
    public GameObject telaConfig;
    public GameObject telaCreditos;

    void Start()
    {
        // Garante que o jogo abra exatamente na tela inicial
        VoltarParaMenuPrincipal();
    }

    // --- NAVEGAÇÃO ENTRE TELAS ---

    public void VoltarParaMenuPrincipal()
    {
        telaMenuPrincipal.SetActive(true);
        telaHistoria.SetActive(false);
        telaConfig.SetActive(false);
        telaCreditos.SetActive(false);
    }

    public void AbrirHistoria()
    {
        telaMenuPrincipal.SetActive(false);
        telaHistoria.SetActive(true);
    }

    public void AbrirConfig()
    {
        telaMenuPrincipal.SetActive(false);
        telaConfig.SetActive(true);
    }

    public void AbrirCreditos()
    {
        telaMenuPrincipal.SetActive(false);
        telaCreditos.SetActive(true);
    }

    // --- AÇÕES DOS BOTÕES ---

    public void Jogar()
    {
        // Carrega a cena do gameplay
        SceneManager.LoadScene("inicio");
    }

    public void FecharJogo()
    {
        Debug.Log("Fechando o jogo...");

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}