using UnityEngine;

public class Coin : MonoBehaviour
{
    [Header("코인 설정")]
    public int value = 1;

    [Header("코인 획득 효과음")]
    public AudioClip pickupSound;

    [Range(0f, 1f)]
    public float pickupVolume = 0.5f;

    private bool isCollected = false;

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (isCollected)
            return;

        if (!collision.CompareTag("Player"))
            return;

        PlayerCoin playerCoin =
            collision.GetComponent<PlayerCoin>();

        if (playerCoin == null)
            return;

        isCollected = true;

        // 코인 획득
        playerCoin.AddCoin(value);

        // 코인 획득 효과음
        if (pickupSound != null)
        {
            AudioSource.PlayClipAtPoint(
                pickupSound,
                transform.position,
                pickupVolume
            );
        }

        // 코인 삭제
        Destroy(gameObject);
    }
}