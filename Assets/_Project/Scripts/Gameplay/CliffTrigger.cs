using UnityEngine;

/// <summary>
/// Trigger zone for cliff/gap detection.
/// When player enters, they fall and lose HP (unless invulnerable).
/// </summary>
public class CliffTrigger : MonoBehaviour
{
    [Header("Settings")]
    [SerializeField] private bool requiresGrounded = true; // Only trigger if player is on ground
    
    [Header("Visual")]
    [SerializeField] private Color gizmoColor = new Color(1f, 0.5f, 0f, 0.3f);
    
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            PlayerCollision playerCollision = other.GetComponent<PlayerCollision>();
            PlayerController playerController = other.GetComponent<PlayerController>();
            
            if (playerCollision != null)
            {
                // Check if player is grounded (not jumping over)
                if (requiresGrounded && playerController != null)
                {
                    if (!playerController.IsGrounded())
                    {
                        // Player is jumping over the gap - safe!
                        Debug.Log("CliffTrigger: Player jumped over gap!");
                        return;
                    }
                }
                
                // Player fell into the gap
                playerCollision.OnCliffFall();
                Debug.Log("CliffTrigger: Player fell into cliff!");
            }
        }
    }
    
    private void OnDrawGizmos()
    {
        // Visualize cliff trigger area
        Gizmos.color = gizmoColor;
        
        Collider col = GetComponent<Collider>();
        if (col != null)
        {
            if (col is BoxCollider)
            {
                BoxCollider box = col as BoxCollider;
                Gizmos.matrix = transform.localToWorldMatrix;
                Gizmos.DrawCube(box.center, box.size);
            }
            else
            {
                Gizmos.DrawWireCube(transform.position, Vector3.one);
            }
        }
    }
}

