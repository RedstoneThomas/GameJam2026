using System.Collections;
using System.Xml;
using UnityEditor.Build;
using UnityEditor.ShaderGraph.Internal;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class PlayerMovement : MonoBehaviour
{
    public float horizontalVelocity = 0f;
    public float verticalVelocity = 0f;
    public float maxHorizontalVelocity;
    public float maxVerticalVelocity;

    public float horizontalAcceleration;
    public float jumpHeight;

    private bool unlockedAir = true;
    private bool unlockedWater = true;
    private bool unlockedFire = true;
    private bool unlockedGround = true;
    public string currentElement;
    private int maxJumps = 2;
    private bool grounded = true;
    private int jumps = 0;
    private Vector2 movement;
    public Rigidbody2D rb;
    private SpriteRenderer spriteRenderer;
    private Animator animator;
    private float prevMovementy;
    private bool facingRight = true;
    private int untilDashStop = -1;
    private int dashesRemaining = 1;
    private bool wallGroundedLeft = false;
    private bool wallGroundedRight = false;
    private bool wallJumpedRight = false;
    private bool wallJumpedLeft = false;
    private bool halfHeight = false;
    private int crouchCounter = -1;
    public int fireDashingCounter = 0;
    void Start()
    {
        animator = GetComponent<Animator>();
        rb = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        maxHorizontalVelocity = 4f;
        maxVerticalVelocity = 4f;
        horizontalAcceleration = 10f;
        jumpHeight = 11f;
        rb.gravityScale = 3f;

        animator.SetInteger("Element", 0);
    }

    public void OnMove(InputAction.CallbackContext context)
    {
        movement = context.ReadValue<Vector2>();

    }
    public void sprint(InputAction.CallbackContext context)
    {
        if (facingRight && dashesRemaining == 1 && untilDashStop == -1)
        {
            horizontalVelocity = 20;
            maxHorizontalVelocity += 20;
            untilDashStop = 60;
        }
        if (!facingRight && dashesRemaining == 1 && untilDashStop == -1)
        {
            horizontalVelocity = -20;
            maxHorizontalVelocity += 20;
            untilDashStop = 60;
        }
        dashesRemaining = 0;
        if (currentElement == "water")
        {
            halfHeight = true;
            transform.localScale = new Vector3(1, 0.5f, 1);
            crouchCounter = 100;
        }
        if(currentElement=="fire")
        {
            fireDashingCounter = 100;
        }
    }
    public void unlockElement(string element)
    {
        switch (element)
        {
            case "air": unlockedAir = true; break;
            case "water": unlockedWater = true; break;
            case "fire": unlockedFire = true; break;
            case "ground": unlockedGround = true; break;
        }
    }
    public void setElement(InputAction.CallbackContext context)
    {
        switch (context.control.name)
        {
            case "1":
                if (unlockedAir) setElementVariables("air");
                break;
            case "2":
                if (unlockedGround) setElementVariables("ground");
                break;
            case "3":
                if (unlockedFire) setElementVariables("fire");
                break;
            case "4":
                if (unlockedWater) setElementVariables("water");
                break;
        }
    }
    public void die(string deathSource)
    {
        if (deathSource == "fall") VariableRememberer.deathMethod = "fall";
        else VariableRememberer.deathMethod = deathSource + currentElement;
        
            SceneManager.LoadScene("Death");
    }
    public void setElementVariables(string element)
    {
        switch (element)
        {
            case "air":
                jumpHeight = 11;
                maxHorizontalVelocity = 7;
                rb.gravityScale = 2;
                horizontalAcceleration = 10f;
                currentElement = "air";
                maxJumps = 2;
                rb.mass = 1;
                animator.SetInteger("Element", 1);
                break;
            case "ground":
                jumpHeight = 20;
                maxVerticalVelocity = 4f;
                horizontalAcceleration = 10f;
                rb.gravityScale = 8;
                currentElement = "ground";
                maxJumps = 2;
                rb.mass = 50;
                animator.SetInteger("Element", 2);
                break;
            case "fire":
                currentElement = "fire";
                jumpHeight = 11f;
                horizontalAcceleration = 10f;
                maxHorizontalVelocity = 4f;
                rb.gravityScale = 3f;
                maxJumps = 2;
                rb.mass = 1;
                animator.SetInteger("Element", 3);
                break;
            case "water":
                jumpHeight = 11f;
                maxHorizontalVelocity = 5f;
                rb.gravityScale = 3;
                horizontalAcceleration = 0.8f;
                currentElement = "water";
                maxJumps = 1;
                rb.mass = 1;
                animator.SetInteger("Element", 4);
                break;
        }
        wallGroundedLeft = false;
        wallGroundedRight = false;
        halfHeight = false;
    }
    void Update()
    {
        Debug.Log($"Animator found: {animator != null} | Element set to: {animator?.GetInteger("Element")}");
        if (fireDashingCounter > 0) fireDashingCounter--;
        if (rb.linearVelocityX > 0)
        {
            facingRight = true;
            spriteRenderer.flipX = false;
        }
        if (rb.linearVelocityX < 0)
        {
            facingRight = false;
            spriteRenderer.flipX = true;
        }
        if (untilDashStop == 0)
        {
            maxHorizontalVelocity -= 20;
            untilDashStop = -1;
        }
        if (untilDashStop > 0) untilDashStop--;
        float dt = Time.fixedDeltaTime;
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
                horizontalVelocity, 0f, 4 * dt);
        }
        grounded = Physics2D.Raycast(transform.position, -Vector3.up, GetComponent<Collider2D>().bounds.extents.y + 0.5f);
        if (currentElement == "air")
        {
            wallGroundedLeft = Physics2D.Raycast(transform.position, -Vector3.right, GetComponent<Collider2D>().bounds.extents.x + 0.1f) && !wallJumpedLeft;
            wallGroundedRight = Physics2D.Raycast(transform.position, -Vector3.left, GetComponent<Collider2D>().bounds.extents.x + 0.1f) && !wallJumpedRight;
            if (jumps == 2)
            {
                rb.gravityScale = 0.7f;
            }
            if (grounded) rb.gravityScale = 2;
        }
        if (halfHeight&&crouchCounter<=0)
        {
            if ((!Physics2D.Raycast(transform.position, -Vector3.down, GetComponent<Collider2D>().bounds.size.y * 2)))
            {
                transform.localScale = new Vector3(1, 1, 1);
                halfHeight = false;
                crouchCounter = -1;
            }
        }
        if (halfHeight && crouchCounter > 0) crouchCounter--;
        if (grounded)
        {
            dashesRemaining = 1;
            wallJumpedRight = false;
            wallJumpedLeft = false;
        }
        if (grounded && rb.linearVelocityY <= 0) jumps = 0;
        if (wallGroundedLeft || wallGroundedRight) jumps = 0;
        if (movement.y > 0 && jumps < maxJumps && prevMovementy <= 0)
        {
            if (wallGroundedLeft && !grounded)
            {
                rb.linearVelocityY = jumpHeight;
                horizontalVelocity += 10;
                wallJumpedLeft = true;
                wallJumpedRight = false;
            }
            else if (wallGroundedRight && !grounded)
            {
                rb.linearVelocityY = jumpHeight;
                horizontalVelocity -= 10;
                wallJumpedRight = true;
                wallJumpedLeft = false;
            }
            else if (jumps == 0) rb.linearVelocityY = jumpHeight;
            else if (jumps == 1 && currentElement == "air") rb.linearVelocityY = (2 * jumpHeight) / 5;
            else if (jumps == 1) rb.linearVelocityY = (4 * jumpHeight) / 5;
            jumps++;
        }
        prevMovementy = movement.y;
        // Limit the speed
        horizontalVelocity = Mathf.Clamp(horizontalVelocity, -1 * maxHorizontalVelocity, maxHorizontalVelocity);
        // Move the player in x
        rb.linearVelocityX = horizontalVelocity;
    }
}