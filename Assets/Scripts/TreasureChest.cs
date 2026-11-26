using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class TreasureChest : MonoBehaviour
{
    [Header("상호작용 설정")]
    public float interactionDistance = 1.5f;

    [Header("상자 이미지")]
    public Sprite closedSprite;
    public Sprite openedSprite;

    [Header("상호작용 안내")]
    public GameObject interactionPrompt;

    [Header("보상 선택 UI")]
    public GameObject treasureRewardPanel;
    public Button purifiedButton;
    public Button forbiddenButton;

    [Header("코인 보상")]
    public int coinRewardAmount = 10;

    [Header("금지된 힘 보상")]
    public int damageIncrease = 1;
    public int corruptionIncrease = 20;

    private Transform player;
    private PlayerMovement playerMovement;
    private PlayerShooting playerShooting;
    private PlayerCoin playerCoin;
    private PlayerCorruption playerCorruption;

    private SpriteRenderer spriteRenderer;

    private bool isOpened = false;
    private bool isChoosingReward = false;
    private bool rewardClaimed = false;

    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();

        GameObject playerObject =
            GameObject.FindGameObjectWithTag("Player");

        if (playerObject != null)
        {
            player = playerObject.transform;

            playerMovement =
                playerObject.GetComponent<PlayerMovement>();

            playerShooting =
                playerObject.GetComponent<PlayerShooting>();

            playerCoin =
                playerObject.GetComponent<PlayerCoin>();

            playerCorruption =
                playerObject.GetComponent<PlayerCorruption>();
        }

        if (spriteRenderer != null && closedSprite != null)
        {
            spriteRenderer.sprite = closedSprite;
        }

        if (interactionPrompt != null)
        {
            interactionPrompt.SetActive(false);
        }

        if (treasureRewardPanel != null)
        {
            treasureRewardPanel.SetActive(false);
        }

        if (purifiedButton != null)
        {
            purifiedButton.onClick.AddListener(
                ChoosePurifiedReward
            );
        }

        if (forbiddenButton != null)
        {
            forbiddenButton.onClick.AddListener(
                ChooseForbiddenReward
            );
        }
    }

    void Update()
    {
        if (player == null || rewardClaimed)
            return;

        if (isChoosingReward)
            return;

        float distance = Vector2.Distance(
            transform.position,
            player.position
        );

        bool isNearby =
            distance <= interactionDistance;

        if (interactionPrompt != null)
        {
            interactionPrompt.SetActive(
                isNearby && !isOpened
            );
        }

        if (isNearby &&
            !isOpened &&
            Keyboard.current != null &&
            Keyboard.current.eKey.wasPressedThisFrame)
        {
            OpenChest();
        }
    }

    public void OpenChest()
    {
        if (isOpened || rewardClaimed)
            return;

        if (treasureRewardPanel == null ||
            purifiedButton == null ||
            forbiddenButton == null)
        {
            Debug.LogWarning(
                "TreasureChest: 보상 UI 연결을 확인하세요."
            );
            return;
        }

        isOpened = true;
        isChoosingReward = true;

        if (spriteRenderer != null && openedSprite != null)
        {
            spriteRenderer.sprite = openedSprite;
        }

        if (interactionPrompt != null)
        {
            interactionPrompt.SetActive(false);
        }

        SetPlayerControl(false);

        treasureRewardPanel.SetActive(true);

        Debug.Log("보물상자 열림! 보상을 선택하세요.");
    }

    // 코인 보상: 코인 +10
    public void ChoosePurifiedReward()
    {
        if (!isChoosingReward || rewardClaimed)
            return;

        if (playerCoin == null)
        {
            Debug.LogWarning(
                "TreasureChest: PlayerCoin이 없습니다."
            );
            return;
        }

        playerCoin.AddCoin(coinRewardAmount);

        Debug.Log(
            "코인 보상 획득! 코인 +" +
            coinRewardAmount
        );

        FinishReward();
    }

    // 금지된 힘: 공격력 +1, 오염도 +20
    public void ChooseForbiddenReward()
    {
        if (!isChoosingReward || rewardClaimed)
            return;

        if (playerShooting == null ||
            playerCorruption == null)
        {
            Debug.LogWarning(
                "TreasureChest: 공격 또는 오염 컴포넌트가 없습니다."
            );
            return;
        }

        playerShooting.IncreaseDamage(damageIncrease);

        playerCorruption.AddCorruption(corruptionIncrease);

        Debug.Log(
            "금지된 힘 획득! 공격력 +" +
            damageIncrease +
            ", 오염 +" +
            corruptionIncrease
        );

        FinishReward();
    }

    void FinishReward()
    {
        rewardClaimed = true;
        isChoosingReward = false;

        if (treasureRewardPanel != null)
        {
            treasureRewardPanel.SetActive(false);
        }

        if (interactionPrompt != null)
        {
            interactionPrompt.SetActive(false);
        }

        SetPlayerControl(true);
    }

    void SetPlayerControl(bool enabled)
    {
        if (playerMovement != null)
        {
            playerMovement.SetMovementEnabled(enabled);
        }

        if (playerShooting != null)
        {
            playerShooting.SetShootingEnabled(enabled);
        }
    }

    void OnDestroy()
    {
        if (purifiedButton != null)
        {
            purifiedButton.onClick.RemoveListener(
                ChoosePurifiedReward
            );
        }

        if (forbiddenButton != null)
        {
            forbiddenButton.onClick.RemoveListener(
                ChooseForbiddenReward
            );
        }
    }
}