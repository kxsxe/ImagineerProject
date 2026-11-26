using UnityEngine;
using TMPro;

public class PlayerCorruption : MonoBehaviour
{
    [Header("오염 설정")]
    public int maxCorruption = 100;
    public int currentCorruption = 0;

    [Header("UI")]
    public TextMeshProUGUI corruptionText;

    [Header("오염 단계별 색상")]
    public Color normalColor = Color.white;
    public Color warningColor = Color.yellow;
    public Color dangerColor = Color.red;

    void Start()
    {
        currentCorruption = 0;
        UpdateCorruptionUI();
    }

    public void AddCorruption(int amount)
    {
        if (amount <= 0)
            return;

        currentCorruption = Mathf.Clamp(
            currentCorruption + amount,
            0,
            maxCorruption
        );

        UpdateCorruptionUI();
    }

    public void ReduceCorruption(int amount)
    {
        if (amount <= 0)
            return;

        currentCorruption = Mathf.Clamp(
            currentCorruption - amount,
            0,
            maxCorruption
        );

        UpdateCorruptionUI();
    }

    void UpdateCorruptionUI()
    {
        if (corruptionText == null)
            return;

        // 기존 오염 단계별 색상 유지
        if (currentCorruption >= 70)
        {
            corruptionText.color = dangerColor;
        }
        else if (currentCorruption >= 40)
        {
            corruptionText.color = warningColor;
        }
        else
        {
            corruptionText.color = normalColor;
        }

        // 숫자만 표시
        corruptionText.text =
            currentCorruption + " / " + maxCorruption;
    }

    public int GetCorruption()
    {
        return currentCorruption;
    }
}