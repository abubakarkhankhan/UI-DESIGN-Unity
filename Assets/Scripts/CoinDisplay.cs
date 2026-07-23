using UnityEngine;
using TMPro;

/// <summary>
/// Drives the coin counter shown on the Main Menu.
/// Attach this to the CoinDisplay panel and assign the CoinAmountText
/// (TextMeshProUGUI) in the Inspector.
///
/// Currently starts at a placeholder value (1000). Once real economy/save
/// data exists, replace the Awake() initial value with a call into your
/// save/currency system, and call SetCoins() whenever the balance changes.
/// </summary>
public class CoinDisplay : MonoBehaviour
{
    [Tooltip("Text element that displays the coin amount.")]
    [SerializeField] private TextMeshProUGUI coinAmountText;

    [Tooltip("Placeholder starting balance until a real currency/save system is wired in.")]
    [SerializeField] private int startingCoins = 1000;

    private int currentCoins;

    private void Awake()
    {
        if (coinAmountText == null)
        {
            coinAmountText = GetComponentInChildren<TextMeshProUGUI>();
        }

        SetCoins(startingCoins);
    }

    /// <summary>Sets the coin balance and refreshes the label (formatted with thousands separators).</summary>
    public void SetCoins(int amount)
    {
        currentCoins = Mathf.Max(0, amount);
        if (coinAmountText != null)
        {
            coinAmountText.text = currentCoins.ToString("N0");
        }
    }

    /// <summary>Adds (or subtracts, with a negative value) coins from the current balance.</summary>
    public void AddCoins(int delta)
    {
        SetCoins(currentCoins + delta);
    }

    public int GetCoins()
    {
        return currentCoins;
    }
}
