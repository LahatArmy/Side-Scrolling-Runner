using UnityEngine;

/// <summary>
/// Controls player movement for side-scrolling runner.
/// Player's X position is locked (treadmill effect).
/// Player can jump and slide.
/// </summary>
[RequireComponent(typeof(CharacterController))]
public class PlayerController : MonoBehaviour
{
    [Header("Character Settings")]
    [SerializeField] private CharacterData characterData;
    
    [Header("Position Lock")]
    [SerializeField] private float lockedXPosition = 0f; // Player stays at X=0
    [SerializeField] private float lockedZPosition = 0f; // Player stays at Z=0
    
    [Header("Jump Settings")]
    [SerializeField] private float jumpHeight = 2f;
    [SerializeField] private float gravity = -20f;
    [SerializeField] private float groundCheckDistance = 0.2f;
    [SerializeField] private LayerMask groundLayer;
    [SerializeField] private float wallReleaseDuration = 0.15f; // Time to ignore wall clamp after jumping
    
    [Header("Cliff Detection")]
    [SerializeField] private float cliffYPosition = -5f; // Y position considered as "fell off cliff"
    
    [Header("Slide Settings")]
    [SerializeField] private float slideDuration = 0.5f;
    [SerializeField] private float slideYOffset = -0.7f; // How far down the player moves when sliding
    [SerializeField] private float normalControllerHeight = 2f; // Normal height
    [SerializeField] private float slideControllerHeight = 1f; // Height when sliding
    
    [Header("Animation")]
    [SerializeField] private Animator animator;
    
    [Header("Visual Effects")]
    [SerializeField] private ParticleSystem landVFX;
    [SerializeField] private ParticleSystem spawnVFX;
    
    // Components
    private CharacterController controller;
    
    // State
    private Vector3 velocity;
    private bool isGrounded;
    private bool isSliding;
    private float slideTimer;
    private float normalYPosition; // Store the normal Y position before sliding
    private float storedNormalControllerHeight; // Store the actual controller height
    private Vector3 storedNormalControllerCenter; // Store the actual controller center
    private Vector3 previousPosition; // Track previous frame position
    private float previousYPosition; // Track Y position to prevent wall step-up
    private bool hitWallThisFrame;
    private float wallReleaseTimer;
    
    // Cliff fall tracking
    private bool hasFallen = false;
    private PlayerCollision playerCollision;
    
    // Animation parameter hashes
    private int animIsRunning;
    private int animIsJumping;
    private int animIsSliding;
    private int animSpeed;
    
    private void Awake()
    {
        controller = GetComponent<CharacterController>();
        playerCollision = GetComponent<PlayerCollision>();
        
        // Configure CharacterController to prevent climbing walls
        if (controller != null)
        {
            controller.slopeLimit = 45f; // Only walk up slopes less than 45 degrees
            controller.stepOffset = 0f; // Zero step offset - completely blocks walls!
        }
        
        // Cache animation parameter hashes
        animIsRunning = Animator.StringToHash("IsRunning");
        animIsJumping = Animator.StringToHash("IsJumping");
        animIsSliding = Animator.StringToHash("IsSliding");
        animSpeed = Animator.StringToHash("Speed");
    }
    
    private void Start()
    {
        // Set initial position
        transform.position = new Vector3(lockedXPosition, transform.position.y, lockedZPosition);
        
        // Store and set normal controller properties
        if (controller != null)
        {
            storedNormalControllerHeight = controller.height;
            storedNormalControllerCenter = controller.center;
            
            // If normalControllerHeight is set, use it; otherwise keep the current height
            if (normalControllerHeight > 0)
            {
                controller.height = normalControllerHeight;
                storedNormalControllerHeight = normalControllerHeight;
            }
        }

        //PlaySpawnVFX();
        UpdateLandVFXState();
    }
    
    private void Update()
    {
        previousPosition = transform.position;
        previousYPosition = previousPosition.y;
        hitWallThisFrame = false;

        if (wallReleaseTimer > 0f)
        {
            wallReleaseTimer -= Time.deltaTime;
        }

        CheckGroundStatus();
        UpdateLandVFXState();
        CheckCliffFall();
        HandleSliding();
        ApplyGravity();
        LockPosition();
        UpdateAnimations();
    }
    
