using UnityEngine;

public class MoveableObjectState : MonoBehaviour
{
    public Vector3 movableObjectPositions;
    public Quaternion movableObjectRotation;
    public bool movableObjectActiveStatus;

    void Awake()
    {
        UpdateState();
    }

    void Update()
    {
        UpdateState();
    }

    private void UpdateState()
    {
        movableObjectPositions = transform.position;
        movableObjectRotation = transform.rotation;

        movableObjectActiveStatus = gameObject.activeSelf;
    }
}
