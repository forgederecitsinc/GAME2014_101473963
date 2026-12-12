using System;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using CyberBotEscape.Core;

namespace CyberBotEscape.Player
{
    // This script controls the player's movement, jumping, shooting, health, and hazards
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

        [Header("Health & Fall")]
        // Brief invulnerability time after taking damage
        [SerializeField] private float invulnerabilityDuration = 1f;
        // Knockback applied when hit by an enemy or hazard
        [SerializeField] private Vector2 knockbackForce = new Vector2(5f, 6f);
        // Y position below which the player falls out of the level
        [SerializeField] private float fallThresholdY = -12f;

        // These variables store the Rigidbody and the player's current input
        private Rigidbody2D rb;
        // The SpriteRenderer lets the script flip and change the player sprite
        private SpriteRenderer spriteRenderer;
        private Animator animator;
        // Store the player's normal color so it can be restored after damage
        private Color baseColor = Color.white;
        private float moveInput;
        // The player starts facing right
        private int facingDirection = 1;
        // Prevent shots from firing faster than the cooldown
        private float nextFireTime;
        private float rapidFireUntil;
        // The game ignores damage until this time is reached
        private float invulnerableUntil;
        // Used as a backup health value when no GameManager is present
        [SerializeField] private int localMaxHealth = 100;
        private int localHealth;

        // Let other scripts read the player's current health
        public int LocalHealth => localHealth;
        // Let other scripts read the player's maximum health
        public int LocalMaxHealth => localMaxHealth;
        // Send a message whenever the player's health changes
        public event Action<int, int> OnHealthChanged;
        // Prevent fall damage or Game Over from being handled more than once
        private bool hasFallen;
        private bool isGrounded;
        // Tracks the jump button between frames
        private bool wasJumpPressed;
        private bool wasGrounded;
        private Vector3 baseScale;

        private int maxJumps = 2;
        private int jumpsRemaining;

        private void Awake()
        {
            baseScale = transform.localScale;
            // Set the health when the player first loads into the level
            localHealth = localMaxHealth;
            // Get the Rigidbody2D attached to this player
            rb = GetComponent<Rigidbody2D>();
            spriteRenderer = GetComponent<SpriteRenderer>();
            animator = GetComponent<Animator>();
            if (spriteRenderer != null)
            {
                baseColor = spriteRenderer.color;
            }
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

            //jump once when in air
            if (isGrounded && rb.velocity.y <= 0.01f)
            {
                jumpsRemaining = maxJumps;
            }
            else if ((touchJumpTriggered || keyJumpTriggered) && jumpsRemaining > 0)
            {
                Jump();
                jumpsRemaining--;
            }

            // Shoot in the direction the player is facing when pressing E or the shoot touch button
            bool touchShoot = shootButton != null && shootButton.IsPressed;
            if ((Input.GetKeyDown(KeyCode.E) || touchShoot) && Time.time >= nextFireTime)
            {
                Shoot();
            }

            // Trigger Game Over if the player falls below the level
            if (!hasFallen && transform.position.y < fallThresholdY)
            {
                hasFallen = true;
                HandleOutOfBounds();
            }

            UpdateAnimation();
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
            transform.localScale = new Vector3(baseScale.x * 0.85f, baseScale.y * 1.18f, baseScale.z);
            SoundManager.Instance?.PlayJump();
        }

        // Update Animator parameters or fallback squash-and-stretch animation
        private void UpdateAnimation()
        {
            if (animator != null && animator.runtimeAnimatorController != null)
            {
                animator.SetFloat("Speed", Mathf.Abs(moveInput));
                animator.SetBool("IsGrounded", isGrounded);
                animator.SetFloat("VelocityY", rb.velocity.y);
                return;
            }

            if (isGrounded && !wasGrounded)
            {
                // Brief landing squash
                transform.localScale = new Vector3(baseScale.x * 1.18f, baseScale.y * 0.82f, baseScale.z);
            }
            wasGrounded = isGrounded;

            Vector3 targetScale;
            if (!isGrounded)
            {
                targetScale = rb.velocity.y >= 0f
                    ? new Vector3(baseScale.x * 0.88f, baseScale.y * 1.15f, baseScale.z)
                    : new Vector3(baseScale.x * 1.06f, baseScale.y * 0.94f, baseScale.z);
            }
            else if (Mathf.Abs(moveInput) > 0.01f)
            {
                float runPulse = Mathf.Sin(Time.time * 14f) * 0.08f;
                targetScale = new Vector3(baseScale.x + runPulse, baseScale.y - runPulse, baseScale.z);
            }
            else
            {
                float idlePulse = Mathf.Sin(Time.time * 3f) * 0.03f;
                targetScale = new Vector3(baseScale.x + idlePulse, baseScale.y - idlePulse, baseScale.z);
            }

            transform.localScale = Vector3.Lerp(transform.localScale, targetScale, Time.deltaTime * 12f);
        }

