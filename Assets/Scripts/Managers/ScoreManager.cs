using UnityEngine;
using TMPro;

public class ScoreManager : MonoBehaviour
{
    public static ScoreManager instance;

    [Header("UI")]
    public TextMeshProUGUI correctText;
    public TextMeshProUGUI wrongText;
    public TextMeshProUGUI coinText;

    private int correctAnswers = 0;
    private int wrongAnswers = 0;
    private int coins = 0;

    void Awake()
    {
        if (instance == null)
            instance = this;
        else
            Destroy(gameObject);

        UpdateUI();
    }

    // ✅ CORRECT ANSWER
    public void AddCorrect()
    {
        correctAnswers++;
        UpdateUI();
    }

    // ❌ WRONG ANSWER
    public void AddWrong()
    {
        wrongAnswers++;
        UpdateUI();
    }

    // 🪙 COIN
    public void AddCoin()
    {
        coins++;
        UpdateUI();
    }

    void UpdateUI()
    {
        if (correctText != null)
            correctText.text = "✔ Certas: " + correctAnswers;

        if (wrongText != null)
            wrongText.text = "✖ Erradas: " + wrongAnswers;

        if (coinText != null)
            coinText.text = "🪙 Moedas: " + coins;
    }

    // 🔎 USADOS NO PAINEL FINAL
    public int GetCorrect() { return correctAnswers; }
    public int GetWrong() { return wrongAnswers; }
    public int GetCoins() { return coins; }
}
