using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(CapsuleCollider2D))]
public class PlayerMovement : MonoBehaviour
{
    [Header("Configurações de Movimento")]
    public float moveSpeed = 5f;
    public float jumpForce = 12f;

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

    [Header("Verificações de Ambiente")]
    public Transform groundCheck;
    public float groundCheckRadius = 0.2f;
    public LayerMask groundLayer;

    [Header("Referências")]
    [SerializeField] private SpriteRenderer spriteRenderer;
    [SerializeField] private Animator animator;

    private Rigidbody2D rb;
    private CapsuleCollider2D col;

    private float defaultGravity;
    private Vector2 normalColliderSize;
    private Vector2 normalColliderOffset;
    private Vector2 moveInput;

    private bool isGrounded;
    private bool isChargingJump;
    private bool isDashing;
    private bool canDash = true;
    private bool isCrouching = false;

    private int airDashesUsed = 0;
    private bool hasHorizontalDashedInAir = false;

    private bool isShadowMode = false;
    private bool isSuspended = false;
    private bool canShadow = true;
    private Transform currentPortal;
    private Coroutine shadowCoroutine;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        col = GetComponent<CapsuleCollider2D>();

        defaultGravity = rb.gravityScale;
        normalColliderSize = col.size;
        normalColliderOffset = col.offset;
    }

    void Update()
    {
        isGrounded = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer);

        if (isGrounded && !isDashing)
        {
            airDashesUsed = 0;
            hasHorizontalDashedInAir = false;
        }

        if (isShadowMode && !isSuspended)
        {
            Collider2D portalCol = Physics2D.OverlapCircle(transform.position, portalDetectRadius, portalLayer);
            if (portalCol != null)
            {
                isSuspended = true;
                currentPortal = portalCol.transform;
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
        if (isSuspended && currentPortal != null)
        {
            rb.gravityScale = 0f;
            rb.linearVelocity = Vector2.zero;
            transform.position = Vector2.MoveTowards(transform.position, currentPortal.position, portalPullSpeed * Time.fixedDeltaTime);
            return;
        }

        if (!isDashing) rb.gravityScale = defaultGravity;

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

    void OnMove(InputValue value)
    {
        moveInput = value.Get<Vector2>();
    }

    void OnShadow(InputValue value)
    {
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

                shadowCoroutine = StartCoroutine(ShadowRoutine());
            }
        }
    }

    private IEnumerator ShadowRoutine()
    {
        canShadow = false;
        isShadowMode = true;

        yield return new WaitForSeconds(shadowDuration);

        ExitShadowMode();
    }

    private void ExitShadowMode()
    {
        if (shadowCoroutine != null) StopCoroutine(shadowCoroutine);

        isShadowMode = false;
        isSuspended = false;
        currentPortal = null;

        if (animator != null) animator.SetBool("IsShadow", false);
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
        if (value.isPressed)
        {
            Vector2 dashDir = moveInput.normalized;
            if (dashDir == Vector2.zero) dashDir = new Vector2(spriteRenderer.flipX ? -1 : 1, 0);

            bool isHorizontalDash = Mathf.Abs(dashDir.x) > 0.1f;

            if (isSuspended)
            {
                ExitShadowMode();
                StartCoroutine(DashRoutine(dashDir, isHorizontalDash));
                return;
            }

            if (canDash && !isDashing)
            {
                if (!isGrounded)
                {
                    if (airDashesUsed >= 2) return;
                    if (isHorizontalDash && hasHorizontalDashedInAir) return;
                }

                if (isCrouching && !TryUncrouch()) return;
                StartCoroutine(DashRoutine(dashDir, isHorizontalDash));
            }
        }
    }

    void OnCrouch(InputValue value)
    {
        if (value.isPressed && isGrounded && !isDashing && !isChargingJump && !isSuspended)
        {
            if (isCrouching) TryUncrouch();
            else SetCrouchState(true);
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

    private IEnumerator DashRoutine(Vector2 dashDirection, bool isHorizontal)
    {
        canDash = false;
        isDashing = true;

        if (!isGrounded)
        {
            airDashesUsed++;
            if (isHorizontal) hasHorizontalDashedInAir = true;
        }

        if (animator != null) animator.SetBool("IsDashing", true);

        dashDirection.y *= verticalDashMultiplier;

        rb.gravityScale = 0f;
        rb.linearVelocity = dashDirection * dashSpeed;

        yield return new WaitForSeconds(dashDuration);

        rb.gravityScale = defaultGravity;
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
            Gizmos.color = Color.blue;
            Gizmos.DrawWireSphere(ceilingCheck.position, ceilingCheckRadius);
        }
        Gizmos.color = Color.magenta;
        Gizmos.DrawWireSphere(transform.position, portalDetectRadius);
    }
}