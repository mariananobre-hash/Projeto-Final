using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;

    [Header("UI - Pergunta")]
    public TextMeshProUGUI perguntaText;

    [Header("UI - Respostas")]
    public TextMeshProUGUI azulText;
    public TextMeshProUGUI vermelhoText;
    public TextMeshProUGUI verdeText;

    [Header("Perguntas")]
    public Perguntas[] perguntas;

    [Header("UI - Fim do Jogo")]
    public GameObject painelFim;
    public TextMeshProUGUI resultadoCertasText;
    public TextMeshProUGUI resultadoErradasText;
    public TextMeshProUGUI resultadoMoedasText;

    private int perguntaAtual = -1;

    void Awake()
    {
        if (instance == null)
            instance = this;
        else
            Destroy(gameObject);
    }

    void Start()
    {
        if (painelFim != null)
            painelFim.SetActive(false);
    }

    public void MostrarPergunta(int indice)
    {
        if (indice < 0 || indice >= perguntas.Length)
            return;

        perguntaAtual = indice;
        Perguntas p = perguntas[indice];

        perguntaText.text = p.pergunta;
        azulText.text = p.respostas[0];
        vermelhoText.text = p.respostas[1];
        verdeText.text = p.respostas[2];
    }

    public bool RespostaEstaCorreta(int indiceResposta)
    {
        if (perguntaAtual < 0)
            return false;

        return indiceResposta == perguntas[perguntaAtual].indiceCorreto;
    }

    public void LimparUI()
    {
        perguntaText.text = "";
        azulText.text = "";
        vermelhoText.text = "";
        verdeText.text = "";
    }

    // 🏆 FIM DO JOGO
    public void FimDoJogo()
    {
        Time.timeScale = 0f;

        if (AudioManager.instance != null)
            AudioManager.instance.TocarVitoria();

        // 🔢 MOSTRAR RESULTADOS
        if (ScoreManager.instance != null)
        {
            resultadoCertasText.text =
                "✔ Certas: " + ScoreManager.instance.GetCorrect();

            resultadoErradasText.text =
                "✖ Erradas: " + ScoreManager.instance.GetWrong();

            resultadoMoedasText.text =
                "🪙 Moedas: " + ScoreManager.instance.GetCoins();
        }

        if (painelFim != null)
            painelFim.SetActive(true);
    }

    // 🔘 BOTÕES
    public void JogarDeNovo()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void ProximoNivel()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
    }

    public void SairDoJogo()
    {
        Application.Quit();
    }
}
