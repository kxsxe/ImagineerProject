using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class PlayerHealth : MonoBehaviour
{
    [Header("체력 설정")]
    public int maxHealth = 5;
    public int currentHealth;
    public float invincibleTime = 1f;

    [Header("피격 효과")]
    public SpriteRenderer spriteRenderer;
    public Color hitColor = Color.red;
    public float hitFlashDuration = 0.6f;
    public float hitFlashInterval = 0.1f;

    [Header("카메라 흔들림")]
    public CameraShake cameraShake;

    [Header("넉백 설정")]
    public float knockbackSpeed = 5f;
    public float knockbackDuration = 0.15f;

    [Header("UI")]
    public TextMeshProUGUI hpText;

    // 새로 추가한 체력 게이지
    public Image hpFillImage;

    public GameOverManager gameOverManager;

    private float invincibleTimer = 0f;
    private bool isDead = false;
    private Color originalColor;
    private Coroutine hitFlashCoroutine;

    private Rigidbody2D rb;
    private Vector2 knockbackDirection;
    private float knockbackTimer = 0f;

    public bool IsKnockedBack
    {
        get { return knockbackTimer > 0f; }
    }

    void Awake()
    {
        if (spriteRenderer == null)
            spriteRenderer = GetComponent<SpriteRenderer>();

        if (spriteRenderer != null)
            originalColor = spriteRenderer.color;

        if (cameraShake == null && Camera.main != null)
            cameraShake = Camera.main.GetComponent<CameraShake>();

        rb = GetComponent<Rigidbody2D>();
    }

    void Start()
    {
        currentHealth = maxHealth;
        UpdateHPUI();
    }

    void Update()
    {
        if (invincibleTimer > 0f)
            invincibleTimer -= Time.deltaTime;
    }

    void FixedUpdate()
    {
        if (isDead || knockbackTimer <= 0f)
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

    public void TakeDamage(int damage)
    {
        TakeDamage(damage, Vector2.zero);
    }

    public void TakeDamage(
        int damage,
        Vector2 hitDirection
    )
    {
        if (isDead) return;
        if (invincibleTimer > 0f) return;
        if (damage <= 0) return;

        currentHealth -= damage;
        currentHealth = Mathf.Max(currentHealth, 0);

        UpdateHPUI();

        if (cameraShake != null)
            cameraShake.Shake();

        if (currentHealth <= 0)
        {
            Die();
            return;
        }

        invincibleTimer = invincibleTime;

        if (hitDirection.sqrMagnitude > 0.001f)
        {
            knockbackDirection = hitDirection.normalized;
            knockbackTimer = knockbackDuration;
        }

        if (hitFlashCoroutine != null)
            StopCoroutine(hitFlashCoroutine);

        hitFlashCoroutine = StartCoroutine(HitFlash());
    }

    IEnumerator HitFlash()
    {
        if (spriteRenderer == null)
            yield break;

        float elapsed = 0f;

        while (elapsed < hitFlashDuration)
        {
            spriteRenderer.color = hitColor;
            yield return new WaitForSeconds(hitFlashInterval);

            spriteRenderer.color = originalColor;
            yield return new WaitForSeconds(hitFlashInterval);

            elapsed += hitFlashInterval * 2f;
        }

        spriteRenderer.color = originalColor;
        hitFlashCoroutine = null;
    }

    public void IncreaseMaxHealth(int amount)
    {
        if (isDead) return;
        if (amount <= 0) return;

        maxHealth += amount;
        currentHealth += amount;

        UpdateHPUI();
    }

    public void Heal(int amount)
    {
        if (isDead) return;
        if (amount <= 0) return;

        currentHealth = Mathf.Min(
            currentHealth + amount,
            maxHealth
        );

        UpdateHPUI();
    }

    public bool IsFullHealth()
    {
        return currentHealth >= maxHealth;
    }

    void UpdateHPUI()
    {
        // 기존 HP 텍스트 기능 유지
        if (hpText != null)
        {
            hpText.text =
                "HP : " + currentHealth + " / " + maxHealth;
        }

        // 새로 추가한 이미지 체력바
        if (hpFillImage != null)
        {
            hpFillImage.fillAmount =
                maxHealth > 0
                    ? Mathf.Clamp01((float)currentHealth / maxHealth)
                    : 0f;
        }
    }

    void Die()
    {
        if (isDead) return;

        isDead = true;
        knockbackTimer = 0f;

        if (hitFlashCoroutine != null)
        {
            StopCoroutine(hitFlashCoroutine);
            hitFlashCoroutine = null;
        }

        if (spriteRenderer != null)
            spriteRenderer.color = originalColor;

        if (gameOverManager != null)
            gameOverManager.ShowGameOver();
        else
            Debug.LogError(
                "GameOverManager가 연결되지 않았습니다."
            );

        gameObject.SetActive(false);
    }
}