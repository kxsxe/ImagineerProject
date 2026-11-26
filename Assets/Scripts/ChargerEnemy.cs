
using UnityEngine;

public class ChargerEnemy : MonoBehaviour
{
    [Header("돌진 공격 설정")]
    public float aimTime = 0.55f;
    public float chargeSpeed = 6.5f;
    public float chargeDuration = 0.35f;
    public float restTime = 1.1f;

    [Header("공격력")]
    public int damage = 1;

    [Header("경고 색상 설정")]
    public Color warningColor = Color.red;
    public float warningFlashInterval = 0.1f;

    [Header("스프라이트 방향 설정")]
    public bool spriteFacesRight = false;

    private Transform player;
    private Rigidbody2D rb;
    private SpriteRenderer spriteRenderer;
    private EnemyHealth enemyHealth;

    private Color originalColor;
    private Vector2 chargeDirection;

    private float stateTimer;
    private float flashTimer;

    private bool warningVisible;
    private bool isDead;

    private enum ChargerState
    {
        Aiming,
        Charging,
        Resting
    }

    private ChargerState currentState;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponentInChildren<SpriteRenderer>();
        enemyHealth = GetComponent<EnemyHealth>();

        if (spriteRenderer != null)
            originalColor = spriteRenderer.color;
    }

    void Start()
    {
        GameObject playerObject =
            GameObject.FindGameObjectWithTag("Player");

        if (playerObject != null)
            player = playerObject.transform;

        StartAiming();
    }

    void Update()
    {
        if (isDead || Time.timeScale == 0f)
            return;

        if (player == null)
            return;

        // 넉백 중에는 돌진 상태 타이머도 일시정지
        if (enemyHealth != null &&
            enemyHealth.IsKnockedBack)
        {
            return;
        }

        stateTimer -= Time.deltaTime;

        switch (currentState)
        {
            case ChargerState.Aiming:
                UpdateWarning();

                if (stateTimer <= 0f)
                    StartCharging();

                break;

            case ChargerState.Charging:
                if (stateTimer <= 0f)
                    StartResting();

                break;

            case ChargerState.Resting:
                if (stateTimer <= 0f)
                    StartAiming();

                break;
        }
    }

    void FixedUpdate()
    {
        if (rb == null)
            return;

        if (isDead || Time.timeScale == 0f)
        {
            rb.linearVelocity = Vector2.zero;
            return;
        }

        // 넉백 중에는 EnemyHealth가 속도를 제어
        if (enemyHealth != null &&
            enemyHealth.IsKnockedBack)
        {
            return;
        }

        if (currentState == ChargerState.Charging)
        {
            rb.linearVelocity =
                chargeDirection * chargeSpeed;
        }
        else
        {
            rb.linearVelocity = Vector2.zero;
        }
    }

    void StartAiming()
    {
        currentState = ChargerState.Aiming;
        stateTimer = Mathf.Max(0.01f, aimTime);

        flashTimer = 0f;
        warningVisible = false;

        if (rb != null)
            rb.linearVelocity = Vector2.zero;

        // 돌진을 준비하면서 플레이어 방향 바라보기
        if (player != null)
        {
            Vector2 direction =
                (Vector2)player.position -
                (Vector2)transform.position;

            UpdateFacingDirection(direction.x);
        }
    }

    void UpdateWarning()
    {
        if (spriteRenderer == null)
            return;

        flashTimer -= Time.deltaTime;

        if (flashTimer <= 0f)
        {
            warningVisible = !warningVisible;

            spriteRenderer.color = warningVisible
                ? warningColor
                : originalColor;

            flashTimer = Mathf.Max(
                0.01f,
                warningFlashInterval
            );
        }
    }

    void StartCharging()
    {
        if (player == null)
            return;

        currentState = ChargerState.Charging;
        stateTimer = Mathf.Max(0.01f, chargeDuration);

        Vector2 direction =
            (Vector2)player.position -
            (Vector2)transform.position;

        chargeDirection = direction.normalized;

        // 실제 돌진 방향으로 스프라이트 반전
        UpdateFacingDirection(chargeDirection.x);

        RestoreColor();
    }

    void StartResting()
    {
        currentState = ChargerState.Resting;
        stateTimer = Mathf.Max(0.01f, restTime);

        if (rb != null)
            rb.linearVelocity = Vector2.zero;

        RestoreColor();
    }

    // 거미가 이동하는 좌우 방향에 맞춰 반전
    void UpdateFacingDirection(float horizontalDirection)
    {
        if (spriteRenderer == null)
            return;

        if (horizontalDirection > 0.05f)
        {
            spriteRenderer.flipX = !spriteFacesRight;
        }
        else if (horizontalDirection < -0.05f)
        {
            spriteRenderer.flipX = spriteFacesRight;
        }
    }

    void RestoreColor()
    {
        if (spriteRenderer != null)
            spriteRenderer.color = originalColor;
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        DamagePlayer(collision.gameObject);
    }

    void OnCollisionStay2D(Collision2D collision)
    {
        DamagePlayer(collision.gameObject);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        DamagePlayer(other.gameObject);
    }

    void OnTriggerStay2D(Collider2D other)
    {
        DamagePlayer(other.gameObject);
    }

    void DamagePlayer(GameObject target)
    {
        if (isDead || target == null)
            return;

        PlayerHealth playerHealth =
            target.GetComponentInParent<PlayerHealth>();

        if (playerHealth == null)
            return;

        playerHealth.TakeDamage(damage);
    }

    void OnDisable()
    {
        isDead = true;

        if (rb != null)
            rb.linearVelocity = Vector2.zero;

        RestoreColor();
    }
}