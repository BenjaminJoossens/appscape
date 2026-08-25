using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ButtonTrigger : MonoBehaviour
{
    public GameObject arrowTrap;
    public GameObject propToDisappear;
    public GameObject propToAppear;
    public GameObject ball;

    private bool buttonPressed = false;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.name == "Player" && !buttonPressed)
        {
            // Player touched the button for the first time, trigger the prop to disappear.
            if (propToDisappear != null)
            {
                propToDisappear.SetActive(false);
            }

            // Enable the arrow trap.
            if (arrowTrap != null)
            {
                arrowTrap.SetActive(true);
            }

            // Add this block to make the new prop appear.
            if (propToAppear != null)
            {
                propToAppear.SetActive(true);
            }

            // Apply an additional force to the ball.
            if (ball != null)
            {
                Rigidbody2D ballRb = ball.GetComponent<Rigidbody2D>();
                if (ballRb != null)
                {
                    ballRb.AddForce(Vector2.down * 10f, ForceMode2D.Impulse);
                }
            }

            // Set buttonPressed to true to ensure the propToAppear is not activated multiple times.
            buttonPressed = true;
        }
    }
}
