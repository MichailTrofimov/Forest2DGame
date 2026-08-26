using System;
using System.Collections.Generic;
using UnityEngine;

public static class GameLocalization
{
    public enum Language
    {
        Russian,
        English
    }

    private static readonly Dictionary<string, Language> languageMap = new Dictionary<string, Language>(StringComparer.OrdinalIgnoreCase)
    {
        { "ru", Language.Russian },
        { "be", Language.Russian },
        { "uk", Language.Russian },
        { "kk", Language.Russian },
        { "uz", Language.Russian },
        { "ky", Language.Russian },
        { "en", Language.English },
        { "tr", Language.English },
        { "de", Language.English },
        { "fr", Language.English },
        { "es", Language.English },
        { "pt", Language.English },
        { "it", Language.English },
        { "pl", Language.English },
        { "ja", Language.English },
        { "ko", Language.English },
        { "zh", Language.English }
    };

    private static Language currentLanguage = Language.Russian;

    public static Language CurrentLanguage => currentLanguage;

    public static event Action Changed;

    public static void Initialize(string languageCode)
    {
        currentLanguage = Resolve(languageCode);
        Debug.Log($"[GameLocalization] languageCode={languageCode ?? "null"}, resolved={currentLanguage}");
        Changed?.Invoke();
    }

    public static Language Resolve(string languageCode)
    {
        if (string.IsNullOrWhiteSpace(languageCode))
            return Application.systemLanguage == SystemLanguage.Russian ? Language.Russian : Language.English;

        languageCode = languageCode.Trim();
        if (languageCode.Length >= 2)
            languageCode = languageCode.Substring(0, 2);

        if (languageMap.TryGetValue(languageCode, out Language resolved))
            return resolved;

        return languageCode.Equals("ru", StringComparison.OrdinalIgnoreCase) ? Language.Russian : Language.English;
    }

    public static bool IsRussian => currentLanguage == Language.Russian;

    public static string T(string key, string russianText, string englishText)
    {
        return IsRussian ? russianText : englishText;
    }
}
