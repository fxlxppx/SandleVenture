using UnityEngine;
using UnityEngine.SceneManagement; // Obrigatório para trocar de cena

public class MacaronFimDeJogo : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D collision)
    {
        // Verifica se quem encostou foi o jogador
        if (collision.CompareTag("Player"))
        {
            // Garante que o tempo esteja normal antes de trocar de cena
            Time.timeScale = 1f;

            // Carrega a cena final (o nome deve ser exatamente como está no arquivo)
            SceneManager.LoadScene("final");
        }
    }
}