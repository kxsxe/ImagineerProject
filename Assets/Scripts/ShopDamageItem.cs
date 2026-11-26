using UnityEngine;
using UnityEngine.InputSystem;

public class ShopDamageItem : MonoBehaviour
{
    [Header("상점 설정")]
    public int price = 5;

    [Header("아이템 효과")]
    public int damageIncrease = 1;

    [Header("상호작용 UI")]
    public GameObject interactionText;

    private PlayerCoin playerCoin;
    private PlayerShooting playerShooting;

    private bool playerInRange = false;
    private bool purchased = false;

    void Start()
    {
        if (interactionText != null)
        {
            interactionText.SetActive(false);
        }
    }

    void Update()
    {
        if (!playerInRange || purchased)
            return;

        if (Keyboard.current == null)
            return;

        if (Keyboard.current.eKey.wasPressedThisFrame)
        {
            Purchase();
        }
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (!collision.CompareTag("Player"))
            return;

        playerCoin = collision.GetComponent<PlayerCoin>();
        playerShooting = collision.GetComponent<PlayerShooting>();

        if (playerCoin == null || playerShooting == null)
            return;

        playerInRange = true;

        if (interactionText != null)
        {
            interactionText.SetActive(true);
        }
    }

    void OnTriggerExit2D(Collider2D collision)
    {
        if (!collision.CompareTag("Player"))
            return;

        playerInRange = false;

        if (interactionText != null)
        {
            interactionText.SetActive(false);
        }
    }

    void Purchase()
    {
        if (!playerCoin.SpendCoin(price))
        {
            Debug.Log("코인이 부족합니다!");
            return;
        }

        purchased = true;

        playerShooting.IncreaseDamage(damageIncrease);

        Debug.Log("공격력 아이템 구매 성공!");

        Destroy(gameObject);
    }
}