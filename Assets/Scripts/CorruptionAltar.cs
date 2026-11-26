using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class CorruptionAltar : MonoBehaviour
{
    [Header("상호작용 설정")]
    public float interactionDistance = 1.5f;
    public GameObject interactionText;

    [Header("제단 스프라이트")]
    public Sprite idleSprite;
    public Sprite activeSprite;
    public Sprite usedSprite;

    [Header("활성화 연출")]
    public float activationDuration = 1.5f;

    [Header("선택창 UI")]
    public GameObject altarChoicePanel;
    public Button acceptButton;
    public Button declineButton;

    [Header("제단 보상")]
    public int damageIncrease = 2;
    public int corruptionIncrease = 50;

    private Transform player;
    private PlayerMovement playerMovement;
    private PlayerShooting playerShooting;
    private PlayerCorruption playerCorruption;

    private SpriteRenderer spriteRenderer;

    private bool used = false;
    private bool choiceOpen = false;
    private bool activating = false;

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

            playerCorruption =
                playerObject.GetComponent<PlayerCorruption>();
        }

        ChangeSprite(idleSprite);

        if (interactionText != null)
            interactionText.SetActive(false);

        if (altarChoicePanel != null)
            altarChoicePanel.SetActive(false);

        if (acceptButton != null)
            acceptButton.onClick.AddListener(AcceptPower);

        if (declineButton != null)
            declineButton.onClick.AddListener(DeclinePower);
    }

    void Update()
    {
        if (used || choiceOpen || activating || player == null)
            return;

        float distance = Vector2.Distance(
            transform.position,
            player.position
        );

        bool canInteract =
            distance <= interactionDistance;

        if (interactionText != null)
            interactionText.SetActive(canInteract);

        if (canInteract &&
            Keyboard.current != null &&
            Keyboard.current.eKey.wasPressedThisFrame)
        {
            StartCoroutine(ActivateAltar());
        }
    }

    IEnumerator ActivateAltar()
    {
        if (used || choiceOpen || activating ||
            altarChoicePanel == null)
            yield break;

        activating = true;

        if (interactionText != null)
            interactionText.SetActive(false);

        SetPlayerControl(false);

        ChangeSprite(activeSprite);

        yield return new WaitForSeconds(
            Mathf.Max(0f, activationDuration)
        );

        activating = false;
        choiceOpen = true;

        altarChoicePanel.SetActive(true);
    }

    public void AcceptPower()
    {
        if (used || !choiceOpen)
            return;

        if (playerShooting == null ||
            playerCorruption == null)
            return;

        used = true;
        choiceOpen = false;

        playerShooting.IncreaseDamage(damageIncrease);
        playerCorruption.AddCorruption(corruptionIncrease);

        CloseChoicePanel();

        ChangeSprite(usedSprite);
    }

    public void DeclinePower()
    {
        if (used || !choiceOpen)
            return;

        choiceOpen = false;

        ChangeSprite(idleSprite);

        CloseChoicePanel();
    }

    void CloseChoicePanel()
    {
        if (altarChoicePanel != null)
            altarChoicePanel.SetActive(false);

        SetPlayerControl(true);
    }

    void ChangeSprite(Sprite newSprite)
    {
        if (spriteRenderer == null || newSprite == null)
            return;

        spriteRenderer.sprite = newSprite;
        spriteRenderer.color = Color.white;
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
        if (acceptButton != null)
            acceptButton.onClick.RemoveListener(AcceptPower);

        if (declineButton != null)
            declineButton.onClick.RemoveListener(DeclinePower);
    }
}