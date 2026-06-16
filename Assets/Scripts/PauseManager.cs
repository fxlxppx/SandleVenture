using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement; // Adicionado para trocar de cena

public class PauseManager : MonoBehaviour
{
    [Header("Painéis do Menu")]
    public GameObject telaPause;
    public GameObject telaConfig;
    public GameObject telaSair;

    private bool isPaused = false;

    void Start()
    {
        telaPause.SetActive(false);
        telaConfig.SetActive(false);
        telaSair.SetActive(false);
    }

    void Update()
    {
        if (Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            if (isPaused)
            {
                RetomarJogo();
            }
            else
            {
                PausarJogo();
            }
        }
    }

    public void PausarJogo()
    {
        isPaused = true;
        Time.timeScale = 0f;

        telaPause.SetActive(true);
        telaConfig.SetActive(false);
        telaSair.SetActive(false);
    }

    public void RetomarJogo()
    {
        isPaused = false;
        Time.timeScale = 1f;

        telaPause.SetActive(false);
        telaConfig.SetActive(false);
        telaSair.SetActive(false);
    }

    public void AbrirConfig()
    {
        telaPause.SetActive(false);
        telaConfig.SetActive(true);
    }

    public void AbrirSair()
    {
        telaPause.SetActive(false);
        telaSair.SetActive(true);
    }

    public void VoltarParaPause()
    {
        telaConfig.SetActive(false);
        telaSair.SetActive(false);
        telaPause.SetActive(true);
    }

    public void IrParaMenuPrincipal()
    {
        Time.timeScale = 1f; // Descongela o jogo ANTES de sair da cena
        SceneManager.LoadScene("menu"); // Carrega a cena do menu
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