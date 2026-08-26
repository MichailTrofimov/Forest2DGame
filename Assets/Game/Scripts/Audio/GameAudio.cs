using UnityEngine;

using UnityEngine.SceneManagement;

public sealed class GameAudio : MonoBehaviour
{
    private static GameAudio instance;

    private AudioSource source;
    private AudioSource musicSource;
    private AudioClip uiClick;
    private AudioClip uiConfirm;
    private AudioClip jump;
    private AudioClip landing;
    private AudioClip[] footsteps;
    private AudioClip coin;
    private AudioClip hurt;
    private AudioClip death;
    private AudioClip elderTalk;
    private AudioClip menuMusic;
    private AudioClip gameMusic;
    private string currentMusicKey;

    public static GameAudio Instance
    {
        get
        {
            if (instance == null)
            {
                GameObject obj = new GameObject("GameAudio");
                DontDestroyOnLoad(obj);
                instance = obj.AddComponent<GameAudio>();
            }

            return instance;
        }
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void Bootstrap()
    {
        _ = Instance;
    }

    private void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;
        DontDestroyOnLoad(gameObject);

        if (FindAnyObjectByType<AudioListener>() == null)
            gameObject.AddComponent<AudioListener>();

        AudioListener.volume = 1f;
        AudioListener.pause = false;

        source = gameObject.AddComponent<AudioSource>();
        source.playOnAwake = false;
        source.spatialBlend = 0f;
        source.volume = 1f;
        source.ignoreListenerPause = true;

        musicSource = gameObject.AddComponent<AudioSource>();
        musicSource.playOnAwake = false;
        musicSource.loop = true;
        musicSource.spatialBlend = 0f;
        musicSource.volume = 0.22f;
        musicSource.ignoreListenerPause = true;

        uiClick = Load("ui_click");
        uiConfirm = Load("ui_confirm");
        jump = Load("jump");
        landing = Load("landing");
        footsteps = new[] { Load("footstep_1"), Load("footstep_2") };
        coin = Load("coin");
        hurt = Load("hurt");
        death = Load("death");
        elderTalk = Load("elder_talk");
        menuMusic = LoadMusic("menu_music");
        gameMusic = LoadMusic("game_music");

        SceneManager.sceneLoaded += OnSceneLoaded;
        PlayMusicForScene(SceneManager.GetActiveScene().name);
    }

    public static void PlayUiClick()
    {
        Instance.Play(Instance.uiClick, 0.65f);
    }

    public static void PlayUiConfirm()
    {
        Instance.Play(Instance.uiConfirm, 0.75f);
    }

    public static void PlayJump()
    {
        Instance.Play(Instance.jump, 0.55f);
    }

    public static void PlayLanding(float impactSpeed)
    {
        float volume = Mathf.Clamp01(Mathf.InverseLerp(2f, 15f, Mathf.Abs(impactSpeed))) * 0.45f + 0.2f;
        Instance.Play(Instance.landing, volume);
    }

    public static void PlayFootstep(int index)
    {
        AudioClip[] clips = Instance.footsteps;
        if (clips == null || clips.Length == 0)
            return;

        Instance.Play(clips[Mathf.Abs(index) % clips.Length], 0.22f);
    }

    public static void PlayCoin()
    {
        Instance.Play(Instance.coin, 0.75f);
    }

    public static void PlayDeath()
    {
        Instance.Play(Instance.hurt, 0.7f);
        Instance.Play(Instance.death, 0.55f);
    }

    public static void PlayElderTalk()
    {
        Instance.Play(Instance.elderTalk, 0.22f);
    }

    private static AudioClip Load(string clipName)
    {
        AudioClip clip = Resources.Load<AudioClip>("Audio/SFX/" + clipName);
        if (clip != null)
            clip.LoadAudioData();

        return clip;
    }

    private static AudioClip LoadMusic(string clipName)
    {
        AudioClip clip = Resources.Load<AudioClip>("Audio/Music/" + clipName);
        if (clip != null)
            clip.LoadAudioData();

        return clip;
    }

    private void Play(AudioClip clip, float volume)
    {
        if (clip != null && source != null)
        {
            source.spatialBlend = 0f;
            source.PlayOneShot(clip, volume);
        }
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        PlayMusicForScene(scene.name);
    }

    private void PlayMusicForScene(string sceneName)
    {
        bool isGameLevel = sceneName.StartsWith("ForestLevel");
        AudioClip targetClip = isGameLevel ? gameMusic : menuMusic;
        string targetKey = isGameLevel ? "game" : "menu";

        if (targetClip == null || musicSource == null || currentMusicKey == targetKey)
            return;

        currentMusicKey = targetKey;
        musicSource.clip = targetClip;
        musicSource.volume = targetKey == "game" ? 0.18f : 0.16f;
        musicSource.Play();
    }

    private void OnDestroy()
    {
        if (instance == this)
            SceneManager.sceneLoaded -= OnSceneLoaded;
    }
}
