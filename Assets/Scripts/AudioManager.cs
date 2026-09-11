using UnityEngine;
using UnityEngine.SceneManagement;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance;

    [Header("Fontes de Áudio")]
    public AudioSource musicSource;
    public AudioSource sfxSource;

    [Header("Músicas")]
    public AudioClip menuTrack;
    [Range(0f, 1f)] public float volumeMenuTrack = 0.5f; // Controla a força específica do menu

    public AudioClip soundtrack;
    [Range(0f, 1f)] public float volumeSoundtrack = 1f;  // Controla a força específica da fase

    [Header("Efeitos UI")]
    public AudioClip clickSound;

    private float volumeGlobal = 0.5f;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);

            CarregarVolume();
            SceneManager.sceneLoaded += OnSceneLoaded;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        // Agora mandamos a música E o volume específico dela!
        if (scene.name == "menu" || scene.name == "final")
        {
            TocarMusica(menuTrack, volumeMenuTrack);
        }
        else if (scene.name == "inicio")
        {
            TocarMusica(soundtrack, volumeSoundtrack);
        }
    }

    public void TocarMusica(AudioClip novaMusica, float volumeDaMusica)
    {
        if (musicSource == null || novaMusica == null) return;
        if (musicSource.clip == novaMusica) return;

        // Ajusta o volume desta música específica antes de dar Play
        musicSource.volume = volumeDaMusica;

        musicSource.clip = novaMusica;
        musicSource.Play();
    }

    public void TocarClick()
    {
        if (sfxSource != null && clickSound != null)
        {
            sfxSource.PlayOneShot(clickSound);
        }
    }

    public void SetVolume(float valor)
    {
        volumeGlobal = Mathf.Clamp(valor, 0f, 1f);
        AudioListener.volume = volumeGlobal;

        PlayerPrefs.SetFloat("VolumeMaster", volumeGlobal);
        PlayerPrefs.Save();
    }

    public float GetVolume()
    {
        return volumeGlobal;
    }

    private void CarregarVolume()
    {
        volumeGlobal = PlayerPrefs.GetFloat("VolumeMaster", 0.5f);
        AudioListener.volume = volumeGlobal;
    }
}