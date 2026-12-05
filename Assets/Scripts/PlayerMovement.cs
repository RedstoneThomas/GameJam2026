using System.Xml;
using UnityEditor.Build;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    public float horizontalVelocity = 0f;
    public float verticalVelocity = 0f;
    public float maxHorizontalVelocity = 6f;
    public float maxVerticalVelocity = 6f;

    public float horizontalAcceleration = 20f;
    public float jumpHeight = 7f;

    private bool unlockedAir = true;
    private bool unlockedWater = true;
    private bool unlockedFire = true;
    private bool unlockedGround = true;
    public string currentElement;
    private int maxJumps = 2;
    private bool grounded = true;
    private int jumps = 0;
    private Vector2 movement;
    private Rigidbody2D rb;
    private float prevMovementy;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        maxHorizontalVelocity = 6f;
        maxVerticalVelocity = 6f;
        horizontalAcceleration = 20f;
        jumpHeight = 7f;
}

    public void OnMove(InputAction.CallbackContext context)
    {
        movement = context.ReadValue<Vector2>();
        
    }
    public void unlockElement(string element)
    {
        switch(element)
        {
            case "air":unlockedAir = true;break;
            case "water":unlockedWater = true;break;
            case "fire":unlockedFire = true;break;
            case "ground":unlockedGround = true;break;
        }
    }
    void Update()
    {

        float dt = Time.fixedDeltaTime;

        // Horizontal movement
        if (movement.x > 0)
        {
            horizontalVelocity += horizontalAcceleration * dt;
        }
        else if (movement.x < 0)
        {
            horizontalVelocity -= horizontalAcceleration * dt;
        }
        else
        {
            horizontalVelocity = Mathf.MoveTowards(
                horizontalVelocity, 0f, horizontalAcceleration * dt);
        }
        grounded = Physics2D.Raycast(transform.position, -Vector3.up, GetComponent<Collider2D>().bounds.extents.y + 0.1f);
        if (grounded&&rb.linearVelocityY<=0) jumps = 0;
        // Vertical movement
        if (movement.y > 0 && jumps < maxJumps&&prevMovementy<=0)
        {
            if(jumps==0) rb.linearVelocityY = jumpHeight;
            else if(jumps==1)rb.linearVelocityY = (4*jumpHeight)/5;
            jumps++;
        }
        prevMovementy = movement.y;
        // Limit the speed
        horizontalVelocity = Mathf.Clamp(horizontalVelocity, -1 * maxHorizontalVelocity, maxHorizontalVelocity);

        // Move the player
        rb.linearVelocityX = horizontalVelocity;
    }
}
