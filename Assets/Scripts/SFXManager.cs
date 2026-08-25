using System.Collections.Generic;
using UnityEngine;

public class SFXManager : MonoBehaviour
{
    public static SFXManager Instance { get; private set; }

    private List<AudioSource> sfxSources = new List<AudioSource>();

    private float currentSFXVolume = 1f; // Default volume

    void Awake()
    {
        // Singleton pattern to ensure only one instance exists
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void Start()
    {
        // Load saved volume setting or use a default value of 1
        float savedVolume = PlayerPrefs.GetFloat("SFXVolume", 1f);
        ApplyVolumeToAllSources(savedVolume);
    }

    public void AddSFXSource(AudioSource source)
    {
        if (!sfxSources.Contains(source))
        {
            Debug.Log($"SFX audio:  {source.name}");
            sfxSources.Add(source);
        }
    }

   public void UpdateSFXVolume(float volume)
    {
        PlayerPrefs.SetFloat("SFXVolume", volume);
        ApplyVolumeToAllSources(volume);
    }

    private void ApplyVolumeToAllSources(float volume)
    {
        foreach (var source in sfxSources)
        {
            source.volume = volume;
        }
    }
    public float GetSFXVolume()
    {
        return currentSFXVolume;
    }
}
