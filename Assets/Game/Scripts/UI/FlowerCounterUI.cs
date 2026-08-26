using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Text))]
public sealed class FlowerCounterUI : MonoBehaviour
{
    [SerializeField] private string prefix = "ЦВЕТЫ: ";

    private Text label;

    private void Awake()
    {
        label = GetComponent<Text>();
    }

    private void OnEnable()
    {
        FlowerWallet.Changed += Refresh;
        Refresh(FlowerWallet.Flowers);
    }

    private void OnDisable()
    {
        FlowerWallet.Changed -= Refresh;
    }

    private void Refresh(int amount)
    {
        if (label != null)
            label.text = prefix + amount;
    }
}
