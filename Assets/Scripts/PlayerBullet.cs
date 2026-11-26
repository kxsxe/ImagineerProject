using UnityEngine;

public class PlayerBullet : MonoBehaviour
{
    [Header("총알 설정")]
    public float speed = 10f;
    public float lifeTime = 3f;
    public int damage = 1;

    [Header("적중 효과")]
    public GameObject hitEffectPrefab;
    public AudioClip hitSound;

    [Range(0f, 1f)]
    public float hitVolume = 0.5f;

    [Header("총알 이미지 방향")]
    public float spriteAngleOffset = 0f;

    private Rigidbody2D rb;
    private bool hasHit = false;
    private Vector2 bulletDirection;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Start()
    {
        Destroy(gameObject, lifeTime);
    }

    public void SetDirection(Vector2 direction)
    {
        if (direction.sqrMagnitude < 0.001f)
            return;

        bulletDirection = direction.normalized;

        // 총알이 날아가는 방향으로 이미지 회전
        float angle = Mathf.Atan2(
            bulletDirection.y,
            bulletDirection.x
        ) * Mathf.Rad2Deg;

        transform.rotation = Quaternion.Euler(
            0f,
            0f,
            angle + spriteAngleOffset
        );

        // 기존 총알 이동 기능 유지
        if (rb != null)
        {
            rb.linearVelocity = bulletDirection * speed;
        }
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (hasHit)
            return;

        EnemyHealth enemyHealth =
            collision.GetComponentInParent<EnemyHealth>();

        if (enemyHealth != null)
        {
            hasHit = true;

            Vector2 hitDirection = bulletDirection;

            if (hitDirection.sqrMagnitude < 0.001f)
            {
                hitDirection =
                    ((Vector2)enemyHealth.transform.position -
                    (Vector2)transform.position).normalized;
            }

            enemyHealth.TakeDamage(
                damage,
                hitDirection
            );

            PlayHitEffect();
            Destroy(gameObject);
            return;
        }

        BossHealth bossHealth =
            collision.GetComponentInParent<BossHealth>();

        if (bossHealth != null)
        {
            hasHit = true;

            bossHealth.TakeDamage(damage);

            PlayHitEffect();
            Destroy(gameObject);
            return;
        }

        if (collision.CompareTag("Wall"))
        {
            hasHit = true;

            PlayHitEffect();
            Destroy(gameObject);
        }
    }

    void PlayHitEffect()
    {
        if (hitEffectPrefab != null)
        {
            GameObject effect = Instantiate(
                hitEffectPrefab,
                transform.position,
                Quaternion.identity
            );

            ParticleSystem particles =
                effect.GetComponent<ParticleSystem>();

            if (particles != null)
            {
                float duration =
                    particles.main.duration +
                    particles.main.startLifetime.constantMax;

                Destroy(effect, duration + 0.2f);
            }
            else
            {
                Destroy(effect, 2f);
            }
        }

        if (hitSound != null)
        {
            AudioSource.PlayClipAtPoint(
                hitSound,
                transform.position,
                hitVolume
            );
        }
    }
}