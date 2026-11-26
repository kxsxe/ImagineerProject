using UnityEngine;

public class RangedEnemyMovement : MonoBehaviour
{
    [Header("이동 설정")]
    public float moveSpeed = 2f;

    [Header("거리 설정")]
    public float preferredDistance = 5f;
    public float distanceTolerance = 0.5f;

    private Transform player;
    private Rigidbody2D rb;
    private EnemyHealth enemyHealth;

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
        {
            player = playerObject.transform;
        }
    }

    void FixedUpdate()
    {
        if (rb == null)
            return;

        if (Time.timeScale == 0f)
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

        if (player == null)
        {
            rb.linearVelocity = Vector2.zero;
            return;
        }

        Vector2 direction =
            ((Vector2)player.position - rb.position).normalized;

        float distance =
            Vector2.Distance(
                rb.position,
                player.position
            );

        // 플레이어가 멀면 접근
        if (distance >
            preferredDistance + distanceTolerance)
        {
            rb.linearVelocity =
                direction * moveSpeed;
        }

        // 플레이어가 가까우면 후퇴
        else if (distance <
                 preferredDistance - distanceTolerance)
        {
            rb.linearVelocity =
                -direction * moveSpeed;
        }

        // 적당한 거리면 정지
        else
        {
            rb.linearVelocity = Vector2.zero;
        }
    }
}