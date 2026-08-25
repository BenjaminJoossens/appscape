using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerLife : MonoBehaviour
{
    private Rigidbody2D rb;
    private Animator anim;

    [SerializeField] private AudioSource deathSoundEffect;

    private GameState gameState;

    private List<GameObject> AllCheckpoints;


    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();

         // First, initialize the list with GameObjects found by tag
        AllCheckpoints = new List<GameObject>(GameObject.FindGameObjectsWithTag("Checkpoint"));

        // Now, you can use the Count property
        int checkpointCount = AllCheckpoints.Count;

        if (CheckpointManager.Instance != null)
        {
            CheckpointManager.Instance.SetCurrentCheckpoint(this.transform.position);
            gameState = CheckpointManager.Instance.GetCurrentGameState();
        }
        else
        {
            Debug.LogError("CheckpointManager instance not found.");
        }

        AudioSource[] audioSources = GetComponents<AudioSource>();

        foreach (AudioSource source in audioSources)
        {
            SFXManager.Instance.AddSFXSource(source);
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Trap"))
        {
            Die();
        }
    }
    
    public void Die() // Change the access modifier to public
    {
        deathSoundEffect.Play();
        rb.bodyType = RigidbodyType2D.Static;  // Set player to stop movement

        anim.SetTrigger("Death");
    }

    private void Respawn()
    {
        if (CheckpointManager.Instance.IsAnyCheckpointActivated())
        {
            Debug.Log("Respawning at last checkpoint");
            gameState = CheckpointManager.Instance.GetCurrentGameState();
            LoadGameState();
            rb.bodyType = RigidbodyType2D.Dynamic;
            transform.position = CheckpointManager.Instance.GetCurrentCheckpoint();
        }
        else
        {
            Debug.Log("Restarting level - no checkpoint passed");
            RestartLevel();
        }
    }

    public void RestartLevel()
    {
        Debug.Log("RestartLevel called");
        Time.timeScale = 1f; // Resume game
        AudioListener.pause = false;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    private void LoadGameState()
    {
        Debug.Log("LoadGameState called");

        LoadKeyState();
        LoadMoveableObjectState();
    }

    private void LoadMoveableObjectState()
    {
        foreach (var movableObject in MoveableObjectManager.Instance.AllMoveableObjects)
        {
            MoveableObjectState objectScript = movableObject.GetComponent<MoveableObjectState>();
            if (objectScript != null)
            {
                if (gameState.movableObjectPositions.TryGetValue(movableObject.GetInstanceID(), out Vector3 movableObjectPosition))
                {
                    movableObject.transform.position = movableObjectPosition;
                }

                if (gameState.movableObjectRotations.TryGetValue(movableObject.GetInstanceID(), out Quaternion movableObjectRotation))
                {
                    movableObject.transform.rotation = movableObjectRotation;
                }

                if (gameState.movableObjectActiveStatus.TryGetValue(movableObject.GetInstanceID(), out bool isActive))
                {
                    movableObject.SetActive(isActive);
                }

                Debug.Log($"Loading moveableObject: {movableObject.name}, Position: {objectScript.movableObjectPositions}, Rotation: {objectScript.movableObjectRotation}, Active: {isActive}");
            }      
        }
    }



    private void LoadKeyState()
    {
        Debug.Log("LoadKeyState called");
        if (gameState == null)
        {
            Debug.LogError("GameState is null.");
        }

        Debug.Log($"Loading key states. Total keys: {gameState.keyStates.Count}");

        itemCollector itemCollectorScript = FindObjectOfType<itemCollector>();
        if (itemCollectorScript != null)
        {
            // Update the keys count in itemCollector
            itemCollectorScript.keys = gameState.keyAmount;
            itemCollectorScript.UpdateKeysUI(); // Assuming you have a method to update the UI
        }
        else
        {
            Debug.LogError("itemCollector script not found.");
        }

        foreach (var key in KeyManager.Instance.AllKeys)
        {
            KeyState keyScript = key.GetComponent<KeyState>();
            if (keyScript != null && gameState.keyStates.TryGetValue(key.GetInstanceID(), out bool isCollected))
            {
                Debug.Log($"Key: {key.name}, IsCollected: {isCollected}");

                keyScript.isCollected = isCollected;
                key.SetActive(!isCollected);
            }
        }
    }
}
