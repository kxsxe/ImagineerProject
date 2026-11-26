using UnityEngine;

public class CorruptedEnemyAI : MonoBehaviour
{
    [Header("추적 설정")]
    public float moveSpeed = 2f;
    public float attackDistance = 4f;

    [Header("돌진 설정")]
    public float aimTime = 0.6f;
    public float chargeSpeed = 7f;
    public float chargeDuration = 0.35f;

    [Header("휴식 설정")]
    public float restTime = 1.5f;

    [Header("탄환 설정")]
    public GameObject bulletPrefab;
    public float bulletSpeed = 5f;
    public float spreadAngle = 20f;
    public float bulletSpawnOffset = 0.7f;

    [Header("오염 지대 설정")]
    public GameObject corruptionPoolPrefab;

    [Header("경고 색상")]
    public Color warningColor = Color.red;
    public float flashInterval = 0.1f;

    [Header("스프라이트 방향 설정")]
    public bool spriteFacesRight = true;

    private Transform player;
    private Rigidbody2D rb;
    private SpriteRenderer spriteRenderer;
    private EnemyHealth enemyHealth;

    private Color originalColor;
    private Vector2 chargeDirection;

    private float stateTimer;
    private float flashTimer;
    private bool flashVisible;

    private enum State
    {
        Chasing,
        Aiming,
        Charging,
        Resting
    }

    private State currentState = State.Chasing;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();

        spriteRenderer =
            GetComponentInChildren<SpriteRenderer>();

        // 넉백 상태 확인용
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
    }

    void Update()
    {
        if (Time.timeScale == 0f || player == null)
            return;

        // 넉백 중에는 공격 상태 진행 일시정지
        if (enemyHealth != null &&
            enemyHealth.IsKnockedBack)
        {
            return;
        }

        stateTimer -= Time.deltaTime;

        switch (currentState)
        {
            case State.Chasing:

                float distance = Vector2.Distance(
                    transform.position,
                    player.position
                );

                if (distance <= attackDistance)
                    StartAiming();

                break;

            case State.Aiming:

                UpdateWarning();

                if (stateTimer <= 0f)
                    StartCharging();

                break;

            case State.Charging:

                if (stateTimer <= 0f)
                    StartResting();

                break;

            case State.Resting:

                if (stateTimer <= 0f)
                    currentState = State.Chasing;

                break;
        }
    }

    void FixedUpdate()
    {
        if (rb == null)
            return;

        if (Time.timeScale == 0f || player == null)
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

        if (currentState == State.Chasing)
        {
            Vector2 direction =
                ((Vector2)player.position -
                rb.position).normalized;

            rb.linearVelocity =
                direction * moveSpeed;

            // 추적 중 플레이어 방향 바라보기
            UpdateFacingDirection(direction.x);
        }
        else if (currentState == State.Charging)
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
        currentState = State.Aiming;

        stateTimer = Mathf.Max(
            0.01f,
            aimTime
        );

        flashTimer = 0f;
        flashVisible = false;

        // 돌진 준비 중 플레이어 방향 바라보기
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
            flashVisible = !flashVisible;

            spriteRenderer.color = flashVisible
                ? warningColor
                : originalColor;

            flashTimer = Mathf.Max(
                0.01f,
                flashInterval
            );
        }
    }

    void StartCharging()
    {
        currentState = State.Charging;

        stateTimer = Mathf.Max(
            0.01f,
            chargeDuration
        );

        chargeDirection =
            ((Vector2)player.position -
            (Vector2)transform.position).normalized;

        // 실제 돌진 방향으로 바라보기
        UpdateFacingDirection(chargeDirection.x);

        RestoreColor();
    }

    void StartResting()
    {
        currentState = State.Resting;

        stateTimer = Mathf.Max(
            0.01f,
            restTime
        );

        if (rb != null)
            rb.linearVelocity = Vector2.zero;

        RestoreColor();

        SpawnCorruptionPool();
        FireSpread();
    }

    void SpawnCorruptionPool()
    {
        if (corruptionPoolPrefab == null)
            return;

        Instantiate(
            corruptionPoolPrefab,
            transform.position,
            Quaternion.identity
        );
    }

    void FireSpread()
    {
        if (bulletPrefab == null || player == null)
            return;

        Vector2 direction =
            ((Vector2)player.position -
            (Vector2)transform.position).normalized;

        if (direction.sqrMagnitude < 0.001f)
            direction = Vector2.down;

        float baseAngle =
            Mathf.Atan2(
                direction.y,
                direction.x
            ) * Mathf.Rad2Deg;

        for (int i = -1; i <= 1; i++)
        {
            float angle =
                baseAngle + i * spreadAngle;

            float radians =
                angle * Mathf.Deg2Rad;

            Vector2 bulletDirection =
                new Vector2(
                    Mathf.Cos(radians),
                    Mathf.Sin(radians)
                );

            Vector3 spawnPosition =
                transform.position +
                (Vector3)(
                    bulletDirection * bulletSpawnOffset
                );

            GameObject bulletObject = Instantiate(
                bulletPrefab,
                spawnPosition,
                Quaternion.identity
            );

            EnemyBullet bullet =
                bulletObject.GetComponent<EnemyBullet>();

            if (bullet != null)
            {
                bullet.speed = bulletSpeed;

                bullet.SetDirection(
                    bulletDirection
                );
            }
        }
    }

    // 오염 적의 좌우 방향 전환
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

    void OnDisable()
    {
        if (rb != null)
            rb.linearVelocity = Vector2.zero;

        RestoreColor();
    }
}