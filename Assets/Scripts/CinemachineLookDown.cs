using UnityEngine;
using Cinemachine;

public class CinemachineLookDown : MonoBehaviour // Mantive o mesmo nome para você só colar por cima!
{
    [Header("Referências")]
    public PlayerMovement playerMovement;
    public CinemachineVirtualCamera virtualCamera;

    [Header("Configurações do Efeito")]
    public float lookDownOffset = -4f; // Distância que a câmera desce (S)
    public float lookUpOffset = 4f;    // Distância que a câmera sobe (W)
    public float lookDelay = 0.5f;     // Tempo segurando antes de mover a tela
    public float lookSpeed = 3f;       // Velocidade de descida/subida

    private CinemachineFramingTransposer framingTransposer;
    private float defaultYOffset;
    private float currentYOffset;
    private float timer = 0f;
    private Rigidbody2D playerRb;

    void Start()
    {
        if (virtualCamera != null)
        {
            framingTransposer = virtualCamera.GetCinemachineComponent<CinemachineFramingTransposer>();
            if (framingTransposer != null)
            {
                defaultYOffset = framingTransposer.m_TrackedObjectOffset.y;
                currentYOffset = defaultYOffset;
            }
        }

        if (playerMovement != null)
        {
            playerRb = playerMovement.GetComponent<Rigidbody2D>();
        }
    }

    void Update()
    {
        if (framingTransposer == null || playerMovement == null || playerRb == null) return;

        // Verifica se o personagem está praticamente parado no eixo X
        bool isStill = Mathf.Abs(playerRb.linearVelocity.x) < 0.1f;

        // O jogador está agachado (S)?
        bool isLookingDown = playerMovement.isCrouching && isStill;

        // O jogador está segurando pra cima (W)? 
        // Lemos o moveInput.y > 0.5f para saber se o direcional pra cima está apertado
        bool isLookingUp = playerMovement.moveInput.y > 0.9f && isStill && !playerMovement.isCrouching;

        if (isLookingDown)
        {
            timer += Time.deltaTime;
            if (timer >= lookDelay)
            {
                currentYOffset = Mathf.Lerp(currentYOffset, defaultYOffset + lookDownOffset, lookSpeed * Time.deltaTime);
            }
        }
        else if (isLookingUp)
        {
            timer += Time.deltaTime;
            if (timer >= lookDelay)
            {
                currentYOffset = Mathf.Lerp(currentYOffset, defaultYOffset + lookUpOffset, lookSpeed * Time.deltaTime);
            }
        }
        else
        {
            // Soltou os botões ou começou a andar: reseta o tempo e volta pro centro
            timer = 0f;
            currentYOffset = Mathf.Lerp(currentYOffset, defaultYOffset, lookSpeed * Time.deltaTime);
        }

        // Aplica a nova posição diretamente na mira do Cinemachine
        framingTransposer.m_TrackedObjectOffset.y = currentYOffset;
    }
}