using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelSelector : MonoBehaviour
{
    public int levelClicked;

    public void StartGame()
    {
        Time.timeScale = 1f; // Resume game
        AudioListener.pause = false;
        SceneManager.LoadScene(levelClicked + 1);
    }
}
