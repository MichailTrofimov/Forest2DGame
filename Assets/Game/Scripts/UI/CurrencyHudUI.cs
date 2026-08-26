using UnityEngine;
using UnityEngine.UI;
using TMPro;

[RequireComponent(typeof(Canvas))]
public sealed class CurrencyHudUI : MonoBehaviour
{
    [SerializeField] private Text coinText;
    [SerializeField] private Text flowerText;
    [SerializeField] private TMP_Text coinTextMeshPro;
    [SerializeField] private TMP_Text flowerTextMeshPro;

    private void Awake()
    {
        BindTextReferences();
    }

    private void OnEnable()
    {
        CoinWallet.Changed += OnCoinsChanged;
        FlowerWallet.Changed += OnFlowersChanged;
        Refresh();
    }

    private void OnDisable()
    {
        CoinWallet.Changed -= OnCoinsChanged;
        FlowerWallet.Changed -= OnFlowersChanged;
    }

    private void Update()
    {
        Refresh();
    }

    private void OnFlowersChanged(int flowers)
    {
        Refresh();
    }

    private void OnCoinsChanged(int coins)
    {
        Refresh();
    }

    private void Refresh()
    {
        if (coinTextMeshPro == null || flowerTextMeshPro == null)
            BindTextReferences();

        if (coinText != null && coinTextMeshPro != null)
            coinText.enabled = false;

        if (flowerText != null && flowerTextMeshPro != null)
            flowerText.enabled = false;

        if (coinTextMeshPro != null)
            coinTextMeshPro.text = CoinWallet.SavedCoins.ToString();

        if (flowerTextMeshPro != null)
            flowerTextMeshPro.text = FlowerWallet.Flowers.ToString();
    }

    private void BindTextReferences()
    {
        coinTextMeshPro = FindTextMeshPro(coinTextMeshPro, "coin", "монет");
        flowerTextMeshPro = FindTextMeshPro(flowerTextMeshPro, "flower", "цвет");
    }

    private TMP_Text FindTextMeshPro(TMP_Text existing, string englishNamePart, string russianNamePart)
    {
        if (existing != null)
            return existing;

        TMP_Text[] texts = GetComponentsInChildren<TMP_Text>(true);
        for (int i = 0; i < texts.Length; i++)
        {
            string objectName = texts[i].gameObject.name.ToLowerInvariant();
            if (objectName.Contains(englishNamePart) || objectName.Contains(russianNamePart))
                return texts[i];
        }

        return null;
    }
}
