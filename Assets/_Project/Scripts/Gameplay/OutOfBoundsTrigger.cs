using UnityEngine;

/// <summary>
/// Safety net trigger placed behind the player.
/// Catches player if they get pushed out of view by obstacles.
/// </summary>
public class OutOfBoundsTrigger : MonoBehaviour
{
    [Header("Settings")]
    [SerializeField] private float xPosition = -5f; // Position behind player
    [SerializeField] private float height = 20f;
    [SerializeField] private float depth = 10f;
    
    [Header("Visual")]
    [SerializeField] private Color gizmoColor = new Color(1f, 0f, 0f, 0.3f);
    
    private void Start()
    {
        SetupTrigger();
    }
    
    private void SetupTrigger()
    {
        // Position the trigger
        transform.position = new Vector3(xPosition, height / 2f, 0);
        
        // Setup box collider
        BoxCollider boxCollider = GetComponent<BoxCollider>();
        if (boxCollider == null)
        {
            boxCollider = gameObject.AddComponent<BoxCollider>();
        }
        
        boxCollider.isTrigger = true;
        boxCollider.size = new Vector3(1f, height, depth);
    }
    
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            PlayerCollision playerCollision = other.GetComponent<PlayerCollision>();
            
            if (playerCollision != null)
            {
                playerCollision.OnPushedOutOfView();
                Debug.Log("OutOfBoundsTrigger: Player pushed out of view!");
                
                // Respawn player at safe position
                RespawnPlayer(other.transform);
            }
        }
    }
    
    private void RespawnPlayer(Transform playerTransform)
    {
        // Move player back to safe zone
        Vector3 safePosition = new Vector3(0f, 2f, 0f); // Safe spawn position
        playerTransform.position = safePosition;
        
        // Pause game for respawn
        if (GameManager.Instance != null)
        {
            GameManager.Instance.PauseGame();
        }
        
        Debug.Log("OutOfBoundsTrigger: Player respawned at safe position");
    }
    
    private void OnDrawGizmos()
    {
        // Visualize out of bounds trigger
        Gizmos.color = gizmoColor;
        Gizmos.DrawCube(new Vector3(xPosition, height / 2f, 0), new Vector3(1f, height, depth));
    }
}

