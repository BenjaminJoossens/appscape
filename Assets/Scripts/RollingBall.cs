using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RollingBall : MonoBehaviour
{
    public float rollingForce = 10f; // Adjust the force applied to the ball.

    private Rigidbody2D rb;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        Roll();
    }

    void Roll()
    {
        // Apply a force to start the rolling motion.
        rb.AddForce(Vector2.down * rollingForce, ForceMode2D.Impulse);
    }
}