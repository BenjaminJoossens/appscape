using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ArrowTrap : MonoBehaviour
{
    public float arrowSpeed = 5f; // Adjust the speed of the arrow.
    public float arrowDistance = 5f; // Adjust the distance the arrow should travel.
    public Transform startPosition; // Set the starting position of the arrow.

    private Vector3 initialPosition;

    private void Start()
    {
        initialPosition = startPosition.position;
        // Initially disable the arrow.
        gameObject.SetActive(false);
        transform.position = initialPosition;

    }

    private void Update()
    {
        // Move the arrow from right to left.
        transform.Translate(Vector3.right * arrowSpeed * Time.deltaTime);

        // Check if the arrow has traveled the specified distance, then disable it.
        float distanceTraveled = Mathf.Abs(transform.position.x - initialPosition.x);
        if (distanceTraveled >= arrowDistance)
        {
            gameObject.SetActive(false);
        }
    }

    private void OnEnable()
    {
        // Enable the arrow and set its initial position.
        // transform.position = initialPosition;
    }
}
