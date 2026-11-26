using System.Collections;
using UnityEngine;

public class BossAttack : MonoBehaviour
{
    [Header("총알 설정")]
    public GameObject bulletPrefab;
    public float bulletSpawnOffset = 1.2f;

    [Header("공격 간격")]
    public float fireInterval = 1.3f;
    public float phase2FireInterval = 0.9f;

    [Header("방사형 탄막 설정")]
    public int radialBulletCount = 10;

    [Header("2페이즈 공격 설정")]
    public float spreadAngle = 20f;
    public float radialRotationAngle = 15f;

    [Header("나선형 탄막 설정")]
    public int spiralBulletCount = 28;
    public float spiralFireInterval = 0.07f;
    public float spiralRotationAngle = 18f;

    [Header("나선형 공격 경고")]
    public float spiralWarningDuration = 0.8f;

    private Transform player;
    private BossHealth bossHealth;
    private Animator animator;

    private static readonly int AttackTrigger =
        Animator.StringToHash("Attack");

    private float fireTimer;

    private bool battleActive = false;
    private bool phase2Active = false;

    private int attackIndex = 0;

    private float radialAngleOffset = 0f;
    private float spiralAngleOffset = 0f;

    private Coroutine spiralCoroutine;

    void Awake()
    {
        bossHealth = GetComponent<BossHealth>();
        animator = GetComponent<Animator>();
    }

    void Start()
    {
        GameObject playerObject =
            GameObject.FindGameObjectWithTag("Player");

        if (playerObject != null)
            player = playerObject.transform;

        fireTimer = fireInterval;
    }

    void Update()
    {
        if (!battleActive || player == null)
            return;

        if (Time.timeScale == 0f)
            return;

        if (spiralCoroutine != null)
            return;

        fireTimer -= Time.deltaTime;

        if (fireTimer <= 0f)
        {
            PerformAttack();

            float currentInterval = phase2Active
                ? phase2FireInterval
                : fireInterval;

            fireTimer = Mathf.Max(
                0.1f,
                currentInterval
            );
        }
    }

    // 공격 애니메이션 실행
    void PlayAttackAnimation()
    {
        if (animator != null && animator.isActiveAndEnabled)
        {
            animator.SetTrigger(AttackTrigger);
        }
    }

    void PerformAttack()
    {
        if (!phase2Active)
        {
            PlayAttackAnimation();

            if (attackIndex % 2 == 0)
                AimedAttack();
            else
                RadialAttack();

            attackIndex++;
            return;
        }

        int pattern = attackIndex % 4;

        if (pattern == 0)
        {
            PlayAttackAnimation();
            TripleAimedAttack();
        }
        else if (pattern == 1)
        {
            PlayAttackAnimation();
            RadialAttack();
        }
        else if (pattern == 2)
        {
            PlayAttackAnimation();
            AimedAttack();
        }
        else
        {
            spiralCoroutine = StartCoroutine(
                SpiralAttackRoutine()
            );
        }

        attackIndex++;
    }

    public void StartAttack()
    {
        StopSpiralAttack();

        battleActive = true;
        attackIndex = 0;

        radialAngleOffset = 0f;
        spiralAngleOffset = 0f;

        fireTimer = phase2Active
            ? phase2FireInterval
            : fireInterval;
    }

    public void StopAttack()
    {
        battleActive = false;
        StopSpiralAttack();

        if (animator != null && animator.isActiveAndEnabled)
            animator.ResetTrigger(AttackTrigger);
    }

    public void EnterPhase2()
    {
        if (phase2Active)
            return;

        phase2Active = true;
        attackIndex = 0;

        fireTimer = Mathf.Min(
            fireTimer,
            phase2FireInterval
        );
    }

    void AimedAttack()
    {
        if (bulletPrefab == null || player == null)
            return;

        Vector2 direction =
            ((Vector2)player.position -
            (Vector2)transform.position).normalized;

        SpawnBullet(direction);
    }

    void TripleAimedAttack()
    {
        if (bulletPrefab == null || player == null)
            return;

        Vector2 direction =
            ((Vector2)player.position -
            (Vector2)transform.position).normalized;

        SpawnBullet(
            RotateDirection(direction, -spreadAngle)
        );

        SpawnBullet(direction);

        SpawnBullet(
            RotateDirection(direction, spreadAngle)
        );
    }

    void RadialAttack()
    {
        if (bulletPrefab == null || radialBulletCount <= 0)
            return;

        float angleStep =
            360f / radialBulletCount;

        for (int i = 0; i < radialBulletCount; i++)
        {
            float angle =
                (i * angleStep + radialAngleOffset)
                * Mathf.Deg2Rad;

            Vector2 direction = new Vector2(
                Mathf.Cos(angle),
                Mathf.Sin(angle)
            );

            SpawnBullet(direction);
        }

        if (phase2Active)
            radialAngleOffset += radialRotationAngle;
    }

    IEnumerator SpiralAttackRoutine()
    {
        if (bossHealth != null)
            bossHealth.StartAttackWarning();

        yield return new WaitForSeconds(
            Mathf.Max(0f, spiralWarningDuration)
        );

        if (bossHealth != null)
            bossHealth.StopAttackWarning();

        if (!battleActive ||
            bulletPrefab == null ||
            spiralBulletCount <= 0)
        {
            spiralCoroutine = null;
            yield break;
        }

        // 경고 후 나선형 공격 애니메이션
        PlayAttackAnimation();

        float angle = spiralAngleOffset;

        for (int i = 0; i < spiralBulletCount; i++)
        {
            if (!battleActive)
                break;

            float radians =
                angle * Mathf.Deg2Rad;

            Vector2 direction = new Vector2(
                Mathf.Cos(radians),
                Mathf.Sin(radians)
            );

            SpawnBullet(direction);

            angle += spiralRotationAngle;

            yield return new WaitForSeconds(
                Mathf.Max(0.01f, spiralFireInterval)
            );
        }

        spiralAngleOffset = angle % 360f;
        spiralCoroutine = null;
    }

    void StopSpiralAttack()
    {
        if (spiralCoroutine != null)
        {
            StopCoroutine(spiralCoroutine);
            spiralCoroutine = null;
        }

        if (bossHealth != null)
            bossHealth.StopAttackWarning();
    }

    Vector2 RotateDirection(
        Vector2 direction,
        float angle
    )
    {
        float radians =
            angle * Mathf.Deg2Rad;

        float cos = Mathf.Cos(radians);
        float sin = Mathf.Sin(radians);

        return new Vector2(
            direction.x * cos - direction.y * sin,
            direction.x * sin + direction.y * cos
        ).normalized;
    }

    void SpawnBullet(Vector2 direction)
    {
        if (bulletPrefab == null)
            return;

        Vector2 spawnPosition =
            (Vector2)transform.position +
            direction * bulletSpawnOffset;

        GameObject bulletObject = Instantiate(
            bulletPrefab,
            spawnPosition,
            Quaternion.identity
        );

        EnemyBullet bullet =
            bulletObject.GetComponent<EnemyBullet>();

        if (bullet != null)
            bullet.SetDirection(direction);
    }

    void OnDisable()
    {
        battleActive = false;
        StopSpiralAttack();
    }
}