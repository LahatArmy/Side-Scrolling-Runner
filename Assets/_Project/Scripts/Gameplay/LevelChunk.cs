using UnityEngine;

/// <summary>
/// Represents a level chunk prefab.
/// Contains obstacles, collectibles, and environmental elements.
/// </summary>
public class LevelChunk : MonoBehaviour
{
    [Header("Chunk Settings")]
    [SerializeField] private float chunkLength = 10f; // Length in world units
    [SerializeField] private float moveSpeed = 5f; // Speed at which chunk moves
    
    [Header("Difficulty")]
    [SerializeField] private int difficultyLevel = 1; // 1 = Easy, 5 = Hard
    
    [Header("References")]
    [SerializeField] private Transform startPoint; // Where chunk starts spawning
    [SerializeField] private Transform endPoint; // Where chunk ends
    
    [Header("Despawn Settings")]
    [SerializeField] private float despawnXPosition = -30f; // X position to despawn chunk (when out of view)
    
    private bool isActive = false;
    
    private void Awake()
    {
        // Auto-calculate chunk length if end point is set
        if (startPoint != null && endPoint != null)
        {
            chunkLength = Vector3.Distance(startPoint.position, endPoint.position);
        }
    }
    
    private void Update()
    {
        if (isActive)
        {
            MoveChunk();
            CheckDespawn();
        }
    }
    
    private void MoveChunk()
    {
        // Move chunk towards player (left on X-axis)
        transform.position += Vector3.left * moveSpeed * Time.deltaTime;
    }
    
    private void CheckDespawn()
    {
        // Check if chunk has moved past the despawn position
        if (transform.position.x < despawnXPosition)
        {
            Despawn();
        }
    }
    
    /// <summary>
    /// Activate the chunk to start moving (used when first spawned)
    /// </summary>
    public void Activate()
    {
        isActive = true;
        ResetChunk();
    }
    
    /// <summary>
    /// Resume chunk movement without resetting (used after pause/respawn)
    /// </summary>
    public void Resume()
    {
        isActive = true;
        Debug.Log($"LevelChunk: Chunk '{gameObject.name}' resumed");
    }
    
    /// <summary>
    /// Pause/deactivate the chunk
    /// </summary>
    public void Deactivate()
    {
        isActive = false;
        Debug.Log($"LevelChunk: Chunk '{gameObject.name}' deactivated");
    }
    
    /// <summary>
    /// Despawn the chunk when it goes out of view (can be overridden for pooling)
    /// </summary>
    public virtual void Despawn()
    {
        isActive = false;
        Debug.Log($"LevelChunk: Chunk '{gameObject.name}' moved out of view, destroying");
        Destroy(gameObject);
    }
    
    /// <summary>
    /// Reset chunk elements (obstacles, collectibles)
    /// </summary>
    private void ResetChunk()
    {
        // Reset all obstacles
        Obstacle[] obstacles = GetComponentsInChildren<Obstacle>();
        foreach (Obstacle obstacle in obstacles)
        {
            obstacle.ResetObstacle();
        }
        
        // Reset all collectibles
        Collectible[] collectibles = GetComponentsInChildren<Collectible>();
        foreach (Collectible collectible in collectibles)
        {
            collectible.ResetCollectible();
        }
    }
    
    /// <summary>
    /// Set the movement speed (for character speed scaling)
    /// </summary>
    public void SetMoveSpeed(float speed)
    {
        moveSpeed = speed;
    }
    
    // Getters
    public float GetChunkLength() => chunkLength;
    public int GetDifficultyLevel() => difficultyLevel;
    public bool IsActive() => isActive;
    
    private void OnDrawGizmos()
    {
        // Visualize chunk boundaries
        Gizmos.color = Color.cyan;
        
        if (startPoint != null && endPoint != null)
        {
            Gizmos.DrawLine(startPoint.position, endPoint.position);
            Gizmos.DrawWireSphere(startPoint.position, 0.5f);
            Gizmos.DrawWireSphere(endPoint.position, 0.5f);
        }
        else
        {
            // Draw default chunk length
            Vector3 start = transform.position;
            Vector3 end = transform.position + Vector3.right * chunkLength;
            Gizmos.DrawLine(start, end);
        }
    }
}

