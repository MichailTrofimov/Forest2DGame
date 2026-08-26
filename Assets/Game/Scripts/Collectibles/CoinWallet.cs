using UnityEngine;
using System;

public sealed class CoinWallet : MonoBehaviour
{
    private const string CoinsKey = "PlayerCoins";

    public static event Action<int> Changed;

    public int Coins { get; private set; }

    private void Awake()
    {
        Coins = PlayerPrefs.GetInt(CoinsKey, 0);
    }

    public void AddCoin(int amount = 1)
    {
        int safeAmount = Mathf.Max(0, amount);
        if (safeAmount == 0)
            return;

        Coins += safeAmount;
        PlayerPrefs.SetInt(CoinsKey, Coins);
        PlayerPrefs.Save();
        Changed?.Invoke(Coins);
    }

    public static int SavedCoins => PlayerPrefs.GetInt(CoinsKey, 0);
}
