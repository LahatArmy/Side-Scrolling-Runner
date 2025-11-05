using UnityEngine;

/// <summary>
/// Moves the initial/starting platform to create the treadmill effect.
/// This platform moves continuously and destroys itself when it goes off-screen.
/// </summary>
public class InitialPlatform : MonoBehaviour
{
    [Header("Movement Settings")]
    [SerializeField] private float moveSpeed = 10f;
    [SerializeField] private bool isMoving = false;
    
    [Header("Despawn Settings")]
    [SerializeField] private float despawnXPosition = -30f; // X position to destroy platform
    
    private void Update()
    {
        if (isMoving)
        {
            MovePlatform();
            CheckDespawn();
        }
    }
    
    private void MovePlatform()
    {
        // Move platform to the left (same as level chunks)
        transform.position += Vector3.left * moveSpeed * Time.deltaTime;
    }
    
    private void CheckDespawn()
    {
        // If platform moves too far left, destroy it
        if (transform.position.x < despawnXPosition)
        {
            Debug.Log("InitialPlatform: Moved out of view, destroying");
            Destroy(gameObject);
        }
    }
    
    /// <summary>
    /// Start moving the platform
    /// </summary>
    public void StartMoving()
    {
        isMoving = true;
        Debug.Log("InitialPlatform: Started moving");
    }
    
    /// <summary>
    /// Stop moving the platform
    /// </summary>
    public void StopMoving()
    {
        isMoving = false;
        Debug.Log("InitialPlatform: Stopped moving");
    }
    
    /// <summary>
    /// Set the movement speed (for character speed scaling)
    /// </summary>
    public void SetMoveSpeed(float speed)
    {
        moveSpeed = speed;
    }
    
    // Getters
    public float GetMoveSpeed() => moveSpeed;
    public bool IsMoving() => isMoving;
}

