using UnityEngine;

// Reads player input and applies movement, jumping, and animation updates.
public class PlayerController : MonoBehaviour
{
    [Header("Movement Settings")]
    // Horizontal movement speed and upward force used for jumping.
    public float moveSpeed = 6f;
    public float jumpForce = 14.5f;

    [Header("Ground Check")]
    // Position, radius, and layer used to detect the ground below the player.
    public Transform groundCheck;
    public float groundCheckRadius = 0.2f;
    public LayerMask groundLayer;

    // Cached components used by movement and presentation.
    private Rigidbody2D rb;
    private Animator animator;
    private SpriteRenderer spriteRenderer;

    // Input values are stored between the render and physics updates.
    private float moveInput;
    private float joystickInput;
    private bool isGrounded;
    private bool jumpPressed;

    // Get the components used by this controller.
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    // Read player input and update visual state once per rendered frame.
    void Update()
    {
        // Prefer joystick input when it is active; otherwise use the keyboard.
        float keyboardInput = Input.GetAxisRaw("Horizontal");
        moveInput = Mathf.Abs(joystickInput) > 0.05f ? joystickInput : keyboardInput;

        // Face the character in the direction of horizontal movement.
        if (moveInput > 0.05f)
        {
            spriteRenderer.flipX = false;
        }
        else if (moveInput < -0.05f)
        {
            spriteRenderer.flipX = true;
        }

        // Store a jump request so the physics update can apply it.
        if (Input.GetButtonDown("Jump") || Input.GetKeyDown(KeyCode.W) || Input.GetKeyDown(KeyCode.UpArrow))
        {
            jumpPressed = true;
        }

        UpdateAnimations();
    }

    // Apply physics-based movement on the fixed update interval.
    void FixedUpdate()
    {
        // Check whether the ground probe overlaps the configured ground layer.
        if (groundCheck != null)
        {
            isGrounded = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer);
        }

        // Set horizontal velocity while preserving the current vertical velocity.
        rb.velocity = new Vector2(moveInput * moveSpeed, rb.velocity.y);

        // Jump only when requested and grounded, then play the optional sound.
        if (jumpPressed && isGrounded)
        {
            rb.velocity = new Vector2(rb.velocity.x, jumpForce);
            if (SoundManager.Instance != null)
            {
                SoundManager.Instance.PlayJump();
            }
        }

        // Consume the request so a single press triggers only one jump.
        jumpPressed = false;
    }

    // Receive horizontal movement input from the mobile joystick.
    public void SetJoystickInput(float horizontal)
    {
        joystickInput = horizontal;
    }

    // Receive a jump request from a mobile control.
    public void OnJumpButton()
    {
        jumpPressed = true;
    }

    // Send movement, grounded, and vertical-speed values to the animator.
    private void UpdateAnimations()
    {
        if (animator == null) return;

        animator.SetFloat("Speed", Mathf.Abs(moveInput));
        animator.SetBool("IsGrounded", isGrounded);
        animator.SetFloat("yVelocity", rb.velocity.y);
    }

    // Draw the ground probe in the Scene view when this object is selected.
    private void OnDrawGizmosSelected()
    {
        if (groundCheck != null)
        {
            Gizmos.color = Color.green;
            Gizmos.DrawWireSphere(groundCheck.position, groundCheckRadius);
        }
    }
}
