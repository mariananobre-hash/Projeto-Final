using UnityEngine;

public class Coin : MonoBehaviour
{
    private bool podeContar = false;

    public void AtivarMoeda()
    {
        podeContar = true;
    }

    void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player"))
            return;

        if (podeContar)
        {
            ScoreManager.instance.AddCoin();
            AudioManager.instance.TocarMoeda();
        }

        Destroy(gameObject);
    }
}
