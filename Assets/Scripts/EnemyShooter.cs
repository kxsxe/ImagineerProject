using UnityEngine;

public class EnemyShooter : MonoBehaviour
{
    [Header("공격 설정")]
    public GameObject bulletPrefab;
    public float fireInterval = 1.5f;
    public float attackRange = 8f;

    [Header("3방향 공격 설정")]
    [Range(0f, 100f)]
    public float tripleShotChance = 30f;
    public float spreadAngle = 20f;

    [Header("이동 설정")]
    public float moveSpeed = 1.8f;
    public float preferredDistance = 4f;
    public float retreatDistance = 2.5f;

    [Header("좌우 이동 설정")]
    public float strafeSpeed = 1.3f;
    public float strafeChangeInterval = 2f;

    private Transform player;
    private Rigidbody2D rb;
    private EnemyHealth enemyHealth;

    private float fireTimer;
    private float strafeTimer;
    private float strafeDirection;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        enemyHealth = GetComponent<EnemyHealth>();
    }

    void Start()
    {
        GameObject playerObject =
            GameObject.FindGameObjectWithTag("Player");

        if (playerObject != null)
            player = playerObject.transform;

        fireTimer = fireInterval;
        strafeTimer = strafeChangeInterval;

        strafeDirection = Random.value < 0.5f
            ? -1f
            : 1f;
    }

    void Update()
    {
        if (Time.timeScale == 0f || player == null)
            return;

        float distance = Vector2.Distance(
            transform.position,
            player.position
        );

        if (distance > attackRange)
            return;

        fireTimer -= Time.deltaTime;

        if (fireTimer <= 0f)
        {
            Shoot();
            fireTimer = Mathf.Max(0.1f, fireInterval);
        }

        strafeTimer -= Time.deltaTime;

        if (strafeTimer <= 0f)
        {
            strafeDirection *= -1f;

            strafeTimer = Mathf.Max(
                0.1f,
                strafeChangeInterval
            );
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

        // 넉백 중에는 EnemyHealth가 이동을 담당
        if (enemyHealth != null &&
            enemyHealth.IsKnockedBack)
        {
            return;
        }

        Vector2 toPlayer =
            (Vector2)player.position - rb.position;

        float distance = toPlayer.magnitude;

        if (distance > attackRange)
        {
            rb.linearVelocity = Vector2.zero;
            return;
        }

        Vector2 direction = toPlayer.normalized;
        Vector2 movement = Vector2.zero;

        // 플레이어가 너무 가까우면 후퇴
        if (distance < retreatDistance)
        {
            movement = -direction * moveSpeed;
        }

        // 플레이어가 멀면 접근
        else if (distance > preferredDistance)
        {
            movement = direction * moveSpeed;
        }

        // 좌우 이동
        Vector2 sideways = new Vector2(
            -direction.y,
            direction.x
        );

        movement += sideways *
            strafeDirection * strafeSpeed;

        float maxSpeed = Mathf.Max(
            moveSpeed,
            strafeSpeed
        );

        rb.linearVelocity = Vector2.ClampMagnitude(
            movement,
            maxSpeed
        );
    }

    void Shoot()
    {
        if (bulletPrefab == null || player == null)
            return;

        Vector2 direction =
            ((Vector2)player.position -
            (Vector2)transform.position).normalized;

        float randomChance = Random.Range(0f, 100f);

        if (randomChance < tripleShotChance)
        {
            FireBullet(
                RotateDirection(direction, -spreadAngle)
            );

            FireBullet(direction);

            FireBullet(
                RotateDirection(direction, spreadAngle)
            );
        }
        else
        {
            FireBullet(direction);
        }
    }

    void FireBullet(Vector2 direction)
    {
        GameObject bulletObject = Instantiate(
            bulletPrefab,
            transform.position,
            Quaternion.identity
        );

        EnemyBullet bullet =
            bulletObject.GetComponent<EnemyBullet>();

        if (bullet != null)
            bullet.SetDirection(direction);
    }

    Vector2 RotateDirection(
        Vector2 direction,
        float angle
    )
    {
        float radians = angle * Mathf.Deg2Rad;

        float cos = Mathf.Cos(radians);
        float sin = Mathf.Sin(radians);

        return new Vector2(
            direction.x * cos - direction.y * sin,
            direction.x * sin + direction.y * cos
        ).normalized;
    }

    void OnDisable()
    {
        if (rb != null)
            rb.linearVelocity = Vector2.zero;
    }
}