using UnityEngine;
using System.Collections.Generic;

public class CheckpointManager : MonoBehaviour
{
    public static CheckpointManager Instance { get; private set; }

    private Vector3 currentCheckpointPosition;
    private GameState currentGameState;

    private List<GameObject> allCheckpoints = new List<GameObject>();

    private void Awake()
    {
        if (Instance == null)
        {
            InitializeCheckpoints();
            Instance = this;
            DontDestroyOnLoad(this.gameObject);
            currentGameState = new GameState();
        }
        else
        {
            Destroy(this.gameObject);
        }


    }

    public void SetCurrentCheckpoint(Vector3 newCheckpointPosition)
    {
        currentCheckpointPosition = newCheckpointPosition;
        currentGameState.SaveGameState();
        Debug.Log("New checkpoint position set");
        Debug.Log($"Player position: {currentCheckpointPosition}");
    }

    public Vector3 GetCurrentCheckpoint()
    {
        return currentCheckpointPosition;
    }

    public GameState GetCurrentGameState()
    {
        return currentGameState;
    }

    private void InitializeCheckpoints()
    {
        allCheckpoints = new List<GameObject>(GameObject.FindGameObjectsWithTag("Checkpoint"));
    }

    public bool IsAnyCheckpointActivated()
    {
        foreach (var checkpoint in allCheckpoints)
        {
            Checkpoint checkpointScript = checkpoint.GetComponent<Checkpoint>();
            if (checkpointScript != null && checkpointScript.IsActivated)
            {
                return true;
            }
        }
        return false;
    }
}
