using UnityEngine;
using UnityEngine.SceneManagement;

public class PainelFinalBotoes : MonoBehaviour
{
    // Jogar novamente o mesmo nível
public void JogarDeNovo()
{
    Debug.Log("BOTÃO JOGAR DE NOVO FUNCIONOU");
    Time.timeScale = 1f;
    SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
}

    // Sair do jogo
    public void SairDoJogo()
    {
        Application.Quit();
    }

    // Ir para o próximo nível
    public void ProximoNivel()
    {
        Time.timeScale = 1f;

        int proximaCena = SceneManager.GetActiveScene().buildIndex + 1;

        if (proximaCena < SceneManager.sceneCountInBuildSettings)
            SceneManager.LoadScene(proximaCena);
        else
            Debug.Log("Não há mais níveis!");
    }
}

