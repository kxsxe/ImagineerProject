using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(AudioSource))]
public class MainMenuManager : MonoBehaviour
{
    [Header("시작 화면")]
    public GameObject mainMenuPanel;

    [Header("메뉴 효과음")]
    public AudioClip menuSound;
    [Range(0f, 1f)]
    public float menuVolume = 0.8f;

    private AudioSource audioSource;
    private bool gameStarted = false;

    void Awake()
    {
        audioSource = GetComponent<AudioSource>();
        audioSource.playOnAwake = false;
        audioSource.spatialBlend = 0f;
        audioSource.ignoreListenerPause = true;
    }

    void Start()
    {
        Time.timeScale = 0f;

        if (mainMenuPanel != null)
            mainMenuPanel.SetActive(true);
    }

    void Update()
    {
        if (gameStarted || Keyboard.current == null)
            return;

        if (Keyboard.current.enterKey.wasPressedThisFrame ||
            Keyboard.current.numpadEnterKey.wasPressedThisFrame)
        {
            StartGame();
        }
    }

    public void StartGame()
    {
        if (gameStarted)
            return;

        gameStarted = true;
        Time.timeScale = 1f;

        if (menuSound != null)
            audioSource.PlayOneShot(menuSound, menuVolume);

        if (mainMenuPanel != null)
            mainMenuPanel.SetActive(false);
    }
}