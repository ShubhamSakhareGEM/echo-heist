using UnityEngine;
using UnityEngine.SceneManagement;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    [Header("Audio Sources")]
    [SerializeField] private AudioSource musicSource;
    [SerializeField] private AudioSource sfxSource;
    [SerializeField] private AudioSource alarmSource;

    [Header("Music")]
    [SerializeField] private AudioClip mainMenuMusic;
    [SerializeField] private AudioClip gameplayMusic;

    [Header("UI")]
    [SerializeField] private AudioClip buttonClickSFX;
    [SerializeField] private AudioClip backButtonSFX;

    [Header("Gameplay")]
    [SerializeField] private AudioClip artifactCollectSFX;
    [SerializeField] private AudioClip artifactSirenSFX;
    [SerializeField] private AudioClip wallCollideSFX;

    [Header("Guard")]
    [SerializeField] private AudioClip guardDetectSFX;
    [SerializeField] private AudioClip guardSearchSFX;
    [SerializeField] private AudioClip sharedAlertSFX;

    [Header("Game Result")]
    [SerializeField] private AudioClip levelCompleteSFX;
    [SerializeField] private AudioClip missionCompleteSFX;
    [SerializeField] private AudioClip missionFailedSFX;
    [SerializeField] private AudioClip exitExtractionSFX;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        DontDestroyOnLoad(gameObject);

        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void Start()
    {
        PlayMusicForCurrentScene();
    }

    private void OnDestroy()
    {
        if (Instance == this)
        {
            SceneManager.sceneLoaded -= OnSceneLoaded;
        }
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        StopArtifactSiren();

        if (scene.name == "MainMenu")
        {
            PlayMainMenuMusic();
        }
        else if (
            scene.name == "Level1" ||
            scene.name == "Level2" ||
            scene.name == "Level3")
        {
            PlayGameplayMusic();
        }
    }

    private void PlayMusicForCurrentScene()
    {
        string sceneName = SceneManager.GetActiveScene().name;

        if (sceneName == "MainMenu")
        {
            PlayMainMenuMusic();
        }
        else
        {
            PlayGameplayMusic();
        }
    }

    public void PlayMainMenuMusic()
    {
        PlayMusic(mainMenuMusic);
    }

    public void PlayGameplayMusic()
    {
        PlayMusic(gameplayMusic);
    }

    private void PlayMusic(AudioClip clip)
    {
        if (clip == null || musicSource == null)
            return;

        if (musicSource.clip == clip && musicSource.isPlaying)
            return;

        musicSource.Stop();

        musicSource.clip = clip;
        musicSource.loop = true;

        musicSource.Play();
    }

    public void PlayButtonClick()
    {
        PlaySFX(buttonClickSFX);
    }

    public void PlayBackButton()
    {
        PlaySFX(backButtonSFX);
    }

    public void PlayArtifactCollect()
    {
        PlaySFX(artifactCollectSFX);
    }

    public void StartArtifactSiren()
    {
        if (alarmSource == null || artifactSirenSFX == null)
            return;

        if (alarmSource.isPlaying)
            return;

        alarmSource.clip = artifactSirenSFX;
        alarmSource.loop = true;
        alarmSource.Play();
    }

    public void StopArtifactSiren()
    {
        if (alarmSource == null)
            return;

        alarmSource.Stop();
    }

    public void PlayWallCollide()
    {
        PlaySFX(wallCollideSFX);
    }

    public void PlayGuardDetect()
    {
        PlaySFX(guardDetectSFX);
    }

    public void PlayGuardSearch()
    {
        PlaySFX(guardSearchSFX);
    }

    public void PlaySharedAlert()
    {
        PlaySFX(sharedAlertSFX);
    }

    public void PlayLevelComplete()
    {
        PlaySFX(levelCompleteSFX);
    }

    public void PlayMissionComplete()
    {
        PlaySFX(missionCompleteSFX);
    }

    public void PlayMissionFailed()
    {
        PlaySFX(missionFailedSFX);
    }

    public void PlayExitExtraction()
    {
        PlaySFX(exitExtractionSFX);
    }

    private void PlaySFX(AudioClip clip)
    {
        if (clip != null && sfxSource != null)
        {
            sfxSource.PlayOneShot(clip);
        }
    }
}