using System.Collections;
using UnityEngine;

public class BossRoomManager : MonoBehaviour
{
    [Header("보스 설정")]
    public BossHealth boss;
    public BossAttack bossAttack;
    public BossMovement bossMovement;

    [Header("UI")]
    public GameObject bossHPUI;

    [Header("엔딩 관리")]
    public EndingManager endingManager;

    [Header("클리어 설정")]
    public float clearTextDuration = 3f;

    private bool battleStarted = false;
    private bool battleCleared = false;

    void Awake()
    {
        if (bossHPUI != null)
            bossHPUI.SetActive(false);
    }

    public void StartBossBattle()
    {
        if (battleStarted || battleCleared)
            return;

        battleStarted = true;

        if (bossHPUI != null)
            bossHPUI.SetActive(true);

        if (bossAttack != null)
            bossAttack.StartAttack();

        if (bossMovement != null)
            bossMovement.StartMovement();
    }

    public void OnBossDefeated()
    {
        if (battleCleared)
            return;

        battleCleared = true;

        if (bossAttack != null)
            bossAttack.StopAttack();

        if (bossMovement != null)
            bossMovement.StopMovement();

        if (bossHPUI != null)
            bossHPUI.SetActive(false);

        StartCoroutine(BossClearRoutine());
    }

    IEnumerator BossClearRoutine()
    {
        yield return new WaitForSeconds(
            clearTextDuration
        );

        if (endingManager != null)
        {
            endingManager.ShowEnding();
        }
        else
        {
            Debug.LogError(
                "EndingManager가 연결되지 않았습니다."
            );
        }
    }
}