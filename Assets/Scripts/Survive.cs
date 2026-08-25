using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class Anvil : MonoBehaviour
{
    public float deadlyVelocity = 5f;
    public LayerMask groundLayer;
    public Collider2D deadlyCollider;

    private void OnCollisionEnter2D(Collision2D other)
    {
        Debug.Log("Collision Detected");

        if (other.gameObject.name == "Player")
        {
            Debug.Log("Player Collision Detected");

            Rigidbody2D propRb = GetComponent<Rigidbody2D>();
            bool isAnvilGrounded = IsGrounded();

            if (isAnvilGrounded)
            {
                Debug.Log("Anvil is Grounded");
                return;
            }

            if (other.collider == deadlyCollider && propRb.velocity.magnitude > deadlyVelocity)
            {
                Debug.Log("Player Died");
                other.gameObject.GetComponent<PlayerLife>().Die();
            }
        }
    }

    private bool IsGrounded()
    {
        Collider2D collider = GetComponent<Collider2D>();
        bool grounded = Physics2D.BoxCast(collider.bounds.center, collider.bounds.size, 0f, Vector2.down, 0.1f, groundLayer);
        Debug.Log($"Is Grounded: {grounded}");
        return grounded;
    }
}