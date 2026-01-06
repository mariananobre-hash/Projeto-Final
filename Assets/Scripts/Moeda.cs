using UnityEngine;

public class Moeda : MonoBehaviour
{
    public AudioClip somMoeda;
    [Range(0f, 3f)]
    public float volumeSom = 1.5f;

    void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player"))
            return;

        if (somMoeda != null)
            AudioSource.PlayClipAtPoint(somMoeda, transform.position, volumeSom);

        if (ScoreGame.instance != null)
            ScoreGame.instance.AdicionarMoeda();

        Destroy(gameObject);
    }
}
