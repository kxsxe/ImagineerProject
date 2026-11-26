using UnityEngine;

public class EnemyBullet : MonoBehaviour
{
    [Header("총알 설정")]
    public float speed = 6f;
    public float lifeTime = 5f;
    public int damage = 1;

    [Header("탄환 방향 설정")]
    public bool rotateToDirection = true;
    public float spriteAngleOffset = 0f;

    [Header("적중 효과")]
    public GameObject hitEffectPrefab;
    public AudioClip hitSound;

    [Range(0f, 1f)]
    public float hitVolume = 0.5f;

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

        if (rotateToDirection)
        {
            float angle = Mathf.Atan2(
                bulletDirection.y,
                bulletDirection.x
            ) * Mathf.Rad2Deg;

            transform.rotation = Quaternion.Euler(
                0f,
                0f,
                angle + spriteAngleOffset
            );
        }

        if (rb != null)
        {
            rb.linearVelocity =
                bulletDirection * speed;
        }
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (hasHit)
            return;

        PlayerHealth playerHealth =
            collision.GetComponentInParent<PlayerHealth>();

        if (playerHealth != null)
        {
            hasHit = true;

            Vector2 hitDirection = bulletDirection;

            if (hitDirection.sqrMagnitude < 0.001f)
            {
                if (rb != null &&
                    rb.linearVelocity.sqrMagnitude > 0.001f)
                {
                    hitDirection =
                        rb.linearVelocity.normalized;
                }
                else
                {
                    hitDirection =
                        ((Vector2)playerHealth.transform.position -
                        (Vector2)transform.position).normalized;
                }
            }

            playerHealth.TakeDamage(
                damage,
                hitDirection
            );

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