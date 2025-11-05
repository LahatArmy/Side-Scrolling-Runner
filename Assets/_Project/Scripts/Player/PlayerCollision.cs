using UnityEngine;

/// <summary>
/// Handles player collision detection with obstacles, collectibles, and triggers.
/// </summary>
[RequireComponent(typeof(PlayerState))]
[RequireComponent(typeof(PlayerController))]
public class PlayerCollision : MonoBehaviour
{
    [Header("Visual Feedback")]
    [SerializeField] private float hitFlashDuration = 0.2f;
    [SerializeField] private int flashCount = 5;
    [Header("Invincibility Feedback")]
    [SerializeField, Range(0f, 1f)] private float invincibilityBlinkAlpha = 0.2f;
    [SerializeField] private float invincibilityBlinkInterval = 0.15f;
    
    [Header("Respawn Settings")]
    [SerializeField] private Vector3 respawnPosition = new Vector3(0, 1, 0);
    public float respawnDelay = 1f; // Delay before respawning

    [Header("Skill Integration")]
    [SerializeField] private SkillManager skillManager;
    
    private PlayerState playerState;
    private PlayerController playerController;
    private Renderer playerRenderer;
    private LevelManager levelManager;
    
    // Flash effect
    private bool isFlashing = false;
    private float flashTimer;
    private int currentFlashCount;
    private Color originalColor;
    private bool isInvincibilityBlinking = false;
    private float invincibilityBlinkTimer;
    private bool invincibilityBlinkState;
    
    // Respawn tracking
    private bool isRespawning = false;
    private float respawnTimer;
    
    private void Awake()
    {
        playerState = GetComponent<PlayerState>();
        playerController = GetComponent<PlayerController>();
        playerRenderer = GetComponentInChildren<Renderer>();
        
        if (playerRenderer != null)
        {
            originalColor = playerRenderer.material.color;
        }

        if (skillManager == null)
        {
            skillManager = GetComponent<SkillManager>();

            if (skillManager == null)
            {
#if UNITY_2023_1_OR_NEWER
                skillManager = FindFirstObjectByType<SkillManager>();
#else
                skillManager = FindObjectOfType<SkillManager>();
#endif
            }
        }
    }
    
    private void Start()
    {
        // Find LevelManager in scene
#if UNITY_2023_1_OR_NEWER
        levelManager = FindFirstObjectByType<LevelManager>();
#else
        levelManager = FindObjectOfType<LevelManager>();
#endif
        
        if (levelManager == null)
        {
            Debug.LogWarning("PlayerCollision: LevelManager not found in scene!");
        }
    }
    
    private void OnEnable()
    {
        if (playerState == null)
        {
            playerState = GetComponent<PlayerState>();
        }

        if (playerState != null)
        {
            playerState.OnInvincibilityStarted += StartInvincibilityBlink;
            playerState.OnInvincibilityEnded += StopInvincibilityBlink;
        }
    }

    private void OnDisable()
    {
        if (playerState != null)
        {
            playerState.OnInvincibilityStarted -= StartInvincibilityBlink;
            playerState.OnInvincibilityEnded -= StopInvincibilityBlink;
        }

        StopInvincibilityBlink();
    }

    private void Update()
    {
        HandleFlashEffect();
        HandleInvincibilityBlink();
        HandleRespawn();
    }
    
    /// <summary>
    /// Called when player hits an obstacle
    /// </summary>
    public void OnObstacleHit(Obstacle obstacle)
    {
        if (playerState == null) return;
        
        // Check if player is invincible
        if (playerState.IsInvincible())
        {
            Debug.Log("PlayerCollision: Hit blocked by invincibility!");
            return;
        }
        
        ObstacleType obstacleType = obstacle.GetObstacleType();
        
        // Check if player avoided the obstacle correctly
        bool isAvoided = false;
        
        if (obstacleType == ObstacleType.JumpOver)
        {
            // Player should be in the air (jumping) to avoid
            isAvoided = !playerController.IsGrounded();
        }
        else if (obstacleType == ObstacleType.SlideUnder)
        {
            // Player should be sliding to avoid
            isAvoided = playerController.IsSliding();
        }
        
        if (isAvoided)
        {
            Debug.Log($"PlayerCollision: Successfully avoided {obstacleType} obstacle!");
            return;
        }

        if (skillManager != null && skillManager.HasShield() && skillManager.ConsumeShield())
        {
            Debug.Log("PlayerCollision: Shield absorbed the obstacle hit!");
            return;
        }
        
        // Player failed to avoid - take damage
        Debug.Log($"PlayerCollision: Failed to avoid {obstacleType} obstacle! Taking damage.");
        playerState.TakeDamage();
        StartFlashEffect();
    }
    
    /// <summary>
    /// Called when player collects a coin
    /// </summary>
    public void OnCoinCollected()
    {
        if (playerState != null)
        {
            playerState.CollectCoin();
        }
    }
    
