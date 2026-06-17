using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;
using UnityEngine.Rendering.Universal; // Biblioteca obrigatória para controlar Luzes 2D via código!

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(BoxCollider2D))]
public class PlayerMovement : MonoBehaviour
{
    [Header("Iluminação Dinâmica")]
    public Light2D luzDoPlayer; // Arraste a Point Light do Player aqui!
    public Color corLuzNormal = new Color(1f, 0.6f, 0.8f); // Rosa suave
    public Color corLuzSombra = new Color(0.6f, 0f, 1f);   // Roxo forte

    [Header("Configurações de Movimento")]
    public float moveSpeed = 8f;

    [Header("Configurações de Pulo")]
    public float jumpForce = 10f;
    public float upwardMultiplier = 1f;
    public float fallMultiplier = 2.5f;

    [Header("Configurações do Modo Sombra")]
    public float shadowDuration = 3f;
    public float shadowCooldown = 1.5f;
    public float portalPullSpeed = 15f;
    public float portalDetectRadius = 2f;
    public LayerMask portalLayer;

    [Header("Configurações do Dash")]
    public float dashSpeed = 20f;
    public float verticalDashMultiplier = 0.6f;
    public float dashDuration = 0.15f;
    public float dashCooldown = 0.5f;

    [Header("Configurações de Agachar")]
    public float crouchSpeed = 2.5f;
    public Transform ceilingCheck;
    public float ceilingCheckRadius = 0.2f;
    public Vector2 crouchColliderSize = new Vector2(0.5f, 0.5f);
    public Vector2 crouchColliderOffset = new Vector2(0f, -0.25f);

    [Header("Configurações de Morte")]
    public float deathDelay = 0.4f;

    [Header("Verificações de Ambiente")]
    public Transform groundCheck;
    public float groundCheckRadius = 0.2f;
    public LayerMask groundLayer;

    [Header("Referências")]
    [SerializeField] private SpriteRenderer spriteRenderer;
    [SerializeField] private Animator animator;
    [SerializeField] private Animator shadowHudAnimator;
    [SerializeField] private Animator dashHudAnimator;

    [Header("Tutorial")]
    public GameObject tutorialPromptE;

    private Rigidbody2D rb;
    private BoxCollider2D col;

    private float defaultGravity;
    private Vector2 normalColliderSize;
    private Vector2 normalColliderOffset;
    public Vector2 moveInput;
    private Vector2 startPosition;

    private bool isGrounded;
    private bool isChargingJump;
    private bool isDashing;
    private bool canDash = true;
    public bool isCrouching = false;
    private bool isCrouchButtonHeld = false;
    private bool isDead = false;

    private bool hasHorizontalDashed = false;
    private bool hasVerticalDashed = false;
    private int currentDashCharges = 2;

    private bool isShadowMode = false;
    private bool isSuspended = false;
    private bool canShadow = true;
    private Transform currentPortal;
    private bool hasUsedShadowTutorial = false;

    private Coroutine shadowCoroutine;
    private Coroutine dashCoroutine;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        col = GetComponent<BoxCollider2D>();

        defaultGravity = rb.gravityScale;
        normalColliderSize = col.size;
        normalColliderOffset = col.offset;
        startPosition = transform.position;

        if (tutorialPromptE != null) tutorialPromptE.SetActive(false);

