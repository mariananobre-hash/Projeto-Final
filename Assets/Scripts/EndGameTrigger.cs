using UnityEngine;

public class EndGameTrigger : MonoBehaviour
{
    void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player"))
            return;

        GameManager.instance.FimDoJogo();
    }
}