    /// <summary>
    /// Called when player collects a special item
    /// </summary>
    public void OnSpecialItemCollected()
    {
        if (playerState != null)
        {
            playerState.CollectSpecialItem();
        }
    }
    
    /// <summary>
    /// Called when player falls off a cliff
    /// </summary>
    public void OnCliffFall()
    {
        if (playerState != null && !playerState.IsInvincible() && !isRespawning)
        {
            Debug.Log("PlayerCollision: Fell off cliff!");
            playerState.TakeDamage();
            StartRespawn();
        }
    }
    
    /// <summary>
    /// Called when player is pushed out of view
    /// </summary>
    public void OnPushedOutOfView()
    {
        if (playerState != null && !playerState.IsInvincible() && !isRespawning)
        {
            Debug.Log("PlayerCollision: Pushed out of view!");
            playerState.TakeDamage();
            StartRespawn();
        }
    }
    
    private void StartRespawn()
    {
        if (isRespawning) return;
        
        isRespawning = true;
        respawnTimer = respawnDelay;
        
        // Pause level movement
        if (levelManager != null)
        {
            levelManager.PauseLevel();
            Debug.Log("PlayerCollision: Level paused for respawn");
        }
        
        // Start flash effect
        StartFlashEffect();
    }
    
    private void HandleRespawn()
    {
        if (!isRespawning) return;
        
        respawnTimer -= Time.deltaTime;
        
        if (respawnTimer <= 0f)
        {
            // Respawn player
            if (playerController != null)
            {
                playerController.Respawn(respawnPosition);
            }
            else
            {
                Debug.LogError("PlayerCollision: PlayerController is null during respawn!");
            }
            
            // Resume level movement
            if (levelManager != null)
            {
                levelManager.ResumeLevel();
                Debug.Log("PlayerCollision: Level resumed after respawn");
            }
            else
            {
                Debug.LogError("PlayerCollision: LevelManager is null! Cannot resume level movement!");
            }
            
            isRespawning = false;
        }
    }
    
    private void StartFlashEffect()
    {
        isFlashing = true;
        flashTimer = 0f;
        currentFlashCount = 0;
    }
    
    private void HandleFlashEffect()
    {
        if (!isFlashing || playerRenderer == null) return;
        
        flashTimer += Time.deltaTime;
        
        float flashInterval = hitFlashDuration / flashCount;
        int targetFlashCount = Mathf.FloorToInt(flashTimer / flashInterval);
        
        if (targetFlashCount > currentFlashCount)
        {
            currentFlashCount = targetFlashCount;
            
            // Toggle color
            if (currentFlashCount % 2 == 0)
            {
                playerRenderer.material.color = originalColor;
            }
            else
            {
                playerRenderer.material.color = Color.red;
            }
            
            if (currentFlashCount >= flashCount)
            {
                isFlashing = false;
                playerRenderer.material.color = originalColor;
            }
        }
    }

    private void StartInvincibilityBlink()
    {
        isInvincibilityBlinking = playerRenderer != null;

        if (!isInvincibilityBlinking) return;

        invincibilityBlinkTimer = 0f;
        invincibilityBlinkState = false;

        if (!isFlashing)
        {
            playerRenderer.material.color = GetInvincibilityTransparentColor();
            invincibilityBlinkState = true;
        }
    }

    private void StopInvincibilityBlink()
    {
        isInvincibilityBlinking = false;

        if (playerRenderer == null) return;

        invincibilityBlinkState = false;

        if (!isFlashing)
        {
            playerRenderer.material.color = originalColor;
        }
    }

    private void HandleInvincibilityBlink()
    {
        if (!isInvincibilityBlinking || playerRenderer == null || isFlashing) return;

        invincibilityBlinkTimer += Time.deltaTime;

        if (invincibilityBlinkTimer >= invincibilityBlinkInterval)
        {
            invincibilityBlinkTimer = 0f;
            invincibilityBlinkState = !invincibilityBlinkState;
            playerRenderer.material.color = invincibilityBlinkState ? GetInvincibilityTransparentColor() : originalColor;
        }
    }

    private Color GetInvincibilityTransparentColor()
    {
        Color blinkColor = originalColor;
        blinkColor.a = Mathf.Clamp01(invincibilityBlinkAlpha);
        return blinkColor;
    }
    
    private void OnTriggerEnter(Collider other)
    {
        // Handle collectibles
        if (other.CompareTag("Coin"))
        {
            Collectible coin = other.GetComponent<Collectible>();
            if (coin != null)
            {
                coin.Collect();
                OnCoinCollected();
            }
        }
        else if (other.CompareTag("SpecialItem"))
        {
            Collectible item = other.GetComponent<Collectible>();
            if (item != null)
            {
                item.Collect();
                OnSpecialItemCollected();
            }
        }
        else if (other.CompareTag("Cliff"))
        {
            OnCliffFall();
        }
        else if (other.CompareTag("OutOfBounds"))
        {
            OnPushedOutOfView();
        }
    }
}

