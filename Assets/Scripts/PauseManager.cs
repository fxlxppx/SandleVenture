using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;

public class PauseManager : MonoBehaviour
{
    [Header("Painéis do Pause")]
    public GameObject telaPausePrincipal;
    public GameObject telaConfig;
    public GameObject telaSair;
    public GameObject telaComoJogar;

    private bool isPaused = false;

    void Start()
    {
        // Garante que tudo comece desligado
        if (telaPausePrincipal != null) telaPausePrincipal.SetActive(false);
        if (telaConfig != null) telaConfig.SetActive(false);
        if (telaSair != null) telaSair.SetActive(false);
        if (telaComoJogar != null) telaComoJogar.SetActive(false);
    }

    void Update()
    {
        if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            if (isPaused)
            {
                // Se apertar ESC dentro de um submenu, volta para o Pause Principal
                if (telaComoJogar != null && telaComoJogar.activeSelf) FecharComoJogar();
                else if (telaConfig != null && telaConfig.activeSelf) FecharConfig();
                else if (telaSair != null && telaSair.activeSelf) FecharTelaSair();
                else ContinuarJogo(); // Se estiver no Pause Principal, volta pro jogo
            }
            else
            {
                PausarJogo();
            }
        }
    }

    // --- CONTROLE BASE ---
    public void PausarJogo()
    {
        isPaused = true;
        Time.timeScale = 0f;
        if (telaPausePrincipal != null) telaPausePrincipal.SetActive(true);
    }

    public void ContinuarJogo()
    {
        isPaused = false;
        Time.timeScale = 1f;
        if (telaPausePrincipal != null) telaPausePrincipal.SetActive(false);
        if (telaConfig != null) telaConfig.SetActive(false);
        if (telaSair != null) telaSair.SetActive(false);
        if (telaComoJogar != null) telaComoJogar.SetActive(false);
    }

    // --- COMO JOGAR ---
    public void AbrirComoJogar()
    {
        if (telaPausePrincipal != null) telaPausePrincipal.SetActive(false);
        if (telaComoJogar != null) telaComoJogar.SetActive(true);
    }

    public void FecharComoJogar()
    {
        if (telaComoJogar != null) telaComoJogar.SetActive(false);
        if (telaPausePrincipal != null) telaPausePrincipal.SetActive(true);
    }

    // --- CONFIGURAÇÕES ---
    public void AbrirConfig()
    {
        if (telaPausePrincipal != null) telaPausePrincipal.SetActive(false);
        if (telaConfig != null) telaConfig.SetActive(true);
    }

    public void FecharConfig()
    {
        if (telaConfig != null) telaConfig.SetActive(false);
        if (telaPausePrincipal != null) telaPausePrincipal.SetActive(true);
    }

    // --- TELA DE CONFIRMAÇÃO DE SAÍDA ---
    public void AbrirTelaSair()
    {
        if (telaPausePrincipal != null) telaPausePrincipal.SetActive(false);
        if (telaSair != null) telaSair.SetActive(true);
    }

    public void FecharTelaSair()
    {
        if (telaSair != null) telaSair.SetActive(false);
        if (telaPausePrincipal != null) telaPausePrincipal.SetActive(true);
    }

    public void VoltarAoMenuPrincipal()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("menu");
    }

    public void TocarSomDeClickBotao()
    {
        if (AudioManager.Instance != null) AudioManager.Instance.TocarClick();
    }

    // --- FECHAR O JOGO ---
    public void SairDoJogo()
    {
        Debug.Log("Fechando o jogo a partir do Pause...");

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}