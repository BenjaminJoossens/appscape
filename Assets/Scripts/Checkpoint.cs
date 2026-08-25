using UnityEngine;

public class Checkpoint : MonoBehaviour
{
    [SerializeField] private AudioSource checkpointSound;
    private SpriteRenderer spriteRenderer; // Declare the SpriteRenderer
    private bool isCheckpointActivated = false; // Renamed variable to avoid keyword conflict

    private void Start()
    {
        // Get the SpriteRenderer component
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!isCheckpointActivated && other.CompareTag("Player"))
        {
            Debug.Log("Checkpoint triggered");
            checkpointSound.Play();
            CheckpointManager.Instance.SetCurrentCheckpoint(this.transform.position);
            
            // Change of the checkpoint sprite
            if (spriteRenderer != null)
            {
                spriteRenderer.color = Color.green; // Change to your desired color
            }

            isCheckpointActivated = true; // Renamed variable
        }
    }

    public bool IsActivated
    {
        get { return isCheckpointActivated; }
    }
}
