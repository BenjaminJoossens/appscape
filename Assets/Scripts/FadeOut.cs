using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class FadeOut : MonoBehaviour
{
    [SerializeField] public float fadeDuration = 1.0f; // Duration in seconds
    private Image image; // Reference to the Image component

    private void Start()
    {
        image = GetComponent<Image>(); // Get the Image component
    }

    public void StartFadeOut()
    {
        if (image != null)
        {
            StartCoroutine(FadeOutRoutine(fadeDuration));
        }
    }

    private IEnumerator FadeOutRoutine(float duration)
    {
        float currentTime = 0;
        Color startColor = image.color;

        while (currentTime < duration)
        {
            float alpha = Mathf.Lerp(1.0f, 0.0f, currentTime / duration);
            image.color = new Color(startColor.r, startColor.g, startColor.b, alpha);
            currentTime += Time.deltaTime;
            yield return null;
        }

        image.color = new Color(startColor.r, startColor.g, startColor.b, 0); // Ensure it ends completely transparent
    }
}
