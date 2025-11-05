using UnityEngine;

/// <summary>
/// Base class for obstacles in the runner game.
/// Obstacles can require jumping over or sliding under.
/// </summary>
public class Obstacle : MonoBehaviour
{
    [Header("Obstacle Type")]
    [SerializeField] private ObstacleType obstacleType;
    
    [Header("Damage")]
    [SerializeField] private int damageAmount = 1;
    
    [Header("Visual Feedback")]
    [SerializeField] private Color gizmoColor = Color.red;
    
    private bool hasHitPlayer = false; // Prevent multiple hits
    
    private void OnTriggerEnter(Collider other)
    {
        if (hasHitPlayer) return;
        
        // Check if collided with player
        if (other.CompareTag("Player"))
        {
            PlayerCollision playerCollision = other.GetComponent<PlayerCollision>();
            
            if (playerCollision != null)
            {
                playerCollision.OnObstacleHit(this);
                hasHitPlayer = true;
                Debug.Log($"Obstacle: Player hit {obstacleType} obstacle!");
            }
        }
    }
    
    public ObstacleType GetObstacleType()
    {
        return obstacleType;
    }
    
    public int GetDamageAmount()
    {
        return damageAmount;
    }
    
    /// <summary>
    /// Reset the obstacle (used when recycling)
    /// </summary>
    public void ResetObstacle()
    {
        hasHitPlayer = false;
    }
    
    private void OnDrawGizmos()
    {
        // Visualize obstacle in editor
        Gizmos.color = gizmoColor;
        Gizmos.DrawWireCube(transform.position, transform.localScale);
    }
}

/// <summary>
/// Types of obstacles
/// </summary>
public enum ObstacleType
{
    JumpOver,   // Low obstacle - player must jump
    SlideUnder  // High obstacle - player must slide
}

