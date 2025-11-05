using UnityEngine;

/// <summary>
/// Base class for collectible items (coins, special items).
/// </summary>
public class Collectible : MonoBehaviour
{
    [Header("Collectible Type")]
    [SerializeField] private CollectibleType collectibleType;
    
    [Header("Visual Settings")]
    [SerializeField] private float rotationSpeed = 100f;
    [SerializeField] private bool rotateOnY = true;
    
    [Header("Effects")]
    [SerializeField] private GameObject collectVFX;
    [SerializeField] private AudioClip collectSFX;
    
    private bool isCollected = false;
    
    private void Update()
    {
        // Rotate collectible for visual effect
        if (rotateOnY && !isCollected)
        {
            transform.Rotate(Vector3.up, rotationSpeed * Time.deltaTime);
        }
    }
    
    /// <summary>
    /// Collect this item
    /// </summary>
    public void Collect()
    {
        if (isCollected) return;
        
        isCollected = true;
        
        Debug.Log($"Collectible: {collectibleType} collected!");
        
        // Play VFX
        if (collectVFX != null)
        {
            Instantiate(collectVFX, transform.position, Quaternion.identity);
        }
        
        // Play SFX
        if (collectSFX != null)
        {
            AudioSource.PlayClipAtPoint(collectSFX, transform.position);
        }
        
        // Disable visuals (handle child renderers too)
        Renderer[] renderers = GetComponentsInChildren<Renderer>();
        foreach (Renderer renderer in renderers)
        {
            renderer.enabled = false;
        }
        
        // Disable colliders (handle child colliders too)
        Collider[] colliders = GetComponentsInChildren<Collider>();
        foreach (Collider collider in colliders)
        {
            collider.enabled = false;
        }
        
        // Destroy after a short delay (for VFX/SFX to play)
        Destroy(gameObject, 1f);
    }
    
    /// <summary>
    /// Reset collectible (for object pooling)
    /// </summary>
    public void ResetCollectible()
    {
        isCollected = false;
        
        // Re-enable visuals
        Renderer[] renderers = GetComponentsInChildren<Renderer>();
        foreach (Renderer renderer in renderers)
        {
            renderer.enabled = true;
        }
        
        // Re-enable colliders
        Collider[] colliders = GetComponentsInChildren<Collider>();
        foreach (Collider collider in colliders)
        {
            collider.enabled = true;
        }
    }
    
    public CollectibleType GetCollectibleType()
    {
        return collectibleType;
    }
    
    private void OnDrawGizmos()
    {
        // Visualize collectible
        Gizmos.color = collectibleType == CollectibleType.Coin ? Color.yellow : Color.magenta;
        Gizmos.DrawWireSphere(transform.position, 0.3f);
    }
}

/// <summary>
/// Types of collectibles
/// </summary>
public enum CollectibleType
{
    Coin,
    SpecialItem
}

