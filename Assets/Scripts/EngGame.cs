using UnityEngine;

public class EngGame : MonoBehaviour
{
    public GameObject painelFim;

    void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player"))
            return;

        // Mostrar painel final
        if (painelFim != null)
            painelFim.SetActive(true);

        // Parar o jogo
        Time.timeScale = 0f;
    }
}
