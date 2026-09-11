using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuManager : MonoBehaviour
{
    [Header("Painéis do Menu")]
    public GameObject painelPrincipal;
    public GameObject painelHistoria;
    public GameObject painelConfig;
    public GameObject painelCreditos;
    public GameObject painelComoJogar;

    void Start()
    {
        // Garante que só o menu principal comece ativado
        if (painelPrincipal != null) painelPrincipal.SetActive(true);
        if (painelHistoria != null) painelHistoria.SetActive(false);
        if (painelConfig != null) painelConfig.SetActive(false);
        if (painelCreditos != null) painelCreditos.SetActive(false);
        if (painelComoJogar != null) painelComoJogar.SetActive(false);
    }

    public void IniciarJogo()
    {
        SceneManager.LoadScene("inicio");
    }

    // --- COMO JOGAR ---
    public void AbrirComoJogar()
    {
        if (painelPrincipal != null) painelPrincipal.SetActive(false);
        if (painelComoJogar != null) painelComoJogar.SetActive(true);
    }

    public void FecharComoJogar()
    {
        if (painelComoJogar != null) painelComoJogar.SetActive(false);
        if (painelPrincipal != null) painelPrincipal.SetActive(true);
    }

    // --- CONFIGURAÇÕES ---
    public void AbrirConfig()
    {
        if (painelPrincipal != null) painelPrincipal.SetActive(false);
        if (painelConfig != null) painelConfig.SetActive(true);
    }

    public void FecharConfig()
    {
        if (painelConfig != null) painelConfig.SetActive(false);
        if (painelPrincipal != null) painelPrincipal.SetActive(true);
    }

    // --- CRÉDITOS ---
    public void AbrirCreditos()
    {
        if (painelPrincipal != null) painelPrincipal.SetActive(false);
        if (painelCreditos != null) painelCreditos.SetActive(true);
    }

    public void FecharCreditos()
    {
        if (painelCreditos != null) painelCreditos.SetActive(false);
        if (painelPrincipal != null) painelPrincipal.SetActive(true);
    }

    // --- HISTÓRIA ---
    public void AbrirHistoria()
    {
        if (painelPrincipal != null) painelPrincipal.SetActive(false);
        if (painelHistoria != null) painelHistoria.SetActive(true);
    }

    public void FecharHistoria()
    {
        if (painelHistoria != null) painelHistoria.SetActive(false);
        if (painelPrincipal != null) painelPrincipal.SetActive(true);
    }

    public void TocarSomDeClickBotao()
    {
        if (AudioManager.Instance != null) AudioManager.Instance.TocarClick();
    }

    public void SairDoJogo()
    {
        Debug.Log("Fechando o jogo...");

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}