        // Garante que a luz comece na cor normal ao iniciar a fase
        if (luzDoPlayer != null) luzDoPlayer.color = corLuzNormal;
    }

    void Update()
    {
        if (isDead) return;

        isGrounded = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer);

        if (!isCrouchButtonHeld && isCrouching)
        {
            TryUncrouch();
        }

        if (isGrounded && !isDashing && canDash)
        {
            ResetDashes();
        }

        if (!hasUsedShadowTutorial && tutorialPromptE != null)
        {
            Collider2D portalPerto = Physics2D.OverlapCircle(transform.position, portalDetectRadius, portalLayer);
            tutorialPromptE.SetActive(portalPerto != null);
        }

        if (isShadowMode && !isSuspended)
        {
            Collider2D portalCol = Physics2D.OverlapCircle(transform.position, portalDetectRadius, portalLayer);
            if (portalCol != null)
            {
                isSuspended = true;
                currentPortal = portalCol.transform;

                ResetDashes();

                if (isCrouching) SetCrouchState(false);
            }
        }

        if (!isGrounded && !isSuspended && isChargingJump)
        {
            isChargingJump = false;
        }

        if (animator != null)
        {
            animator.SetBool("IsGrounded", isGrounded);
            animator.SetBool("IsCrouching", isCrouching);
            animator.SetBool("IsShadow", isShadowMode);
            animator.SetBool("IsCharging", isChargingJump);
            animator.SetFloat("Speed", Mathf.Abs(moveInput.x));
            animator.SetFloat("YVelocity", rb.linearVelocity.y);
        }

        if (spriteRenderer != null && !isChargingJump && !isDashing && !isSuspended)
        {
            if (moveInput.x > 0) spriteRenderer.flipX = false;
            else if (moveInput.x < 0) spriteRenderer.flipX = true;
        }
    }

    void FixedUpdate()
    {
        if (isDead) return;

        if (isSuspended && currentPortal != null)
        {
            rb.gravityScale = 0f;
            transform.position = Vector2.MoveTowards(transform.position, currentPortal.position, portalPullSpeed * Time.fixedDeltaTime);
            rb.linearVelocity = Vector2.zero;
            return;
        }

        if (!isDashing)
        {
            if (rb.linearVelocity.y < -0.1f)
            {
                rb.gravityScale = defaultGravity * fallMultiplier;
            }
            else if (rb.linearVelocity.y > 0.1f)
            {
                rb.gravityScale = defaultGravity * upwardMultiplier;
            }
            else
            {
                rb.gravityScale = defaultGravity;
            }
        }
        else
        {
            rb.gravityScale = 0f;
        }

        if (isDashing) return;

        if (isChargingJump && isGrounded)
        {
            rb.linearVelocity = new Vector2(0, rb.linearVelocity.y);
        }
        else
        {
            float currentSpeed = isCrouching ? crouchSpeed : moveSpeed;
            rb.linearVelocity = new Vector2(moveInput.x * currentSpeed, rb.linearVelocity.y);
        }
    }

    private void ResetDashes()
    {
        if (hasHorizontalDashed || hasVerticalDashed)
        {
            hasHorizontalDashed = false;
            hasVerticalDashed = false;
            UpdateDashUI();
        }
    }

    private void UpdateDashUI()
    {
        if (dashHudAnimator == null) return;

        int newCharges = 2;
        if (hasHorizontalDashed) newCharges = 0;
        else if (hasVerticalDashed) newCharges = 1;

        if (newCharges == currentDashCharges) return;

        if (currentDashCharges == 2 && newCharges == 1) dashHudAnimator.Play("dash_use_half_1");
        else if (currentDashCharges == 1 && newCharges == 0) dashHudAnimator.Play("dash_use_half_2");
        else if (currentDashCharges == 2 && newCharges == 0) dashHudAnimator.Play("dash_use_all");
        else if (currentDashCharges == 1 && newCharges == 2) dashHudAnimator.Play("dash_recharge_half");
        else if (currentDashCharges == 0 && newCharges == 2) dashHudAnimator.Play("dash_recharge_all");

        currentDashCharges = newCharges;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Hazard") && !isDead)
        {
            StartCoroutine(DeathRoutine());
        }
    }

    public void AtualizarCheckpoint(Vector2 novaPosicao)
    {
        startPosition = novaPosicao;
    }

    private IEnumerator DeathRoutine()
    {
        isDead = true;

        if (dashCoroutine != null) StopCoroutine(dashCoroutine);
        if (shadowCoroutine != null) StopCoroutine(shadowCoroutine);

        rb.linearVelocity = Vector2.zero;
        rb.gravityScale = 0f;
        moveInput = Vector2.zero;

        isDashing = false;
        isChargingJump = false;
        isShadowMode = false;
        isSuspended = false;
        canDash = true;
        canShadow = true;
        isCrouchButtonHeld = false;

        if (shadowHudAnimator != null) shadowHudAnimator.SetBool("IsActive", false);

        if (isCrouching) SetCrouchState(false);
        if (spriteRenderer != null) spriteRenderer.flipY = false;

        // Se morrer no modo sombra, volta a luz pro normal imediatamente
        if (luzDoPlayer != null) luzDoPlayer.color = corLuzNormal;

        if (animator != null)
        {
            animator.SetBool("IsDashing", false);
            animator.SetBool("IsCharging", false);
            animator.SetBool("IsShadow", false);
            animator.SetBool("IsCrouching", false);
            animator.SetTrigger("Die");
        }

        yield return new WaitForSeconds(deathDelay);

        transform.position = startPosition;
        rb.gravityScale = defaultGravity;

        hasHorizontalDashed = false;
        hasVerticalDashed = false;
        UpdateDashUI();

        if (animator != null)
        {
            animator.ResetTrigger("Die");
            animator.Play("idle_Clip");
        }

        isDead = false;
    }

    void OnMove(InputValue value)
    {
        if (isDead) return;
        moveInput = value.Get<Vector2>();
    }

    void OnShadow(InputValue value)
    {
        if (isDead) return;

        if (value.isPressed)
        {
            if (isShadowMode)
            {
                ExitShadowMode();
            }
            else if (canShadow && !isDashing)
            {
                if (isCrouching)
                {
                    if (!TryUncrouch()) return;
                }

                if (!hasUsedShadowTutorial && tutorialPromptE != null)
                {
                    Collider2D portalCol = Physics2D.OverlapCircle(transform.position, portalDetectRadius, portalLayer);
                    if (portalCol != null)
                    {
                        hasUsedShadowTutorial = true;
                        tutorialPromptE.SetActive(false);
                    }
                }

                shadowCoroutine = StartCoroutine(ShadowRoutine());
            }
        }
    }

    private IEnumerator ShadowRoutine()
    {
        canShadow = false;
        isShadowMode = true;

        // Muda a cor da luz do player para roxo ao entrar na sombra
        if (luzDoPlayer != null) luzDoPlayer.color = corLuzSombra;

        if (shadowHudAnimator != null) shadowHudAnimator.SetBool("IsActive", true);

        yield return new WaitForSeconds(shadowDuration);

        ExitShadowMode();
    }

    private void ExitShadowMode()
    {
        if (shadowCoroutine != null) StopCoroutine(shadowCoroutine);

        isShadowMode = false;
        isSuspended = false;
        currentPortal = null;

        // Devolve a luz para o rosa normal ao sair da sombra
        if (luzDoPlayer != null) luzDoPlayer.color = corLuzNormal;

        if (animator != null) animator.SetBool("IsShadow", false);
        if (shadowHudAnimator != null) shadowHudAnimator.SetBool("IsActive", false);

        rb.gravityScale = defaultGravity;

        StartCoroutine(ShadowCooldownRoutine());
    }

    private IEnumerator ShadowCooldownRoutine()
    {
        canShadow = false;
        yield return new WaitForSeconds(shadowCooldown);
        canShadow = true;
    }

    void OnJump(InputValue value)
    {
        if (isDead) return;

        if (value.isPressed)
        {
            if ((isGrounded || isSuspended) && !isDashing)
            {
                if (isCrouching && !TryUncrouch()) return;
                isChargingJump = true;
                if (animator != null) animator.SetBool("IsCharging", true);
            }
        }
        else
        {
            if (isChargingJump)
            {
                if (isSuspended)
                {
                    ExitShadowMode();
                }

                rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
                isChargingJump = false;
                if (animator != null) animator.SetBool("IsCharging", false);
            }
        }
    }

    void OnDash(InputValue value)
    {
        if (isDead) return;

        if (value.isPressed)
        {
            Vector2 dashDir = moveInput.normalized;
            if (dashDir == Vector2.zero) dashDir = new Vector2(spriteRenderer.flipX ? -1 : 1, 0);

            bool isHorizontalDash = Mathf.Abs(dashDir.x) > 0.1f;
            bool isVerticalDash = Mathf.Abs(dashDir.y) > 0.1f;

            if (!canDash || isDashing) return;

            if (isSuspended)
            {
                ExitShadowMode();
            }
            else
            {
                if (isHorizontalDash && hasHorizontalDashed) return;
                if (isVerticalDash && hasVerticalDashed) return;

                if (isCrouching && !TryUncrouch()) return;
            }

            if (dashCoroutine != null) StopCoroutine(dashCoroutine);
            dashCoroutine = StartCoroutine(DashRoutine(dashDir, isHorizontalDash, isVerticalDash));
        }
    }

    void OnCrouch(InputValue value)
    {
        if (isDead) return;

        isCrouchButtonHeld = value.isPressed;

        if (isCrouchButtonHeld)
        {
            if (isGrounded && !isDashing && !isChargingJump && !isSuspended)
            {
                SetCrouchState(true);
            }
        }
        else
        {
            if (isCrouching)
            {
                TryUncrouch();
            }
        }
    }

    private bool TryUncrouch()
    {
        bool isCeilingAbove = Physics2D.OverlapCircle(ceilingCheck.position, ceilingCheckRadius, groundLayer);
        if (isCeilingAbove) return false;

        SetCrouchState(false);
        return true;
    }

    private void SetCrouchState(bool state)
    {
        isCrouching = state;
        col.size = state ? crouchColliderSize : normalColliderSize;
        col.offset = state ? crouchColliderOffset : normalColliderOffset;
    }

    private IEnumerator DashRoutine(Vector2 dashDirection, bool isHorizontal, bool isVertical)
    {
        canDash = false;
        isDashing = true;

        if (isHorizontal) hasHorizontalDashed = true;
        if (isVertical) hasVerticalDashed = true;

        UpdateDashUI();

        if (spriteRenderer != null) spriteRenderer.flipY = false;

        if (animator != null)
        {
            animator.SetBool("IsDashing", true);

            int directionCode = 0;
            if (Mathf.Abs(dashDirection.y) > 0.1f)
            {
                directionCode = 1;
                if (spriteRenderer != null)
                {
                    spriteRenderer.flipY = dashDirection.y < -0.1f;
                }
            }
            animator.SetInteger("DashDirection", directionCode);
        }

        dashDirection.y *= verticalDashMultiplier;

        rb.gravityScale = 0f;
        rb.linearVelocity = dashDirection * dashSpeed;

        yield return new WaitForSeconds(dashDuration);

        rb.gravityScale = defaultGravity;
        isDashing = false;
        if (animator != null) animator.SetBool("IsDashing", false);
        if (spriteRenderer != null) spriteRenderer.flipY = false;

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
            Gizmos.color = Color.blue;
            Gizmos.DrawWireSphere(ceilingCheck.position, ceilingCheckRadius);
        }
        Gizmos.color = Color.magenta;
        Gizmos.DrawWireSphere(transform.position, portalDetectRadius);
    }
}