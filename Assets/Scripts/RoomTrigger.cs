using UnityEngine;

public class RoomTrigger : MonoBehaviour
{
    [Header("연결할 방")]
    public RoomManager roomManager;

    private bool activated = false;

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (activated)
            return;

        if (!collision.CompareTag("Player"))
            return;

        if (roomManager == null)
        {
            Debug.LogError(
                gameObject.name +
                "에 RoomManager가 연결되지 않았습니다."
            );

            return;
        }

        activated = true;

        roomManager.ActivateRoom();

        Debug.Log(
            roomManager.gameObject.name +
            " 입장!"
        );
    }
}