using UnityEngine;

public static class SaveService
{
    public static int GetInt(string key, int fallback = 0)
    {
        return PlayerPrefs.GetInt(key, fallback);
    }

    public static void SetInt(string key, int value, bool saveNow = true)
    {
        PlayerPrefs.SetInt(key, value);
        if (saveNow)
            PlayerPrefs.Save();
    }

    public static int AddInt(string key, int amount, int minimum = 0)
    {
        int value = Mathf.Max(minimum, GetInt(key, minimum) + amount);
        SetInt(key, value);
        return value;
    }

    public static bool GetBool(string key, bool fallback = false)
    {
        return PlayerPrefs.GetInt(key, fallback ? 1 : 0) == 1;
    }

    public static void SetBool(string key, bool value, bool saveNow = true)
    {
        PlayerPrefs.SetInt(key, value ? 1 : 0);
        if (saveNow)
            PlayerPrefs.Save();
    }
}
