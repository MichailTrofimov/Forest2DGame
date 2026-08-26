using UnityEngine;
using UnityEngine.SceneManagement;

public sealed class LevelProgressionRuntime : MonoBehaviour
{
    private static LevelProgressionRuntime instance;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void Bootstrap()
    {
        if (instance != null)
            return;

        GameObject root = new GameObject("LevelProgressionRuntime");
        instance = root.AddComponent<LevelProgressionRuntime>();
        DontDestroyOnLoad(root);
    }

    private void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
        UnlockScene(SceneManager.GetActiveScene());
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        UnlockScene(scene);
    }

    private static void UnlockScene(Scene scene)
    {
        int levelIndex = LevelProgression.GetLevelIndex(scene.name);
        Debug.Log($"[LevelProgressionRuntime] Scene loaded: {scene.name}, detected level={levelIndex}, savedMax={LevelProgression.GetHighestUnlockedLevelForDebug()}");
        if (levelIndex > 0)
            LevelProgression.UnlockLevelsUpTo(levelIndex);
    }
}
