using UnityEngine;

public class EnemyFollow : MonoBehaviour
{
    [Header("이동 설정")]
    public float moveSpeed = 1.8f;

    [Header("근접 가속 설정")]
    public float closeMoveSpeed = 2.5f;
    public float accelerationDistance = 2f;

    [Header("적 간격 유지 설정")]
    public float separationDistance = 1.2f;
    public float separationStrength = 1.5f;

    [Header("인형 바라보는 방향")]
    public bool spriteFacesRight = true;

    private Transform player;
    private Rigidbody2D rb;
    private SpriteRenderer spriteRenderer;

    private static readonly System.Collections.Generic.List<EnemyFollow>
        activeEnemies = new System.Collections.Generic.List<EnemyFollow>();

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponentInChildren<SpriteRenderer>();
    }

    void OnEnable()
    {
        if (!activeEnemies.Contains(this))
            activeEnemies.Add(this);
    }

    void OnDisable()
    {
        activeEnemies.Remove(this);

        if (rb != null)
            rb.linearVelocity = Vector2.zero;
    }

    void Start()
    {
        GameObject playerObject =
            GameObject.FindGameObjectWithTag("Player");

        if (playerObject != null)
            player = playerObject.transform;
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

        Vector2 toPlayer =
            (Vector2)player.position - rb.position;

        float distance = toPlayer.magnitude;

        float currentSpeed = moveSpeed;

        if (distance <= accelerationDistance)
            currentSpeed = closeMoveSpeed;

        Vector2 followDirection = toPlayer.normalized;

        Vector2 separationDirection = Vector2.zero;

        foreach (EnemyFollow other in activeEnemies)
        {
            if (other == null || other == this ||
                other.rb == null)
                continue;

            Vector2 away =
                rb.position - other.rb.position;

            float enemyDistance = away.magnitude;

            if (enemyDistance > 0.001f &&
                enemyDistance < separationDistance)
            {
                float weight =
                    1f - enemyDistance / separationDistance;

                separationDirection +=
                    away.normalized * weight;
            }
        }

        Vector2 finalDirection =
            followDirection +
            separationDirection * separationStrength;

        if (finalDirection.sqrMagnitude > 0.001f)
        {
            rb.linearVelocity =
                finalDirection.normalized * currentSpeed;
        }
        else
        {
            rb.linearVelocity = Vector2.zero;
        }

        // 실제 이동 방향에 맞춰 인형 좌우 반전
        if (spriteRenderer != null)
        {
            float horizontalMovement = rb.linearVelocity.x;

            if (horizontalMovement > 0.05f)
            {
                // 오른쪽으로 이동
                spriteRenderer.flipX = !spriteFacesRight;
            }
            else if (horizontalMovement < -0.05f)
            {
                // 왼쪽으로 이동
                spriteRenderer.flipX = spriteFacesRight;
            }
        }
    }
}