        // Assign mobile touch buttons at runtime
        public void SetTouchControls(TouchButton left, TouchButton right, TouchButton jump, TouchButton shoot)
        {
            leftButton = left;
            rightButton = right;
            jumpButton = jump;
            shootButton = shoot;
        }

        // Apply damage, knockback, and brief invulnerability when hit
        public void TakeDamage(int amount, Vector2 sourcePosition, bool applyKnockback = true, bool ignoreInvulnerability = false)
        {
            if (amount <= 0 || (!ignoreInvulnerability && Time.time < invulnerableUntil)) return;

            if (!ignoreInvulnerability)
            {
                invulnerableUntil = Time.time + invulnerabilityDuration;
            }

            if (applyKnockback)
            {
                float pushDir = transform.position.x >= sourcePosition.x ? 1f : -1f;
                rb.velocity = new Vector2(pushDir * knockbackForce.x, knockbackForce.y);
            }

            SoundManager.Instance?.PlayHit();

            if (spriteRenderer != null)
            {
                StopAllCoroutines();
                StartCoroutine(FlashHit());
            }

            if (GameManager.Instance != null)
            {
                GameManager.Instance.DamagePlayer(amount);
            }
            else
            {
                localHealth = Mathf.Max(0, localHealth - amount);
                OnHealthChanged?.Invoke(localHealth, localMaxHealth);
                if (localHealth == 0)
                {
                    SceneManager.LoadScene(SceneManager.GetActiveScene().name);
                }
            }
        }

        // Restore player health from pickups
        public void Heal(int amount)
        {
            if (amount <= 0) return;

            if (GameManager.Instance != null)
            {
                GameManager.Instance.HealPlayer(amount);
            }
            else
            {
                localHealth = Mathf.Min(localMaxHealth, localHealth + amount);
                OnHealthChanged?.Invoke(localHealth, localMaxHealth);
            }
        }

        // Instantly defeat the player (used by lethal hazards like spikes)
        public void Kill()
        {
            SoundManager.Instance?.PlayExplosion();
            if (GameManager.Instance != null)
            {
                GameManager.Instance.DamagePlayer(GameManager.Instance.MaxHealth);
            }
            else
            {
                localHealth = 0;
                OnHealthChanged?.Invoke(localHealth, localMaxHealth);
                SceneManager.LoadScene(SceneManager.GetActiveScene().name);
            }
        }

        private void HandleOutOfBounds()
        {
            // End the level as a loss when no GameManager is needed
            if (GameManager.Instance != null)
            {
                GameManager.Instance.EndLevel(false);
            }
            else
            {
                // Reload the level if the GameManager is missing
                SceneManager.LoadScene(SceneManager.GetActiveScene().name);
            }
        }

        // Change the sprite color briefly to show that the player was hit
        private IEnumerator FlashHit()
        {
            spriteRenderer.color = Color.red;
            yield return new WaitForSeconds(0.15f);
            spriteRenderer.color = baseColor;
        }

        // Temporarily halves fire cooldown from a rapid-fire pickup
        public void ActivateRapidFire(float duration)
        {
            rapidFireUntil = Mathf.Max(rapidFireUntil, Time.time + duration);
        }

        // Spawn a projectile moving in the direction the player is facing
        private void Shoot()
        {
            if (projectilePrefab == null) return;

            float cooldown = Time.time < rapidFireUntil ? fireCooldown * 0.4f : fireCooldown;
            nextFireTime = Time.time + cooldown;
            Vector3 spawnPos = firePoint != null
                ? firePoint.position
                : transform.position + Vector3.right * facingDirection * 0.6f;

            GameObject obj = Instantiate(projectilePrefab, spawnPos, Quaternion.identity);
            Projectile projectile = obj.GetComponent<Projectile>();
            if (projectile != null)
            {
                projectile.Initialize(new Vector2(facingDirection, 0f), gameObject);
            }
            SoundManager.Instance?.PlayShoot();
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
