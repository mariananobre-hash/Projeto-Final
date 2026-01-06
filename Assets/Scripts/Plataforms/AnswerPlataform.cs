using UnityEngine;

public class AnswerPlatform : MonoBehaviour
{
    public int indiceResposta;

    private Coin moeda;

    void Start()
    {
        moeda = GetComponentInChildren<Coin>();
    }

    void OnCollisionEnter(Collision collision)
    {
        if (!collision.gameObject.CompareTag("Player"))
            return;

        bool correta = GameManager.instance.RespostaEstaCorreta(indiceResposta);

        if (correta)
        {
            ScoreManager.instance.AddCorrect();
             AudioManager.instance.TocarCerto();

            if (moeda != null)
                moeda.AtivarMoeda();

            GameManager.instance.LimparUI();
        }
        else
        {
            ScoreManager.instance.AddWrong();
            CheckpointManager.instance.Voltar(collision.gameObject);
            AudioManager.instance.TocarErrado();
        }
    }
}
