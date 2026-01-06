using UnityEngine;

public class QuestionTrigger : MonoBehaviour
{
    [Tooltip("Índice da pergunta que esta plataforma ativa")]
    public int indicePergunta;

    private bool usada = false;

    void OnCollisionEnter(Collision collision)
    {
        if (usada)
            return;

        if (collision.gameObject.CompareTag("Player"))
        {
            usada = true;

            GameManager.instance.MostrarPergunta(indicePergunta);
            CheckpointManager.instance.SetCheckpoint(transform.position);
        }
    }
}
