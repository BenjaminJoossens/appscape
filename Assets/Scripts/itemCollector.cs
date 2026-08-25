using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class itemCollector : MonoBehaviour
{

    public int keys = 0;

    [SerializeField] private Text KeysText;

    [SerializeField] private AudioSource collectionSoundEffect;
    private GameObject hiddenKey; // Reference to the hidden key GameObject

    void Start()
    {
        hiddenKey = GameObject.FindGameObjectWithTag("hiddenKey");
        
        if (hiddenKey != null)
        {
            hiddenKey.SetActive(false);
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        

        if (collision.gameObject.CompareTag("Key"))
        {
            if (hiddenKey != null)
            {
                hiddenKey.SetActive(true);
            }
            collectionSoundEffect.Play();

            KeyState keyScript = collision.gameObject.GetComponent<KeyState>();

            if(keyScript != null && !keyScript.isCollected)
            {
                keyScript.isCollected = true;

                collision.gameObject.SetActive(false);
            }
            
            Debug.Log(keyScript.isCollected);
            keys++;
            KeysText.text = "x" + keys;
        }
    }

    public void UpdateKeysUI()
    {
        KeysText.text = "x" + keys; // Update the text to reflect the current number of keys
    }
}

    
