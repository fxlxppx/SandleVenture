using UnityEngine;

public class Checkpoint : MonoBehaviour
{
    [Header("Áudio")]
    public AudioClip somPickup;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            PlayerMovement player = collision.GetComponent<PlayerMovement>();

            if (player != null)
            {
                player.AtualizarCheckpoint(transform.position);

                // Toca o som solto no mundo respeitando a barrinha de volume
                if (somPickup != null)
                {
                    float volumeAtual = AudioManager.Instance != null ? AudioManager.Instance.GetVolume() : 1f;
                    AudioSource.PlayClipAtPoint(somPickup, transform.position, volumeAtual);
                }

                Destroy(gameObject);
            }
        }
    }
}