using System.Runtime.InteropServices;
using UnityEngine;
using UnityEngine.SceneManagement;
using YG;

public sealed class YandexLanguageBridge : MonoBehaviour
{
#if UNITY_WEBGL && !UNITY_EDITOR
    [DllImport("__Internal")]
    private static extern string GetLanguage_js();
#endif

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void Bootstrap()
    {
        if (Object.FindAnyObjectByType<YandexLanguageBridge>() != null)
            return;

        GameObject obj = new GameObject("YandexLanguageBridge");
        Object.DontDestroyOnLoad(obj);
        obj.AddComponent<YandexLanguageBridge>();
    }

    private void Awake()
    {
        DontDestroyOnLoad(gameObject);
    }

    private void Start()
    {
        ApplyLanguage();
    }

    private void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        ApplyLanguage();
    }

    private void ApplyLanguage()
    {
        string languageCode = null;

#if UNITY_WEBGL && !UNITY_EDITOR
        try
        {
            languageCode = GetLanguage_js();
        }
        catch (System.Exception exception)
        {
            Debug.LogWarning($"[YandexLanguageBridge] Failed to read Yandex language: {exception.Message}");
        }
#endif

        if (string.IsNullOrWhiteSpace(languageCode))
            languageCode = Application.systemLanguage == SystemLanguage.Russian ? "ru" : "en";

        GameLocalization.Initialize(languageCode);
    }
}
