using UnityEngine;

public class Checkpoint : MonoBehaviour
{
    private bool jaColetado = false;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player") && !jaColetado)
        {
            jaColetado = true;

            PlayerMovement player = collision.GetComponent<PlayerMovement>();
            if (player != null)
            {
                player.AtualizarCheckpoint(transform.position);
            }

            gameObject.SetActive(false);
        }
    }
}