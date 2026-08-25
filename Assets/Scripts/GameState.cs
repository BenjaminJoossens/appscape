using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class GameState
{
    public Dictionary<int, bool> keyStates = new Dictionary<int, bool>();
    public int keyAmount;

    public Dictionary<int, Vector3> movableObjectPositions = new Dictionary<int, Vector3>();
    public Dictionary<int, Quaternion> movableObjectRotations = new Dictionary<int, Quaternion>();

    public Dictionary<int, bool> movableObjectActiveStatus = new Dictionary<int, bool>();


    public void SaveGameState()
    {
        SaveKeysState();
        SaveMovableObjectState();
    }

    private void SaveMovableObjectState()
    {
        if (MoveableObjectManager.Instance == null)
        {
            Debug.LogError("MoveableObjectManager instance is not found.");
        }

        foreach (var movableObject in MoveableObjectManager.Instance.AllMoveableObjects)
        {
            MoveableObjectState objectScript = movableObject.GetComponent<MoveableObjectState>();
            if (objectScript != null)
            {
                Vector3 currentPosition = objectScript.movableObjectPositions;
                Quaternion currentRotation = objectScript.movableObjectRotation;
                bool currentActive = objectScript.movableObjectActiveStatus;

                movableObjectPositions[movableObject.GetInstanceID()] = currentPosition;
                movableObjectRotations[movableObject.GetInstanceID()] = currentRotation;
                movableObjectActiveStatus[movableObject.GetInstanceID()] = currentActive;

                Debug.Log($"Saving movable object: {movableObject.name}, Position: {currentPosition}, Rotation: {currentRotation}, Active: {currentActive}");
            }
        }
    }


    private void SaveKeysState()
    {
        keyAmount = 0;

        if (KeyManager.Instance == null)
        {
            Debug.LogError("KeyManager instance is not found.");
        }

        foreach (var key in KeyManager.Instance.AllKeys)
        {
            KeyState keyScript = key.GetComponent<KeyState>();
            if (keyScript != null)
            {
                keyStates[key.GetInstanceID()] = keyScript.isCollected;
                Debug.Log($"Saving Key: {key.name}, Collected: {keyScript.isCollected}");

                if(keyScript.isCollected){
                    keyAmount++;
                }
            }
        }
    }
}
