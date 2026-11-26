using System.Collections;
using UnityEngine;

public enum RoomBGMType
{
    Combat,
    Shop,
    Treasure,
    Boss,
    CorruptedAltar,
    MainMenu
}

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    [Header("배경음악 6곡")]
    public AudioClip combatBGM;
    public AudioClip shopBGM;
    public AudioClip treasureBGM;
    public AudioClip bossBGM;
    public AudioClip corruptedAltarBGM;
    public AudioClip mainMenuBGM;

    [Header("음악 설정")]
    [Range(0f, 1f)]
    public float bgmVolume = 0.5f;

    [Min(0f)]
    public float fadeDuration = 1f;

    [Header("시작 화면 설정")]
    public bool playMainMenuOnStart = false;

    private AudioSource sourceA;
    private AudioSource sourceB;
    private AudioSource activeSource;

    private Coroutine fadeCoroutine;
    private AudioClip currentClip;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        sourceA = gameObject.AddComponent<AudioSource>();
        sourceB = gameObject.AddComponent<AudioSource>();

        SetupSource(sourceA);
        SetupSource(sourceB);

        activeSource = sourceA;
    }

    void Start()
    {
        if (playMainMenuOnStart)
        {
            PlayRoomBGM(RoomBGMType.MainMenu);
        }
    }

    void SetupSource(AudioSource source)
    {
        source.playOnAwake = false;
        source.loop = true;
        source.spatialBlend = 0f;
        source.volume = 0f;
    }

    public void PlayRoomBGM(RoomBGMType type)
    {
        AudioClip nextClip = GetClip(type);

        if (nextClip == null)
        {
            Debug.LogWarning(
                "AudioManager: 음악 파일이 없습니다. " + type
            );
            return;
        }

        if (currentClip == nextClip &&
            activeSource != null &&
            activeSource.isPlaying)
        {
            return;
        }

        if (fadeCoroutine != null)
        {
            StopCoroutine(fadeCoroutine);
            fadeCoroutine = null;
        }

        AudioSource nextSource =
            activeSource == sourceA ? sourceB : sourceA;

        nextSource.Stop();
        nextSource.clip = nextClip;
        nextSource.volume = 0f;
        nextSource.Play();

        currentClip = nextClip;

        if (fadeDuration <= 0f)
        {
            activeSource.Stop();
            activeSource.volume = 0f;

            nextSource.volume = bgmVolume;
            activeSource = nextSource;
        }
        else
        {
            AudioSource previousSource = activeSource;

            activeSource = nextSource;

            fadeCoroutine = StartCoroutine(
                CrossFade(previousSource, nextSource)
            );
        }
    }

    IEnumerator CrossFade(
        AudioSource previousSource,
        AudioSource nextSource)
    {
        float elapsed = 0f;
        float previousVolume = previousSource.volume;

        while (elapsed < fadeDuration)
        {
            elapsed += Time.unscaledDeltaTime;

            float t = Mathf.Clamp01(
                elapsed / fadeDuration
            );

            previousSource.volume =
                Mathf.Lerp(previousVolume, 0f, t);

            nextSource.volume =
                Mathf.Lerp(0f, bgmVolume, t);

            yield return null;
        }

        previousSource.Stop();
        previousSource.volume = 0f;

        nextSource.volume = bgmVolume;

        fadeCoroutine = null;
    }

    AudioClip GetClip(RoomBGMType type)
    {
        switch (type)
        {
            case RoomBGMType.Combat:
                return combatBGM;

            case RoomBGMType.Shop:
                return shopBGM;

            case RoomBGMType.Treasure:
                return treasureBGM;

            case RoomBGMType.Boss:
                return bossBGM;

            case RoomBGMType.CorruptedAltar:
                return corruptedAltarBGM;

            case RoomBGMType.MainMenu:
                return mainMenuBGM;

            default:
                return null;
        }
    }
}