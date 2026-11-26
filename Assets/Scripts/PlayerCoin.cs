using UnityEngine;
using TMPro;

public class PlayerCoin : MonoBehaviour
{
    [Header("코인 설정")]
    public int currentCoin = 0;

    [Header("UI")]
    public TextMeshProUGUI coinText;

    void Start()
    {
        UpdateCoinUI();
    }

    public void AddCoin(int amount)
    {
        currentCoin += amount;

        UpdateCoinUI();

        Debug.Log("현재 코인 : " + currentCoin);
    }

    public bool SpendCoin(int amount)
    {
        if (currentCoin < amount)
        {
            Debug.Log("코인이 부족합니다.");
            return false;
        }

        currentCoin -= amount;

        UpdateCoinUI();

        return true;
    }

    void UpdateCoinUI()
    {
        if (coinText != null)
        {
            // 코인 숫자만 표시
            coinText.text = currentCoin.ToString();
        }
    }
}