    private void CheckGroundStatus()
    {
        bool grounded = false;

        if (controller != null)
        {
            Bounds bounds = controller.bounds;
            Vector3 rayStart = bounds.center;
            float rayLength = bounds.extents.y + groundCheckDistance;

            grounded = Physics.Raycast(rayStart, Vector3.down, rayLength, groundLayer, QueryTriggerInteraction.Ignore);

            if (!grounded)
            {
                float sphereRadius = Mathf.Max(controller.radius * 0.9f, 0.05f);
                Vector3 sphereCenter = bounds.center - Vector3.up * (bounds.extents.y - sphereRadius);
                grounded = Physics.CheckSphere(sphereCenter, sphereRadius, groundLayer, QueryTriggerInteraction.Ignore);
            }

            if (!grounded && controller.isGrounded)
            {
                grounded = true;
            }
        }
        else
        {
            Vector3 rayStart = transform.position + Vector3.up * 0.1f;
            grounded = Physics.Raycast(rayStart, Vector3.down, groundCheckDistance + 0.1f, groundLayer, QueryTriggerInteraction.Ignore);
        }

        isGrounded = grounded;

        if (isGrounded && velocity.y < 0)
        {
            velocity.y = -2f; // Small downward force to keep grounded
        }
    }
    
    private void CheckCliffFall()
    {
        // Check if player has fallen below cliff Y position
        if (!hasFallen && transform.position.y < cliffYPosition)
        {
            hasFallen = true;
            OnFellOffCliff();
        }
    }
    
    private void OnFellOffCliff()
    {
        Debug.Log("PlayerController: Player fell off cliff!");
        
        // Notify collision handler to trigger damage and respawn
        if (playerCollision != null)
        {
            playerCollision.OnCliffFall();
        }
    }
    
    private void ApplyGravity()
    {
        // Apply gravity
        velocity.y += gravity * Time.deltaTime;
        
        // Move character (only Y axis, X and Z are locked)
        Vector3 move = velocity * Time.deltaTime;
        CollisionFlags collisionFlags = controller.Move(move);

        if ((collisionFlags & CollisionFlags.Below) != 0)
        {
            if (!isGrounded)
            {
                isGrounded = true;
            }

            if (velocity.y < 0f)
            {
                velocity.y = -2f;
            }
        }

        // Check for side collisions (walls)
        if ((collisionFlags & CollisionFlags.Sides) != 0)
        {
            hitWallThisFrame = true;
        }
        
        // Prevent creeping up vertical walls while grounded/falling
        if (hitWallThisFrame && velocity.y <= 0f && wallReleaseTimer <= 0f)
        {
            Vector3 clampedPosition = transform.position;
            clampedPosition.y = Mathf.Min(clampedPosition.y, previousYPosition);
            transform.position = clampedPosition;
        }
    }
    
    private void OnControllerColliderHit(ControllerColliderHit hit)
    {
        if (hit.collider == null || hit.collider.isTrigger) return;

        // Treat surfaces that are mostly vertical as walls
        float verticalDot = Vector3.Dot(hit.normal, Vector3.up);
        bool isWall = verticalDot < 0.35f;

        if (isWall)
        {
            hitWallThisFrame = true;
        }
    }

    private void PlaySpawnVFX()
    {
        if (spawnVFX == null) return;

        GameObject spawnObj = spawnVFX.gameObject;
        GameObject landObj = landVFX.gameObject;
        if (!spawnObj.activeSelf)
        {
            spawnObj.SetActive(true);
            landObj.SetActive(false);
        }

        spawnVFX.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        spawnVFX.Play();

        StartCoroutine(DisableVFXAfterPlay(spawnVFX));
    }

    private void UpdateLandVFXState()
    {
        if (landVFX == null) return;

        bool shouldBeActive = isGrounded;
        GameObject landObj = landVFX.gameObject;

        if (shouldBeActive)
        {
            if (!landObj.activeSelf)
            {
                landObj.SetActive(true);
            }

            if (!landVFX.isPlaying)
            {
                landVFX.Play();
            }
        }
        else
        {
            if (landVFX.isPlaying)
            {
                landVFX.Stop(true, ParticleSystemStopBehavior.StopEmitting);
            }

            if (landObj.activeSelf)
            {
                landObj.SetActive(false);
            }
        }
    }

    private void PlayVFX(ParticleSystem vfx)
    {
        if (vfx == null) return;

        GameObject vfxObject = vfx.gameObject;
        if (!vfxObject.activeSelf)
        {
            vfxObject.SetActive(true);
        }

        vfx.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        vfx.Play();
    }

    private System.Collections.IEnumerator DisableVFXAfterPlay(ParticleSystem vfx)
    {
        yield return new WaitForSeconds(playerCollision.respawnDelay);
        GameObject vfxObj = vfx.gameObject;
        if (vfxObj.activeSelf)
        {
            vfxObj.SetActive(false);
        }
    }

