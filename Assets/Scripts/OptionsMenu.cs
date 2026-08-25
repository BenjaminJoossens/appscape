using UnityEngine;
using UnityEngine.UI; // Required for UI elements like Slider

public class OptionsMenu : MonoBehaviour
{
    public Slider musicVolumeSlider;
    public Slider sfxVolumeSlider;
    [SerializeField] public AudioSource musicSource; // Assign this to your music audio source

    private void Start()
    {
        musicVolumeSlider.value = PlayerPrefs.GetFloat("MusicVolume", 1f); // Default to 1 if not set
        sfxVolumeSlider.value = PlayerPrefs.GetFloat("SFXVolume", 1f);
        // Update AudioSource volumes
        musicSource.volume = musicVolumeSlider.value;
        SFXManager.Instance.UpdateSFXVolume(sfxVolumeSlider.value);
    }

    public void OnMusicVolumeChange()
    {
        float newVolume = musicVolumeSlider.value;
        musicSource.volume = newVolume;
        PlayerPrefs.SetFloat("MusicVolume", newVolume); 
        PlayerPrefs.Save();   
    }

    public void OnSFXVolumeChange()
    {
        float newVolume = sfxVolumeSlider.value;
        SFXManager.Instance.UpdateSFXVolume(newVolume);
        PlayerPrefs.Save();
    }
}
