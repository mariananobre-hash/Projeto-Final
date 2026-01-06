using UnityEngine;
using TMPro;

public class ScoreGame : MonoBehaviour
{
    public static ScoreGame instance;

    public TextMeshProUGUI moedasText;

    int moedas = 0;

    void Awake()
    {
        if (instance == null)
            instance = this;
        else
            Destroy(gameObject);

        AtualizarUI();
    }

    public void AdicionarMoeda()
    {
        moedas++;
        AtualizarUI();
    }

    void AtualizarUI()
    {
        if (moedasText != null)
            moedasText.text = "Moedas: " + moedas;
    }
    public int GetMoedas()
{
    return moedas;
}

}
