using System.Collections;
using UnityEngine;

public class BossMovement : MonoBehaviour
{
    [Header("이동 설정")]
    public float moveSpeed = 2.5f;
    public float phase2MoveSpeed = 3.5f;
    public float moveInterval = 3f;

    [Header("이동 지점")]
    public Transform[] movePoints;

    [Header("플레이어 바라보기")]
    public Transform player;

    private Rigidbody2D rb;
    private Animator animator;
    private SpriteRenderer spriteRenderer;
    private Coroutine moveCoroutine;

    private bool battleActive = false;
    private bool isDead = false;
    private bool isMoving = false;

    private int lastPointIndex = -1;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    void Update()
    {
        if (!battleActive || isDead)
            return;

        // 이동하지 않을 때만 플레이어 바라보기
        if (!isMoving)
        {
            UpdateFacingPlayer();
        }
    }

    void UpdateFacingPlayer()
    {
        if (player == null || spriteRenderer == null)
            return;

        float differenceX =
            player.position.x - transform.position.x;

        if (differenceX < -0.01f)
        {
            spriteRenderer.flipX = true;
        }
        else if (differenceX > 0.01f)
        {
            spriteRenderer.flipX = false;
        }
    }

    // 이동 중에는 이동 방향 바라보기
    void UpdateFacingMovement(Vector2 direction)
    {
        if (spriteRenderer == null)
            return;

        if (direction.x < -0.01f)
        {
            spriteRenderer.flipX = true;
        }
        else if (direction.x > 0.01f)
        {
            spriteRenderer.flipX = false;
        }
    }

    void SetMovingAnimation(bool moving)
    {
        isMoving = moving;

        if (animator != null)
        {
            animator.SetBool("IsMoving", moving);
        }
    }

    public void StartMovement()
    {
        if (battleActive || isDead)
            return;

        if (rb == null ||
            movePoints == null ||
            movePoints.Length == 0)
            return;

        battleActive = true;

        SetMovingAnimation(false);

        moveCoroutine = StartCoroutine(MoveRoutine());
    }

    public void StopMovement()
    {
        battleActive = false;

        if (moveCoroutine != null)
        {
            StopCoroutine(moveCoroutine);
            moveCoroutine = null;
        }

        if (rb != null)
        {
            rb.linearVelocity = Vector2.zero;
        }

        SetMovingAnimation(false);
    }

    public void EnterPhase2()
    {
        if (isDead)
            return;

        moveSpeed = phase2MoveSpeed;
    }

    public void StopOnDeath()
    {
        isDead = true;
        StopMovement();
    }

    IEnumerator MoveRoutine()
    {
        while (battleActive && !isDead)
        {
            SetMovingAnimation(false);

            // 대기 중에는 플레이어 바라보기
            yield return new WaitForSeconds(moveInterval);

            if (!battleActive || isDead)
                yield break;

            Transform targetPoint = GetRandomMovePoint();

            if (targetPoint == null)
                continue;

            while (
                battleActive &&
                !isDead &&
                Vector2.Distance(
                    rb.position,
                    targetPoint.position
                ) > 0.15f
            )
            {
                Vector2 direction =
                    ((Vector2)targetPoint.position -
                    rb.position).normalized;

                // 이동 방향으로 보스 회전
                UpdateFacingMovement(direction);

                rb.linearVelocity = direction * moveSpeed;

                SetMovingAnimation(true);

                yield return new WaitForFixedUpdate();
            }

            rb.linearVelocity = Vector2.zero;

            SetMovingAnimation(false);

            // 이동 완료 후 플레이어 바라보기
            if (battleActive && !isDead)
            {
                UpdateFacingPlayer();
            }
        }
    }

    Transform GetRandomMovePoint()
    {
        if (movePoints == null ||
            movePoints.Length == 0)
            return null;

        int index = Random.Range(
            0,
            movePoints.Length
        );

        if (movePoints.Length > 1)
        {
            while (index == lastPointIndex)
            {
                index = Random.Range(
                    0,
                    movePoints.Length
                );
            }
        }

        lastPointIndex = index;
        return movePoints[index];
    }

    void OnDisable()
    {
        StopMovement();
    }
}