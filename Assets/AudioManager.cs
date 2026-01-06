using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager instance;

    [Header("Sons")]
    public AudioClip somMoeda;
    public AudioClip somCerto;
    public AudioClip somErrado;
    public AudioClip somVitoria;

    [Header("Música")]
    public AudioClip musicaFundo;

    private AudioSource sfxSource;
    private AudioSource musicSource;

    void Awake()
    {
        if (instance == null)
            instance = this;
        else
            Destroy(gameObject);
    }

    void Start()
    {
        // Efeitos sonoros
        sfxSource = gameObject.AddComponent<AudioSource>();
        sfxSource.playOnAwake = false;

        // Música de fundo
        musicSource = gameObject.AddComponent<AudioSource>();
        musicSource.clip = musicaFundo;
        musicSource.loop = true;
        musicSource.volume = 0.4f;
        musicSource.Play();
    }

    public void TocarMoeda()
    {
        sfxSource.PlayOneShot(somMoeda);
    }

    public void TocarCerto()
    {
        sfxSource.PlayOneShot(somCerto);
    }

    public void TocarErrado()
    {
        sfxSource.PlayOneShot(somErrado);
    }

    public void TocarVitoria()
    {
        sfxSource.PlayOneShot(somVitoria);
    }
}
