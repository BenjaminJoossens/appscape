using UnityEngine;

public class SFXSourceScript : MonoBehaviour
{
    void Start()
    {
        AudioSource audioSource = GetComponent<AudioSource>();
        SFXManager.Instance.AddSFXSource(audioSource);
    }
}
