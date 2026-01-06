using UnityEngine;
using TMPro;

public class PainelFinalUI : MonoBehaviour
{
    public TextMeshProUGUI moedasFinalText;

    void OnEnable()
    {
        if (ScoreGame.instance != null)
        {
            int totalMoedas = ScoreGame.instance.GetMoedas();
            moedasFinalText.text = "Moedas apanhadas: " + totalMoedas;
        }
    }
}
