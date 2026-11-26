using UnityEngine;
using UnityEngine.InputSystem;

public class ShopHealItem : MonoBehaviour
{
    [Header("상점 설정")]
    public int price = 2;

    [Header("회복 설정")]
    public int healAmount = 2;

    [Header("상호작용 UI")]
    public GameObject interactionText;

    private PlayerCoin playerCoin;
    private PlayerHealth playerHealth;

    private bool playerInRange = false;
    private bool purchased = false;

    void Start()
    {
        if (interactionText != null)
            interactionText.SetActive(false);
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
        playerHealth = collision.GetComponent<PlayerHealth>();

        if (playerCoin == null || playerHealth == null)
            return;

        playerInRange = true;

        if (interactionText != null)
            interactionText.SetActive(true);
    }

    void OnTriggerExit2D(Collider2D collision)
    {
        if (!collision.CompareTag("Player"))
            return;

        playerInRange = false;
        playerCoin = null;
        playerHealth = null;

        if (interactionText != null)
            interactionText.SetActive(false);
    }

    void Purchase()
    {
        if (playerHealth.IsFullHealth())
        {
            Debug.Log("체력이 가득 차 있어 구매할 수 없습니다.");
            return;
        }

        if (!playerCoin.SpendCoin(price))
        {
            Debug.Log("코인이 부족합니다!");
            return;
        }

        purchased = true;

        playerHealth.Heal(healAmount);

        Debug.Log("회복 아이템 구매 성공!");

        Destroy(gameObject);
    }
}