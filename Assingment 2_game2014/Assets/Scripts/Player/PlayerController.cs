using UnityEngine;

namespace CyberBotEscape.Player
{
    // This script moves the player and lets it jump
    [RequireComponent(typeof(Rigidbody2D))]
    public class PlayerController : MonoBehaviour
    {
        [Header("Movement")]
        // How fast the player moves left and right
        [SerializeField] private float moveSpeed = 6f;
        // How strong the player's jump is
        [SerializeField] private float jumpForce = 12f;

        [Header("Ground Check")]
        // The empty object that marks where the ground check is
        [SerializeField] private Transform groundCheck;
        // The size of the circle used to check for the ground
        [SerializeField] private float groundCheckRadius = 0.2f;
        // Which layers should count as ground
        [SerializeField] private LayerMask groundLayer = ~0;

        [Header("Mobile Touch Controls (Optional)")]
        // The on-screen buttons used for mobile controls
        [SerializeField] private TouchButton leftButton;
        [SerializeField] private TouchButton rightButton;
        [SerializeField] private TouchButton jumpButton;
        [SerializeField] private TouchButton shootButton;

        [Header("Shooting")]
        // Prefab spawned when the player shoots
        [SerializeField] private GameObject projectilePrefab;
        // Optional spawn point for projectiles
        [SerializeField] private Transform firePoint;
        // Minimum seconds between shots
        [SerializeField] private float fireCooldown = 0.25f;

        // These variables store the Rigidbody and the player's current input
        private Rigidbody2D rb;
        private SpriteRenderer spriteRenderer;
        private float moveInput;
        private int facingDirection = 1;
        private float nextFireTime;
        private bool isGrounded;
        private bool wasJumpPressed;

        private void Awake()
        {
            // Get the Rigidbody2D attached to this player
            rb = GetComponent<Rigidbody2D>();
            spriteRenderer = GetComponent<SpriteRenderer>();
            // Stop the player from rotating sideways or falling over
            rb.freezeRotation = true;
        }

        private void Update()
        {
            // Combine touch input with keyboard input
            float touchMove = 0f;
            // A left touch makes the player move in the negative direction
            if (leftButton != null && leftButton.IsPressed) touchMove -= 1f;
            // A right touch makes the player move in the positive direction
            if (rightButton != null && rightButton.IsPressed) touchMove += 1f;

            // Get keyboard movement from the arrow keys or A and D keys
            float keyMove = Input.GetAxisRaw("Horizontal");
            moveInput = touchMove != 0f ? touchMove : keyMove;

            // Update facing direction based on movement
            if (moveInput > 0.01f)
            {
                facingDirection = 1;
                if (spriteRenderer != null) spriteRenderer.flipX = false;
            }
            else if (moveInput < -0.01f)
            {
                facingDirection = -1;
                if (spriteRenderer != null) spriteRenderer.flipX = true;
            }

            // Choose the ground check position
            Vector2 checkPos = groundCheck != null
                ? (Vector2)groundCheck.position
                : (Vector2)transform.position + Vector2.down * 0.5f;

            // Check if the player is currently touching the ground
            isGrounded = CheckGrounded(checkPos);

            // Check if the jump button was just pressed
            bool touchJumpNow = jumpButton != null && jumpButton.IsPressed;
            bool touchJumpTriggered = touchJumpNow && !wasJumpPressed;
            wasJumpPressed = touchJumpNow;

            // Check the Space, W, or Up Arrow jump keys
            bool keyJumpTriggered = Input.GetButtonDown("Jump") || Input.GetKeyDown(KeyCode.W) || Input.GetKeyDown(KeyCode.UpArrow);

            // Only jump if the player is on the ground
            if ((touchJumpTriggered || keyJumpTriggered) && isGrounded)
            {
                Jump();
            }

            // Shoot in the direction the player is facing when pressing E or the shoot touch button
            bool touchShoot = shootButton != null && shootButton.IsPressed;
            if ((Input.GetKeyDown(KeyCode.E) || touchShoot) && Time.time >= nextFireTime)
            {
                Shoot();
            }
        }

        private void FixedUpdate()
        {
            // Move the player with physics instead of changing its position directly
            rb.velocity = new Vector2(moveInput * moveSpeed, rb.velocity.y);
        }

        // Give the player upward velocity to make it jump
        private void Jump()
        {
            rb.velocity = new Vector2(rb.velocity.x, jumpForce);
        }

        // Assign mobile touch buttons at runtime
        public void SetTouchControls(TouchButton left, TouchButton right, TouchButton jump, TouchButton shoot)
        {
            leftButton = left;
            rightButton = right;
            jumpButton = jump;
            shootButton = shoot;
        }

        // Spawn a projectile moving in the direction the player is facing
        private void Shoot()
        {
            if (projectilePrefab == null) return;

            nextFireTime = Time.time + fireCooldown;
            Vector3 spawnPos = firePoint != null
                ? firePoint.position
                : transform.position + Vector3.right * facingDirection * 0.6f;

            GameObject obj = Instantiate(projectilePrefab, spawnPos, Quaternion.identity);
            Projectile projectile = obj.GetComponent<Projectile>();
            if (projectile != null)
            {
                projectile.Initialize(new Vector2(facingDirection, 0f), gameObject);
            }
        }

        // Check for colliders inside the ground check circle
        private bool CheckGrounded(Vector2 checkPos)
        {
            Collider2D[] hits = Physics2D.OverlapCircleAll(checkPos, groundCheckRadius, groundLayer);
            for (int i = 0; i < hits.Length; i++)
            {
                // Ignore this player and anything marked as a trigger
                if (hits[i].gameObject != gameObject && !hits[i].isTrigger)
                {
                    return true;
                }
            }
            return false;
        }

        private void OnDrawGizmosSelected()
        {
            // Find the ground check position so the circle can be shown
            Vector2 checkPos = groundCheck != null
                ? (Vector2)groundCheck.position
                : (Vector2)transform.position + Vector2.down * 0.5f;

            Gizmos.color = Color.green;
            Gizmos.DrawWireSphere(checkPos, groundCheckRadius);
        }
    }
}
