using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    [Header("이동 설정")]
    public float moveSpeed = 5f;

    [Header("조작 상태")]
    public bool canMove = true;

    private Rigidbody2D rb;
    private Vector2 moveInput;
    private PlayerHealth playerHealth;

    // 애니메이션
    private Animator animator;
    private static readonly int IsMoving =
        Animator.StringToHash("IsMoving");

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        playerHealth = GetComponent<PlayerHealth>();
        animator = GetComponent<Animator>();
    }

    void Update()
    {
        if (Time.timeScale == 0f || !canMove)
        {
            moveInput = Vector2.zero;
            UpdateAnimation();
            return;
        }

        if (Keyboard.current == null)
        {
            moveInput = Vector2.zero;
            UpdateAnimation();
            return;
        }

        float moveX = 0f;
        float moveY = 0f;

        if (Keyboard.current.aKey.isPressed)
            moveX = -1f;

        if (Keyboard.current.dKey.isPressed)
            moveX = 1f;

        if (Keyboard.current.wKey.isPressed)
            moveY = 1f;

        if (Keyboard.current.sKey.isPressed)
            moveY = -1f;

        moveInput = new Vector2(moveX, moveY).normalized;

        UpdateAnimation();
    }

    void FixedUpdate()
    {
        if (rb == null)
            return;

        if (Time.timeScale == 0f || !canMove)
        {
            rb.linearVelocity = Vector2.zero;
            return;
        }

        // 넉백 중에는 이동 속도를 덮어쓰지 않음
        if (playerHealth != null &&
            playerHealth.IsKnockedBack)
        {
            return;
        }

        rb.linearVelocity = moveInput * moveSpeed;
    }

    void UpdateAnimation()
    {
        if (animator == null)
            return;

        bool isMoving = canMove &&
                        Time.timeScale > 0f &&
                        moveInput.sqrMagnitude > 0.01f;

        // 넉백 중에는 입력 대신 실제 이동 속도를 확인
        if (playerHealth != null &&
            playerHealth.IsKnockedBack)
        {
            isMoving = rb != null &&
                       rb.linearVelocity.sqrMagnitude > 0.01f;
        }

        animator.SetBool(IsMoving, isMoving);
    }

    public void SetMovementEnabled(bool enabled)
    {
        canMove = enabled;

        if (!enabled)
        {
            moveInput = Vector2.zero;

            if (rb != null)
                rb.linearVelocity = Vector2.zero;

            if (animator != null)
                animator.SetBool(IsMoving, false);
        }
    }
}