using System.Collections.Generic;
using UnityEngine;

public class MoveableObjectManager : MonoBehaviour
{
    public static MoveableObjectManager Instance { get; private set; }
    public List<GameObject> AllMoveableObjects = new List<GameObject>();

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            InitializeObjects();
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void InitializeObjects()
    {
        AllMoveableObjects = new List<GameObject>(GameObject.FindGameObjectsWithTag("MoveableObject"));
    }
}
