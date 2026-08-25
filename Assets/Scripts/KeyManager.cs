using System.Collections.Generic;
using UnityEngine;

public class KeyManager : MonoBehaviour
{
    public static KeyManager Instance { get; private set; }
    public List<GameObject> AllKeys = new List<GameObject>();

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            InitializeKeys();
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void InitializeKeys()
    {
        AllKeys = new List<GameObject>(GameObject.FindGameObjectsWithTag("Key"));
    }
}
