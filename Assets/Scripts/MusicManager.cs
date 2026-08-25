using UnityEngine;

public class MusicManager : MonoBehaviour
{
    public static MusicManager Instance { get; private set; }

    [SerializeField] private AudioSource musicSource;

    void Awake()
    {
        // Singleton pattern
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else if (Instance != this)
        {
            Destroy(gameObject);
        }

        // Laden van opgeslagen volumeniveau
        float savedVolume = PlayerPrefs.GetFloat("MusicVolume", 1f); // Standaard 1
        SetVolume(savedVolume);
    }

    public void PlayMusic(AudioClip musicClip)
    {
        if (musicSource.clip != musicClip)
        {
            musicSource.clip = musicClip;
            musicSource.Play();
        }
    }

    public void StopMusic()
    {
        musicSource.Stop();
    }

    public void SetVolume(float volume)
    {
        musicSource.volume = volume;
        PlayerPrefs.SetFloat("MusicVolume", volume); // Opslaan van het volumeniveau
        PlayerPrefs.Save(); // Zorg dat de PlayerPrefs daadwerkelijk worden opgeslagen
    }

}
