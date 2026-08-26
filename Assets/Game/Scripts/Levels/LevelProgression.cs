using UnityEngine;
using UnityEngine.SceneManagement;

public static class LevelProgression
{
    public const int MaxLevel = 5;
    private const string MaxUnlockedKey = "CozyElf.Level.MaxUnlocked";

    private static readonly string[] SceneNames =
    {
        "ForestLevel",
        "ForestLevel2",
        "ForestLevel3",
        "ForestLevel4",
        "ForestLevel5"
    };

    private static readonly int[] FlowerCosts =
    {
        0,
        5,
        7,
        9,
        12
    };

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void AutoUnlockCurrentLevel()
    {
        string sceneName = SceneManager.GetActiveScene().name;
        int currentLevelIndex = GetLevelIndex(sceneName);
        if (currentLevelIndex > 0)
            UnlockLevelsUpTo(currentLevelIndex);
    }

    public static string GetSceneName(int levelIndex)
    {
        int safeIndex = levelIndex - 1;
        if (safeIndex < 0 || safeIndex >= SceneNames.Length)
            return SceneNames[0];

        return SceneNames[safeIndex];
    }

    public static bool TryGetNextLevelInfo(string currentSceneName, out string nextSceneName, out int requiredFlowers)
    {
        nextSceneName = null;
        requiredFlowers = 0;

        int currentIndex = GetLevelIndex(currentSceneName);
        if (currentIndex <= 0 || currentIndex >= MaxLevel)
            return false;

        nextSceneName = GetSceneName(currentIndex + 1);
        requiredFlowers = GetFlowerCostForLevel(currentIndex + 1);
        return true;
    }

    public static bool IsLevelUnlocked(int levelIndex)
    {
        if (levelIndex <= 1)
            return true;

        return levelIndex <= GetHighestUnlockedLevel();
    }

    public static void UnlockLevel(int levelIndex)
    {
        if (levelIndex <= 1 || levelIndex > MaxLevel)
            return;

        int currentHighest = GetHighestUnlockedLevel();
        if (levelIndex > currentHighest)
            SaveService.SetInt(MaxUnlockedKey, levelIndex);
    }

    public static void UnlockLevelsUpTo(int levelIndex)
    {
        if (levelIndex < 1)
            return;

        int safeLevel = Mathf.Clamp(levelIndex, 1, MaxLevel);
        int currentHighest = GetHighestUnlockedLevel();
        Debug.Log($"[LevelProgression] UnlockLevelsUpTo({safeLevel}), saved before={currentHighest}, key={MaxUnlockedKey}");
        if (safeLevel > currentHighest)
        {
            SaveService.SetInt(MaxUnlockedKey, safeLevel);
            Debug.Log($"[LevelProgression] SAVED max unlocked level={safeLevel}; readback={SaveService.GetInt(MaxUnlockedKey, 1)}");
        }
        else
        {
            Debug.Log($"[LevelProgression] No write needed. Current max unlocked={currentHighest}");
        }
    }

    public static int GetFlowerCostForLevel(int levelIndex)
    {
        int safeIndex = levelIndex - 1;
        if (safeIndex < 0 || safeIndex >= FlowerCosts.Length)
            return FlowerCosts[FlowerCosts.Length - 1];

        return FlowerCosts[safeIndex];
    }

    public static int GetLevelIndex(string sceneName)
    {
        for (int i = 0; i < SceneNames.Length; i++)
        {
            if (SceneNames[i] == sceneName)
                return i + 1;
        }

        return 0;
    }

    private static int GetHighestUnlockedLevel()
    {
        int raw = SaveService.GetInt(MaxUnlockedKey, 1);
        int result = Mathf.Clamp(raw, 1, MaxLevel);
        Debug.Log($"[LevelProgression] READ key={MaxUnlockedKey}, raw={raw}, clamped={result}");
        return result;
    }

    // Diagnostic read used by the Console logs; it does not change progress.
    public static int GetHighestUnlockedLevelForDebug()
    {
        return GetHighestUnlockedLevel();
    }
}
