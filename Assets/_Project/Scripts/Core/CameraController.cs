using UnityEngine;

/// <summary>
/// Simple camera controller for side-scrolling runner.
/// Camera is positioned to the side and follows player's Y-axis for jumps.
/// Position: (0, 4, -15)
/// Rotation: (0, 0, 0) - Simple side view
/// </summary>
public class CameraController : MonoBehaviour
{
    [Header("Target")]
    [SerializeField] private Transform playerTransform;
    
    [Header("Camera Position Settings")]
    [SerializeField] private float fixedX = 0f; // Fixed X position
    [SerializeField] private float fixedZ = -15f; // Fixed Z position (side view)
    [SerializeField] private float yOffset = 4f; // Height offset from player
    
    [Header("Follow Settings")]
    [SerializeField] private bool followPlayerY = true; // Follow player's vertical movement
    [SerializeField] private float smoothSpeed = 5f; // Smoothing for Y-axis follow
    [SerializeField] private float minY = 0f; // Minimum Y position
    [SerializeField] private float maxY = 10f; // Maximum Y position
    
    [Header("Out of Bounds Detection")]
    [SerializeField] private float maxXDistance = 3f; // Max distance player can be from X=0 before camera stops following
    [SerializeField] private float maxYDistance = 15f; // Max distance player can be from camera Y before stopping
    
    private float targetY;
    private bool isPlayerInBounds = true;
    
    private void Start()
    {
        // Set initial rotation (simple side view)
        transform.rotation = Quaternion.identity; // (0, 0, 0)
        
        // Initialize target Y
        if (playerTransform != null)
        {
            targetY = playerTransform.position.y + yOffset;
        }
        else
        {
            targetY = yOffset;
        }
        
        // Set initial camera position
        transform.position = new Vector3(fixedX, targetY, fixedZ);
    }
    
    private void LateUpdate()
    {
        UpdateCameraPosition();
    }
    
    private void UpdateCameraPosition()
    {
        // Check if player is within bounds
        if (playerTransform != null)
        {
            float playerXDistance = Mathf.Abs(playerTransform.position.x - fixedX);
            float playerYDistance = Mathf.Abs(playerTransform.position.y - (transform.position.y - yOffset));
            
            // Player is out of bounds if they're too far on X or Y axis
            isPlayerInBounds = playerXDistance <= maxXDistance && playerYDistance <= maxYDistance;
            
            // Also check if player transform is inactive (another indicator they're out of view)
            if (!playerTransform.gameObject.activeInHierarchy)
            {
                isPlayerInBounds = false;
            }
        }
        else
        {
            isPlayerInBounds = false;
        }
        
        // Only follow if player is in bounds
        if (followPlayerY && playerTransform != null && isPlayerInBounds)
        {
            targetY = playerTransform.position.y + yOffset;
            
            // Clamp Y position
            targetY = Mathf.Clamp(targetY, minY, maxY);
            
            // Smooth Y follow
            float smoothY = Mathf.Lerp(transform.position.y, targetY, Time.deltaTime * smoothSpeed);
            
            // Update camera position (X and Z stay fixed, only Y follows)
            transform.position = new Vector3(fixedX, smoothY, fixedZ);
        }
        // If player is out of bounds, camera stays at current position (no movement)
        
        // Keep rotation fixed at (0, 0, 0) - simple side view
        transform.rotation = Quaternion.identity;
    }
    
    /// <summary>
    /// Set the player target at runtime
    /// </summary>
    public void SetPlayer(Transform player)
    {
        playerTransform = player;
    }
    
    /// <summary>
    /// Get current camera position
    /// </summary>
    public Vector3 GetCameraPosition()
    {
        return transform.position;
    }
    
    /// <summary>
    /// Check if player is currently within camera bounds
    /// </summary>
    public bool IsPlayerInBounds()
    {
        return isPlayerInBounds;
    }
    
    private void OnDrawGizmos()
    {
        // Visualize the camera's position range
        Gizmos.color = Color.cyan;
        Vector3 camLineStart = new Vector3(fixedX, minY, fixedZ);
        Vector3 camLineEnd = new Vector3(fixedX, maxY, fixedZ);
        Gizmos.DrawLine(camLineStart, camLineEnd);
        
        // Draw a small sphere at the camera position
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, 0.5f);
        
        // If we have a player, draw a line to show the connection
        if (playerTransform != null)
        {
            Gizmos.color = Color.green;
            Gizmos.DrawLine(transform.position, playerTransform.position);
        }
    }
}
