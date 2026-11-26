using System.Collections;
using UnityEngine;

public class EnemyHealth : MonoBehaviour
{
    [Header("체력")]
    public int maxHealth = 3;

    [Header("드롭")]
    public GameObject coinPrefab;

    [Header("처치 이펙트")]
    public GameObject deathEffectPrefab;

    [Header("처치 효과음")]
    public AudioClip deathSound;

    [Range(0f, 1f)]
    public float deathVolume = 0.6f;

    [Header("피격 효과")]
    public SpriteRenderer spriteRenderer;
    public Color hitColor = Color.white;
    public float hitFlashDuration = 0.1f;

    [Header("넉백 설정")]
    public float knockbackSpeed = 4f;
    public float knockbackDuration = 0.12f;

    private int currentHealth;
    private bool isDead = false;
    private RoomManager roomManager;

    private Color originalColor;
    private Coroutine hitFlashCoroutine;

    private Rigidbody2D rb;
    private Vector2 knockbackDirection;
    private float knockbackTimer;

    public bool IsKnockedBack
    {
        get { return knockbackTimer > 0f; }
    }

    void Awake()
    {
        currentHealth = maxHealth;

        if (spriteRenderer == null)
            spriteRenderer = GetComponent<SpriteRenderer>();

        if (spriteRenderer != null)
            originalColor = spriteRenderer.color;

        rb = GetComponent<Rigidbody2D>();
    }

    void FixedUpdate()
    {
        if (knockbackTimer <= 0f)
            return;

        knockbackTimer -= Time.fixedDeltaTime;

        if (rb != null)
        {
            rb.linearVelocity =
                knockbackDirection * knockbackSpeed;
        }

        if (knockbackTimer <= 0f)
        {
            knockbackTimer = 0f;

            if (rb != null)
                rb.linearVelocity = Vector2.zero;
        }
    }

    public void SetRoomManager(RoomManager manager)
    {
        roomManager = manager;
    }

    public void TakeDamage(int damage)
    {
        TakeDamage(damage, Vector2.zero);
    }

    public void TakeDamage(
        int damage,
        Vector2 hitDirection
    )
    {
        if (isDead || damage <= 0)
            return;

        currentHealth -= damage;
        currentHealth = Mathf.Max(currentHealth, 0);

        if (currentHealth <= 0)
        {
            Die();
            return;
        }

        if (hitDirection.sqrMagnitude > 0.001f)
        {
            knockbackDirection = hitDirection.normalized;
            knockbackTimer = knockbackDuration;
        }

        if (spriteRenderer != null)
        {
            if (hitFlashCoroutine != null)
                StopCoroutine(hitFlashCoroutine);

            hitFlashCoroutine = StartCoroutine(HitFlash());
        }
    }

    IEnumerator HitFlash()
    {
        spriteRenderer.color = hitColor;

        yield return new WaitForSeconds(hitFlashDuration);

        spriteRenderer.color = originalColor;
        hitFlashCoroutine = null;
    }

    void Die()
    {
        if (isDead)
            return;

        isDead = true;

        if (deathEffectPrefab != null)
        {
            GameObject effect = Instantiate(
                deathEffectPrefab,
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

        if (deathSound != null)
        {
            AudioSource.PlayClipAtPoint(
                deathSound,
                transform.position,
                deathVolume
            );
        }

        if (coinPrefab != null)
        {
            Instantiate(
                coinPrefab,
                transform.position,
                Quaternion.identity
            );
        }

        if (roomManager != null)
            roomManager.OnEnemyDead();

        Destroy(gameObject);
    }
}