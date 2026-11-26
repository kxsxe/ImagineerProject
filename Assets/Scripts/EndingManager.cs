using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class EndingManager : MonoBehaviour
{
    [Header("플레이어 오염 시스템")]
    public PlayerCorruption playerCorruption;

    [Header("엔딩 화면")]
    public GameObject liberationEndingPanel;
    public GameObject corruptionEndingPanel;

    private bool endingStarted = false;

    void Awake()
    {
        if (liberationEndingPanel != null)
            liberationEndingPanel.SetActive(false);

        if (corruptionEndingPanel != null)
            corruptionEndingPanel.SetActive(false);
    }

    void Update()
    {
        if (!endingStarted)
            return;

        if (Keyboard.current != null &&
            Keyboard.current.rKey.wasPressedThisFrame)
        {
            RestartGame();
        }
    }

    public void ShowEnding()
    {
        if (endingStarted)
            return;

        if (playerCorruption == null)
        {
            Debug.LogError(
                "PlayerCorruption이 연결되지 않았습니다."
            );
            return;
        }

        endingStarted = true;

        int corruption =
            playerCorruption.GetCorruption();

        if (corruption < 50)
        {
            if (liberationEndingPanel != null)
                liberationEndingPanel.SetActive(true);

            Debug.Log("ENDING A : LIBERATION");
        }
        else
        {
            if (corruptionEndingPanel != null)
                corruptionEndingPanel.SetActive(true);

            Debug.Log("ENDING B : CORRUPTION");
        }

        Time.timeScale = 0f;
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;

        SceneManager.LoadScene(
            SceneManager.GetActiveScene().buildIndex
        );
    }
}