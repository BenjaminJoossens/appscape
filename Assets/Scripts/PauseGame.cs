using UnityEngine;

public class PauseGame : MonoBehaviour
{
    [SerializeField] private GameObject pauseMenuUI;

    public void TogglePauseMenu()
    {
        bool isPaused = (Time.timeScale == 0f);

        if (isPaused)
        {
            Resume();
        }
        else
        {
            Pause();
        }
    }

    private void Resume()
    {
        Debug.Log("Resume game");
        pauseMenuUI.SetActive(false);
        Time.timeScale = 1f; // Resume game
        AudioListener.pause = false;

    }

    private void Pause()
    {
        Debug.Log("Pause game");
        pauseMenuUI.SetActive(true);
        AudioListener.pause = true;
        Time.timeScale = 0f; // Pause game
    }
}
