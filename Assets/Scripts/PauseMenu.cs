using UnityEngine;

public class PauseMenu : MonoBehaviour
{
    [SerializeField] private GameObject OptionsUI;

    public void options()
    {
        if (OptionsUI != null)
        {
            OptionsUI.SetActive(true);
        }
        else
        {
            Debug.LogError("Options Menu UI is not set in the Inspector!");
        }
    }

    public void closeOptions()
    {
        OptionsUI.SetActive(false);
    }
}
