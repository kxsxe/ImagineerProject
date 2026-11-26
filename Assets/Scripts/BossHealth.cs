using System.Collections;
using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class BossHealth : MonoBehaviour
{
    [Header("보스 체력")]
    public int maxHealth = 70;

    [Header("보스 UI")]
    public TextMeshProUGUI bossHPText;
    public Image bossHPFill;

    [Header("보스 방 관리")]
    public BossRoomManager bossRoomManager;

    [Header("2페이즈 설정")]
    public float phase2HealthRatio = 0.5f;
    public float phase2FlashDuration = 1f;
    public float phase2FlashInterval = 0.1f;

    [Header("보스 피격 효과음")]
    public AudioClip bossHitSound;

    [Range(0f, 1f)]
    public float bossHitVolume = 0.5f;

    [Header("보스 피격 효과")]
    public Color hitColor = Color.white;
    public float hitFlashDuration = 0.1f;

    [Header("강력한 공격 경고")]
    public Color warningColor = Color.yellow;
    public float warningFlashInterval = 0.1f;

    [Header("보스 사망 연출")]
    public float deathDuration = 1.5f;
    public float deathFlashInterval = 0.1f;

    private int currentHealth;

    private bool isDead = false;
    private bool phase2Started = false;

    private BossAttack bossAttack;
    private BossMovement bossMovement;

    private SpriteRenderer spriteRenderer;
    private Rigidbody2D rb;
    private Animator animator;

    private Color originalColor;
    private Vector3 originalScale;

    private float hitFlashTimer = 0f;
    private float phase2FlashTimer = 0f;

    private bool warningActive = false;
    private float warningTimer = 0f;

    void Awake()
    {
        currentHealth = maxHealth;

        bossAttack = GetComponent<BossAttack>();
        bossMovement = GetComponent<BossMovement>();

        spriteRenderer = GetComponent<SpriteRenderer>();
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();

        if (spriteRenderer != null)
            originalColor = spriteRenderer.color;

        originalScale = transform.localScale;
    }

    void Start()
    {
        UpdateHPUI();
    }

    void Update()
    {
        if (isDead)
            return;

        if (hitFlashTimer > 0f)
            hitFlashTimer -= Time.deltaTime;

        if (phase2FlashTimer > 0f)
            phase2FlashTimer -= Time.deltaTime;

        if (warningActive)
            warningTimer += Time.deltaTime;

        UpdateBossColor();
    }

    void UpdateBossColor()
    {
        if (spriteRenderer == null)
            return;

        Color baseColor = phase2Started
            ? Color.red
            : originalColor;

        if (phase2FlashTimer > 0f)
        {
            float interval =
                Mathf.Max(0.01f, phase2FlashInterval);

            int flashIndex =
                Mathf.FloorToInt(
                    phase2FlashTimer / interval
                );

            spriteRenderer.color =
                flashIndex % 2 == 0
                ? hitColor
                : Color.red;

            return;
        }

        if (hitFlashTimer > 0f)
        {
            spriteRenderer.color = hitColor;
            return;
        }

        if (warningActive)
        {
            float interval =
                Mathf.Max(0.01f, warningFlashInterval);

            int flashIndex =
                Mathf.FloorToInt(
                    warningTimer / interval
                );

            spriteRenderer.color =
                flashIndex % 2 == 0
                ? warningColor
                : baseColor;

            return;
        }

        spriteRenderer.color = baseColor;
    }

    // 기존 호출과의 호환성 유지
    public void StartSummoning()
    {
    }

    public void TakeDamage(int damage)
    {
        if (isDead || damage <= 0)
            return;

        currentHealth -= damage;
        currentHealth = Mathf.Max(currentHealth, 0);

        UpdateHPUI();

        if (bossHitSound != null)
        {
            AudioSource.PlayClipAtPoint(
                bossHitSound,
                transform.position,
                bossHitVolume
            );
        }

        if (currentHealth <= 0)
        {
            Die();
            return;
        }

        if (animator != null &&
            animator.isActiveAndEnabled)
        {
            animator.SetTrigger("Hurt");
        }

        if (!phase2Started &&
            currentHealth <= maxHealth * phase2HealthRatio)
        {
            EnterPhase2();
        }
        else
        {
            hitFlashTimer = hitFlashDuration;
        }
    }

    void EnterPhase2()
    {
        phase2Started = true;
        phase2FlashTimer = phase2FlashDuration;

        if (bossAttack != null)
            bossAttack.EnterPhase2();

        if (bossMovement != null)
            bossMovement.EnterPhase2();
    }

    public void StartAttackWarning()
    {
        if (isDead)
            return;

        warningActive = true;
        warningTimer = 0f;

        if (animator != null &&
            animator.isActiveAndEnabled)
        {
            animator.SetBool("IsWarning", true);
        }
    }

    public void StopAttackWarning()
    {
        warningActive = false;
        warningTimer = 0f;

        if (animator != null &&
            animator.isActiveAndEnabled)
        {
            animator.SetBool("IsWarning", false);
        }

        if (!isDead)
            UpdateBossColor();
    }

    void UpdateHPUI()
    {
        // 보스 체력에 따라 붉은 게이지 감소
        if (bossHPFill != null)
        {
            bossHPFill.fillAmount =
                Mathf.Clamp01(
                    (float)currentHealth /
                    Mathf.Max(1, maxHealth)
                );
        }

        if (bossHPText != null)
        {
            bossHPText.text =
                "THE BLIND KING : " +
                currentHealth +
                " / " +
                maxHealth;
        }
    }

    void Die()
    {
        if (isDead)
            return;

        isDead = true;
        warningActive = false;

        if (animator != null &&
            animator.isActiveAndEnabled)
        {
            animator.ResetTrigger("Hurt");
            animator.ResetTrigger("Attack");

            animator.SetBool("IsWarning", false);
            animator.SetBool("IsDead", true);
        }

        if (bossAttack != null)
            bossAttack.StopAttack();

        if (bossMovement != null)
            bossMovement.StopOnDeath();

        if (rb != null)
            rb.linearVelocity = Vector2.zero;

        Collider2D[] colliders =
            GetComponents<Collider2D>();

        foreach (Collider2D col in colliders)
            col.enabled = false;

        StartCoroutine(DeathRoutine());
    }

    IEnumerator DeathRoutine()
    {
        float elapsed = 0f;

        float duration =
            Mathf.Max(0.01f, deathDuration);

        float interval =
            Mathf.Max(0.01f, deathFlashInterval);

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;

            float progress =
                Mathf.Clamp01(elapsed / duration);

            transform.localScale = Vector3.Lerp(
                originalScale,
                Vector3.zero,
                progress
            );

            if (spriteRenderer != null)
            {
                int flashIndex =
                    Mathf.FloorToInt(
                        elapsed / interval
                    );

                spriteRenderer.color =
                    flashIndex % 2 == 0
                    ? Color.white
                    : Color.red;
            }

            yield return null;
        }

        if (bossRoomManager != null)
            bossRoomManager.OnBossDefeated();

        Destroy(gameObject);
    }
}