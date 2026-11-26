using UnityEngine;

public class Door : MonoBehaviour
{
    [Header("문 설정")]
    public bool startOpen = false;

    [Header("문 상태")]
    public bool isOpen = false;

    [Header("문 이미지")]
    public Sprite closedDoorSprite;
    public Sprite openDoorSprite;

    [Header("이동 설정")]
    public Transform targetPoint;

    [Header("도착할 방 BGM")]
    public RoomBGMType destinationBGM =
        RoomBGMType.Combat;

    private BoxCollider2D doorCollider;
    private SpriteRenderer spriteRenderer;

    void Awake()
    {
        doorCollider = GetComponent<BoxCollider2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    void Start()
    {
        if (startOpen)
        {
            OpenDoor();
        }
        else
        {
            CloseDoor();
        }
    }

    public void OpenDoor()
    {
        isOpen = true;

        if (doorCollider != null)
        {
            doorCollider.enabled = true;
            doorCollider.isTrigger = true;
        }

        if (spriteRenderer != null &&
            openDoorSprite != null)
        {
            spriteRenderer.sprite = openDoorSprite;
        }
    }

    public void CloseDoor()
    {
        isOpen = false;

        if (doorCollider != null)
        {
            doorCollider.enabled = true;
            doorCollider.isTrigger = false;
        }

        if (spriteRenderer != null &&
            closedDoorSprite != null)
        {
            spriteRenderer.sprite = closedDoorSprite;
        }
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (!isOpen)
            return;

        if (!collision.CompareTag("Player"))
            return;

        if (targetPoint == null)
        {
            Debug.LogWarning(
                gameObject.name +
                ": Target Point가 연결되지 않았습니다."
            );
            return;
        }

        collision.transform.position =
            targetPoint.position;

        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayRoomBGM(
                destinationBGM
            );
        }
    }
}