    private void LockPosition()
    {
        Vector3 currentPos = transform.position;

        float targetX = lockedXPosition;

        if (hitWallThisFrame && wallReleaseTimer <= 0f)
        {
            targetX = Mathf.Min(currentPos.x, lockedXPosition);
        }

        float targetZ = lockedZPosition;

        Vector3 offset = new Vector3(targetX - currentPos.x, 0f, targetZ - currentPos.z);

        if (offset.sqrMagnitude > 0f)
        {
            CollisionFlags horizontalFlags = controller.Move(offset);

            if ((horizontalFlags & CollisionFlags.Sides) != 0 && wallReleaseTimer <= 0f)
            {
                hitWallThisFrame = true;
            }
        }
    }
    
    private void HandleSliding()
    {
        if (isSliding)
        {
            slideTimer -= Time.deltaTime;
            
            if (slideTimer <= 0)
            {
                EndSlide();
            }
        }
    }
    
    /// <summary>
    /// Make the player jump
    /// </summary>
    public void Jump()
    {
        if (isGrounded && !isSliding)
        {
            float jumpVelocity = Mathf.Sqrt(jumpHeight * -2f * gravity);
            velocity.y = jumpVelocity;
            
            Debug.Log("Player: Jump!");

            wallReleaseTimer = wallReleaseDuration;
        }
    }
    
    /// <summary>
    /// Make the player slide
    /// </summary>
    public void Slide()
    {
        if (isGrounded && !isSliding && controller != null)
        {
            isSliding = true;
            slideTimer = slideDuration;
            
            // Store current Y position and move player down
            normalYPosition = transform.position.y;
            Vector3 slidePosition = transform.position;
            slidePosition.y += slideYOffset; // Move down by offset
            transform.position = slidePosition;
            
            // Adjust CharacterController height and center for sliding
            float heightDifference = storedNormalControllerHeight - slideControllerHeight;
            controller.height = slideControllerHeight;
            
            // Adjust center downward to keep the bottom of the collider at the same position
            Vector3 slideCenter = storedNormalControllerCenter;
            slideCenter.y += heightDifference * 0.5f;
            controller.center = slideCenter;
            
            Debug.Log("Player: Slide!");
        }
    }
    
    private void EndSlide()
    {
        isSliding = false;
        
        // Restore CharacterController height and center
        if (controller != null)
        {
            controller.height = storedNormalControllerHeight;
            controller.center = storedNormalControllerCenter;
        }
        
        // Restore Y position
        Vector3 normalPosition = transform.position;
        normalPosition.y = normalYPosition;
        transform.position = normalPosition;
    }
    
    private void UpdateAnimations()
    {
        if (animator == null) return;
        
        // Always running
        animator.SetBool(animIsRunning, true);
        
        // Set speed from character data
        float speed = characterData != null ? characterData.speed : 10f;
        animator.SetFloat(animSpeed, speed);
        
        // Jumping
        animator.SetBool(animIsJumping, !isGrounded);
        
        // Sliding
        animator.SetBool(animIsSliding, isSliding);
    }
    
    /// <summary>
    /// Initialize with character data
    /// </summary>
    public void Initialize(CharacterData data)
    {
        characterData = data;
    }
    
    /// <summary>
    /// Check if player is currently grounded
    /// </summary>
    public bool IsGrounded()
    {
        return isGrounded;
    }
    
    /// <summary>
    /// Check if player is currently sliding
    /// </summary>
    public bool IsSliding()
    {
        return isSliding;
    }
    
    /// <summary>
    /// Respawn player at safe position (called after falling)
    /// </summary>
    public void Respawn(Vector3 respawnPosition)
    {
        // CRITICAL: Disable CharacterController to teleport
        controller.enabled = false;
        
        // Reset position
        transform.position = respawnPosition;
        
        // Reset velocity
        velocity = Vector3.zero;
        
        // Reset fall flag
        hasFallen = false;
        
        // End slide if sliding
        if (isSliding)
        {
            EndSlide();
        }
        
        // Re-enable CharacterController
        controller.enabled = true;
        
        Debug.Log($"PlayerController: Respawned at {respawnPosition}");

        PlaySpawnVFX();
        UpdateLandVFXState();
    }
    
    private void OnDrawGizmos()
    {
        // Visualize ground check ray
        Gizmos.color = isGrounded ? Color.green : Color.red;
        Vector3 rayStart = transform.position + Vector3.up * 0.1f;
        Gizmos.DrawLine(rayStart, rayStart + Vector3.down * (groundCheckDistance + 0.1f));
        
        // Visualize cliff fall threshold (yellow line)
        Gizmos.color = Color.yellow;
        Vector3 cliffLineStart = transform.position + Vector3.left * 10f;
        Vector3 cliffLineEnd = transform.position + Vector3.right * 10f;
        cliffLineStart.y = cliffYPosition;
        cliffLineEnd.y = cliffYPosition;
        Gizmos.DrawLine(cliffLineStart, cliffLineEnd);
    }
}

