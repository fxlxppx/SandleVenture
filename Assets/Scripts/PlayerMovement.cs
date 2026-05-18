using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(CapsuleCollider2D))] // Garante que você está usando a cápsula
public class PlayerMovement : MonoBehaviour
{
    [Header("Configurações de Movimento")]
    public float moveSpeed = 5f;
    public float jumpForce = 12f;

    [Header("Configurações do Dash")]
    public float dashSpeed = 20f;
    public float dashDuration = 0.15f;
    public float dashCooldown = 0.5f;

    [Header("Configurações de Agachar")]
    public float crouchSpeed = 2.5f; // Mais lento ao andar agachado
    public Transform ceilingCheck;
    public float ceilingCheckRadius = 0.2f;
    // Tamanho da caixa de colisão quando agachado (Ajuste no Inspector!)
    public Vector2 crouchColliderSize = new Vector2(0.5f, 0.5f);
    public Vector2 crouchColliderOffset = new Vector2(0f, -0.25f);

    [Header("Verificações de Ambiente")]
    public Transform groundCheck;
    public float groundCheckRadius = 0.2f;
    public LayerMask groundLayer;

    [Header("Referências")]
    [SerializeField] private SpriteRenderer spriteRenderer;
    [SerializeField] private Animator animator;

    private Rigidbody2D rb;
    private CapsuleCollider2D col; // Referência da hitbox

    private Vector2 normalColliderSize;
    private Vector2 normalColliderOffset;
    private Vector2 moveInput;

    private bool isGrounded;
    private bool isChargingJump;
    private bool isDashing;
    private bool canDash = true;
    private bool hasDashedInAir = false;
    private bool isCrouching = false;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        col = GetComponent<CapsuleCollider2D>();

        // Salva o tamanho original do colisor em pé para quando ele levantar
        normalColliderSize = col.size;
        normalColliderOffset = col.offset;
    }

    void Update()
    {
        isGrounded = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer);

        if (isGrounded && !isDashing) hasDashedInAir = false;

        // Controle do Animator
        if (animator != null)
        {
            animator.SetBool("IsGrounded", isGrounded);
            animator.SetBool("IsCrouching", isCrouching);
            animator.SetFloat("Speed", Mathf.Abs(moveInput.x));
            animator.SetFloat("YVelocity", rb.linearVelocity.y);
        }

        // Não permite virar o sprite enquanto carrega o pulo ou dá dash
        if (spriteRenderer != null && !isChargingJump && !isDashing)
        {
            if (moveInput.x > 0) spriteRenderer.flipX = false;
            else if (moveInput.x < 0) spriteRenderer.flipX = true;
        }
    }

    void FixedUpdate()
    {
        if (isDashing) return;

        if (isChargingJump && isGrounded)
        {
            rb.linearVelocity = new Vector2(0, rb.linearVelocity.y);
        }
        else
        {
            // Se estiver agachado, usa a velocidade reduzida
            float currentSpeed = isCrouching ? crouchSpeed : moveSpeed;
            rb.linearVelocity = new Vector2(moveInput.x * currentSpeed, rb.linearVelocity.y);
        }
    }

    void OnMove(InputValue value)
    {
        moveInput = value.Get<Vector2>();
    }

    // --- LÓGICA DO AGACHAMENTO ---
    void OnCrouch(InputValue value)
    {
        // Só aceita o input se apertou, está no chão, e não está dando dash/pulando
        if (value.isPressed && isGrounded && !isDashing && !isChargingJump)
        {
            if (isCrouching)
            {
                // Tenta levantar (Toggle Off)
                TryUncrouch();
            }
            else
            {
                // Agacha (Toggle On)
                SetCrouchState(true);
            }
        }
    }

    void OnJump(InputValue value)
    {
        if (value.isPressed)
        {
            if (isGrounded && !isDashing)
            {
                // Se estiver agachado e tentar pular, precisamos checar o teto primeiro
                if (isCrouching)
                {
                    // Se o teto bloquear, a função TryUncrouch retorna false e abortamos o pulo
                    if (!TryUncrouch()) return;
                }

                isChargingJump = true;
                if (animator != null) animator.SetBool("IsCharging", true);
            }
        }
        else
        {
            if (isChargingJump && isGrounded)
            {
                rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
                isChargingJump = false;
                if (animator != null) animator.SetBool("IsCharging", false);
            }
        }
    }

    void OnDash(InputValue value)
    {
        if (value.isPressed && canDash && !isDashing)
        {
            if (!isGrounded && hasDashedInAir) return;

            // Se estiver agachado e tentar dar dash, checamos o teto primeiro
            if (isCrouching)
            {
                if (!TryUncrouch()) return; // Aborta o dash se o teto for baixo demais
            }

            StartCoroutine(DashRoutine());
        }
    }

    // Função que tenta levantar o personagem e checa colisões no teto
    private bool TryUncrouch()
    {
        // O radar varre a área acima da cabeça procurando a Layer "Ground"
        bool isCeilingAbove = Physics2D.OverlapCircle(ceilingCheck.position, ceilingCheckRadius, groundLayer);

        if (isCeilingAbove)
        {
            return false; // Falhou: Teto bloqueando
        }
        else
        {
            SetCrouchState(false); // Sucesso: Teto limpo, pode levantar
            return true;
        }
    }

    // Função que altera fisicamente o tamanho do CapsuleCollider2D
    private void SetCrouchState(bool state)
    {
        isCrouching = state;
        if (state)
        {
            col.size = crouchColliderSize;
            col.offset = crouchColliderOffset;
        }
        else
        {
            col.size = normalColliderSize;
            col.offset = normalColliderOffset;
        }
    }

    private IEnumerator DashRoutine()
    {
        canDash = false;
        isDashing = true;

        if (!isGrounded) hasDashedInAir = true;
        if (animator != null) animator.SetBool("IsDashing", true);

        Vector2 dashDirection = moveInput.normalized;
        if (dashDirection == Vector2.zero)
        {
            dashDirection = new Vector2(spriteRenderer.flipX ? -1 : 1, 0);
        }

        float originalGravity = rb.gravityScale;
        rb.gravityScale = 0f;
        rb.linearVelocity = dashDirection * dashSpeed;

        yield return new WaitForSeconds(dashDuration);

        rb.gravityScale = originalGravity;
        isDashing = false;
        if (animator != null) animator.SetBool("IsDashing", false);

        yield return new WaitForSeconds(dashCooldown);
        canDash = true;
    }

    private void OnDrawGizmosSelected()
    {
        if (groundCheck != null)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(groundCheck.position, groundCheckRadius);
        }
        if (ceilingCheck != null)
        {
            // Desenha o radar do teto em azul no modo de edição para você visualizar
            Gizmos.color = Color.blue;
            Gizmos.DrawWireSphere(ceilingCheck.position, ceilingCheckRadius);
        }
    }
}