using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using TMPro;

public class ShopMerchantInteraction : MonoBehaviour
{
    [Header("상호작용 설정")]
    public float interactionDistance = 1.5f;

    [Header("상점 UI")]
    public GameObject shopCanvas;
    public Button closeShopButton;
    public TextMeshProUGUI shopCoinText;
    public TextMeshProUGUI shopMessageText;

    [Header("심연의 탄환")]
    public Button buyDamageButton;
    public GameObject damageDisabledOverlay;
    public int damagePrice = 12;
    public int damageIncrease = 1;

    [Header("망가진 태엽")]
    public Button buyFireRateButton;
    public GameObject fireRateDisabledOverlay;
    public int fireRatePrice = 10;
    public float fireRateIncrease = 0.1f;

    [Header("정화의 파편")]
    public Button buyPurifyButton;
    public GameObject purifyDisabledOverlay;
    public int purifyPrice = 8;
    public int corruptionReduction = 20;

    [Header("붉은 생명의 약")]
    public Button buyHealButton;
    public GameObject healDisabledOverlay;
    public int healPrice = 4;
    public int healAmount = 2;

    private Transform player;
    private PlayerMovement playerMovement;
    private PlayerShooting playerShooting;
    private PlayerCoin playerCoin;
    private PlayerCorruption playerCorruption;
    private PlayerHealth playerHealth;

    private bool isShopOpen = false;

    private bool damagePurchased = false;
    private bool fireRatePurchased = false;
    private bool purifyPurchased = false;
    private bool healPurchased = false;

    void Start()
    {
        GameObject playerObject =
            GameObject.FindGameObjectWithTag("Player");

        if (playerObject != null)
        {
            player = playerObject.transform;
            playerMovement = playerObject.GetComponent<PlayerMovement>();
            playerShooting = playerObject.GetComponent<PlayerShooting>();
            playerCoin = playerObject.GetComponent<PlayerCoin>();
            playerCorruption = playerObject.GetComponent<PlayerCorruption>();
            playerHealth = playerObject.GetComponent<PlayerHealth>();
        }

        if (shopCanvas != null)
            shopCanvas.SetActive(false);

        if (closeShopButton != null)
            closeShopButton.onClick.AddListener(CloseShop);

        if (buyDamageButton != null)
            buyDamageButton.onClick.AddListener(BuyDamage);

        if (buyFireRateButton != null)
            buyFireRateButton.onClick.AddListener(BuyFireRate);

        if (buyPurifyButton != null)
            buyPurifyButton.onClick.AddListener(BuyPurify);

        if (buyHealButton != null)
            buyHealButton.onClick.AddListener(BuyHeal);

        ClearMessage();
        UpdatePurchaseButtons();
    }

    void Update()
    {
        if (player == null)
            return;

        if (isShopOpen)
        {
            UpdateShopCoinUI();
            UpdatePurchaseButtons();
            return;
        }

        float distance = Vector2.Distance(
            transform.position,
            player.position
        );

        if (distance <= interactionDistance &&
            Keyboard.current != null &&
            Keyboard.current.eKey.wasPressedThisFrame)
        {
            OpenShop();
        }
    }

    public void OpenShop()
    {
        if (isShopOpen || shopCanvas == null)
            return;

        isShopOpen = true;

        ClearMessage();
        UpdateShopCoinUI();
        UpdatePurchaseButtons();
        SetPlayerControl(false);

        shopCanvas.SetActive(true);
    }

    public void CloseShop()
    {
        if (!isShopOpen)
            return;

        isShopOpen = false;

        if (shopCanvas != null)
            shopCanvas.SetActive(false);

        ClearMessage();
        SetPlayerControl(true);
    }

    public void BuyDamage()
    {
        if (!isShopOpen || damagePurchased)
            return;

        if (playerCoin == null || playerShooting == null)
            return;

        if (!playerCoin.SpendCoin(damagePrice))
        {
            ShowMessage("코인이 부족합니다.");
            return;
        }

        playerShooting.IncreaseDamage(damageIncrease);
        damagePurchased = true;

        UpdateShopCoinUI();
        UpdatePurchaseButtons();
        ShowMessage("심연의 탄환 구매 완료! 공격력 +1");
    }

