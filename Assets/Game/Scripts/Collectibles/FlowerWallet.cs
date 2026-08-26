using System;
using UnityEngine;

public static class FlowerWallet
{
    public static event Action<int> Changed;

    public static int Flowers
    {
        get { return SaveService.GetInt(SaveKeys.Flowers, 0); }
    }

    public static void Add(int amount)
    {
        if (amount <= 0)
            return;

        int value = SaveService.AddInt(SaveKeys.Flowers, amount);
        Changed?.Invoke(value);
    }

    public static bool TrySpend(int amount)
    {
        if (amount <= 0)
            return true;

        int current = Flowers;
        if (current < amount)
            return false;

        SaveService.SetInt(SaveKeys.Flowers, current - amount);
        Changed?.Invoke(current - amount);
        return true;
    }
}
