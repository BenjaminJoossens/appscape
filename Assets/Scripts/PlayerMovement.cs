using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class PlayerMovement : MonoBehaviour
{
    private Rigidbody2D rb;
    private BoxCollider2D coll;

    [SerializeField] private LayerMask jumpableGround;
    [SerializeField] private AudioSource jumpSoundEffect;

    public Button LeftButton;
    public Button RightButton;
    public Button JumpButton;

    private bool isMovingLeft;
    private bool isMovingRight;

    // Start is called before the first frame update
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        coll = GetComponent<BoxCollider2D>();

        // Add EventTriggers to the UI buttons
        AddButtonEventTriggers(LeftButton, OnLeftButtonDown, OnLeftButtonUp);
        AddButtonEventTriggers(RightButton, OnRightButtonDown, OnRightButtonUp);

        JumpButton.onClick.AddListener(Jump);
    }

    // Update is called once per frame
    void Update()
    {
        // Move left
        if (isMovingLeft || Input.GetKey(KeyCode.LeftArrow))
        {
            MoveLeft();
        }

        // Move right
        if (isMovingRight || Input.GetKey(KeyCode.RightArrow))
        {
            MoveRight();
        }
        if (Input.GetKeyDown(KeyCode.Space) && IsGrounded())
    {
        jumpSoundEffect.Play();
        rb.velocity = new Vector2(rb.velocity.x, 14f);
    }

        // Jump
    }

    private void MoveLeft()
    {
        rb.velocity = new Vector2(-4f, rb.velocity.y);
        Debug.Log("Moving left");
    }

    private void MoveRight()
    {
        rb.velocity = new Vector2(4f, rb.velocity.y);
        Debug.Log("Moving right");
    }

    private void Jump()
    {
        if (IsGrounded())
        {
            jumpSoundEffect.Play();
            rb.velocity = new Vector2(rb.velocity.x, 14f);
        }

    }
  

    private void OnLeftButtonDown()
    {
        isMovingLeft = true;
    }

    private void OnLeftButtonUp()
    {
        isMovingLeft = false;
    }

    private void OnRightButtonDown()
    {
        isMovingRight = true;
    }

    private void OnRightButtonUp()
    {
        isMovingRight = false;
    }

    private void AddButtonEventTriggers(Button button, UnityEngine.Events.UnityAction downAction, UnityEngine.Events.UnityAction upAction)
    {
        EventTrigger trigger = button.gameObject.GetComponent<EventTrigger>();

        if (trigger == null)
        {
            trigger = button.gameObject.AddComponent<EventTrigger>();
        }

        // Remove existing triggers to avoid duplicates
        trigger.triggers.Clear();

        // Add pointer down trigger
        EventTrigger.Entry downEntry = new EventTrigger.Entry();
        downEntry.eventID = EventTriggerType.PointerDown;
        downEntry.callback.AddListener((data) => { downAction.Invoke(); });
        trigger.triggers.Add(downEntry);

        // Add pointer up trigger
        EventTrigger.Entry upEntry = new EventTrigger.Entry();
        upEntry.eventID = EventTriggerType.PointerUp;
        upEntry.callback.AddListener((data) => { upAction.Invoke(); });
        trigger.triggers.Add(upEntry);
    }

    private bool IsGrounded()
    {
        return Physics2D.BoxCast(coll.bounds.center, coll.bounds.size, 0f, Vector2.down, .1f, jumpableGround);
    }
}