    public void BuyFireRate()
    {
        if (!isShopOpen || fireRatePurchased)
            return;

        if (playerCoin == null || playerShooting == null)
            return;

        if (!playerCoin.SpendCoin(fireRatePrice))
        {
            ShowMessage("코인이 부족합니다.");
            return;
        }

        playerShooting.IncreaseFireRate(fireRateIncrease);
        fireRatePurchased = true;

        UpdateShopCoinUI();
        UpdatePurchaseButtons();
        ShowMessage("망가진 태엽 구매 완료! 공격속도 증가");
    }

    public void BuyPurify()
    {
        if (!isShopOpen || purifyPurchased)
            return;

        if (playerCoin == null || playerCorruption == null)
            return;

        if (playerCorruption.GetCorruption() <= 0)
        {
            ShowMessage("정화할 오염이 없습니다.");
            return;
        }

        if (!playerCoin.SpendCoin(purifyPrice))
        {
            ShowMessage("코인이 부족합니다.");
            return;
        }

        playerCorruption.ReduceCorruption(corruptionReduction);
        purifyPurchased = true;

        UpdateShopCoinUI();
        UpdatePurchaseButtons();
        ShowMessage("정화의 파편 구매 완료! 오염 감소");
    }

    public void BuyHeal()
    {
        if (!isShopOpen || healPurchased)
            return;

        if (playerCoin == null || playerHealth == null)
            return;

        if (playerHealth.IsFullHealth())
        {
            ShowMessage("체력이 가득 찼습니다.");
            return;
        }

        if (!playerCoin.SpendCoin(healPrice))
        {
            ShowMessage("코인이 부족합니다.");
            return;
        }

        playerHealth.Heal(healAmount);
        healPurchased = true;

        UpdateShopCoinUI();
        UpdatePurchaseButtons();
        ShowMessage("붉은 생명의 약 구매 완료! HP 회복");
    }

    // 구매 가능 여부에 따라 버튼과 어두운 이미지 변경
    void UpdatePurchaseButtons()
    {
        if (playerCoin == null)
            return;

        int coins = playerCoin.currentCoin;

        bool canBuyDamage =
            !damagePurchased &&
            coins >= damagePrice &&
            playerShooting != null;

        bool canBuyFireRate =
            !fireRatePurchased &&
            coins >= fireRatePrice &&
            playerShooting != null;

        bool canBuyPurify =
            !purifyPurchased &&
            coins >= purifyPrice &&
            playerCorruption != null &&
            playerCorruption.GetCorruption() > 0;

        bool canBuyHeal =
            !healPurchased &&
            coins >= healPrice &&
            playerHealth != null &&
            !playerHealth.IsFullHealth();

        SetButtonState(
            buyDamageButton,
            damageDisabledOverlay,
            canBuyDamage
        );

        SetButtonState(
            buyFireRateButton,
            fireRateDisabledOverlay,
            canBuyFireRate
        );

        SetButtonState(
            buyPurifyButton,
            purifyDisabledOverlay,
            canBuyPurify
        );

        SetButtonState(
            buyHealButton,
            healDisabledOverlay,
            canBuyHeal
        );
    }

    void SetButtonState(
        Button button,
        GameObject overlay,
        bool canBuy
    )
    {
        if (button != null)
            button.interactable = canBuy;

        if (overlay != null)
            overlay.SetActive(!canBuy);
    }

    void UpdateShopCoinUI()
    {
        if (shopCoinText != null && playerCoin != null)
        {
            shopCoinText.text =
                "COIN : " + playerCoin.currentCoin;
        }
    }

    void ShowMessage(string message)
    {
        if (shopMessageText != null)
            shopMessageText.text = message;

        Debug.Log(message);
    }

    void ClearMessage()
    {
        if (shopMessageText != null)
            shopMessageText.text = "";
    }

    void SetPlayerControl(bool enabled)
    {
        if (playerMovement != null)
            playerMovement.SetMovementEnabled(enabled);

        if (playerShooting != null)
            playerShooting.SetShootingEnabled(enabled);
    }

    void OnDestroy()
    {
        if (closeShopButton != null)
            closeShopButton.onClick.RemoveListener(CloseShop);

        if (buyDamageButton != null)
            buyDamageButton.onClick.RemoveListener(BuyDamage);

        if (buyFireRateButton != null)
            buyFireRateButton.onClick.RemoveListener(BuyFireRate);

        if (buyPurifyButton != null)
            buyPurifyButton.onClick.RemoveListener(BuyPurify);

        if (buyHealButton != null)
            buyHealButton.onClick.RemoveListener(BuyHeal);
    }
}