
using UnityEngine;

public class BossRoomTrigger : MonoBehaviour
{
    [Header("보스 방 설정")]
    public BossRoomManager bossRoomManager;

    private bool activated = false;

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (activated)
            return;

        if (!collision.CompareTag("Player"))
            return;

        if (bossRoomManager == null)
        {
            Debug.LogError("BossRoomManager가 연결되지 않았습니다.");
            return;
        }

        activated = true;

        bossRoomManager.StartBossBattle();
    }
}
