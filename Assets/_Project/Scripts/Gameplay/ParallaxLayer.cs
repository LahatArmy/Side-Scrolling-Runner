using UnityEngine;

/// <summary>
/// Individual parallax layer that moves at a percentage of the level scroll speed.
/// Creates infinite scrolling by duplicating and repositioning when off-screen.
/// </summary>
public class ParallaxLayer : MonoBehaviour
{
    [Header("Parallax Settings")]
    [SerializeField, Range(0f, 1f)] private float parallaxSpeed = 0.5f; // 0 = static, 1 = same as level speed
    [SerializeField] private float layerWidth = 20f; // Width of this layer element
    
    [Header("Optional: Auto-calculate Width")]
    [SerializeField] private bool autoCalculateWidth = true;
    [SerializeField] private SpriteRenderer spriteRenderer;
    
    private float baseSpeed = 10f; // Base movement speed (from LevelManager)
    private bool isMoving = true;
    private Transform[] layerElements; // Array of duplicated elements for seamless looping
    private int elementCount = 3; // Number of duplicates needed for seamless scrolling
    private Transform containerTransform; // The container that actually moves
    
    private void Awake()
    {
        // Auto-calculate width from sprite renderer
        if (autoCalculateWidth && spriteRenderer != null)
        {
            layerWidth = spriteRenderer.bounds.size.x;
        }
        
        // Find sprite renderer if not assigned
        if (spriteRenderer == null)
        {
            spriteRenderer = GetComponentInChildren<SpriteRenderer>();
            if (spriteRenderer != null && autoCalculateWidth)
            {
                layerWidth = spriteRenderer.bounds.size.x;
            }
        }
    }
    
    private void Start()
    {
        SetupLayerElements();
    }
    
    private void SetupLayerElements()
    {
        // Create a parent container for layer elements
        GameObject container = new GameObject($"{gameObject.name}_Container");
        container.transform.parent = transform.parent;
        container.transform.position = transform.position;
        container.transform.rotation = transform.rotation;
        
        // Move this object to the container
        transform.SetParent(container.transform);
        
        // Store reference to container (this is what we'll actually move)
        containerTransform = container.transform;
        
        // Create duplicates for seamless scrolling
        layerElements = new Transform[elementCount];
        layerElements[0] = transform;
        
        for (int i = 1; i < elementCount; i++)
        {
            GameObject duplicate = Instantiate(gameObject, containerTransform);
            duplicate.name = $"{gameObject.name}_Duplicate_{i}";
            
            // Position duplicates side by side
            Vector3 offset = Vector3.right * layerWidth * i;
            duplicate.transform.position = transform.position + offset;
            
            // Remove the ParallaxLayer component from duplicates to avoid recursion
            ParallaxLayer duplicateLayer = duplicate.GetComponent<ParallaxLayer>();
            if (duplicateLayer != null)
            {
                Destroy(duplicateLayer);
            }
            
            layerElements[i] = duplicate.transform;
        }
        
        Debug.Log($"ParallaxLayer: Setup {elementCount} layer elements for '{gameObject.name}', Width: {layerWidth}");
    }
    
    private void Update()
    {
        if (isMoving)
        {
            MoveLayer();
            CheckAndRepositionElements();
        }
    }
    
    private void MoveLayer()
    {
        // Move left at parallax speed percentage
        float moveAmount = baseSpeed * parallaxSpeed * Time.deltaTime;
        
        // Move the container (not the original transform)
        if (containerTransform != null)
        {
            containerTransform.position += Vector3.left * moveAmount;
        }
    }
    
    private void CheckAndRepositionElements()
    {
        // Check each element and reposition if it's moved off screen
        for (int i = 0; i < layerElements.Length; i++)
        {
            if (layerElements[i] == null) continue;
            
            // If element has moved far enough left, reposition it to the right
            if (layerElements[i].position.x < -layerWidth)
            {
                // Find the rightmost element
                float rightmostX = GetRightmostElementX();
                
                // Position this element to the right of the rightmost element
                Vector3 newPos = layerElements[i].position;
                newPos.x = rightmostX + layerWidth;
                layerElements[i].position = newPos;
            }
        }
    }
    
    private float GetRightmostElementX()
    {
        float rightmost = float.MinValue;
        foreach (Transform element in layerElements)
        {
            if (element != null && element.position.x > rightmost)
            {
                rightmost = element.position.x;
            }
        }
        return rightmost;
    }
    
    /// <summary>
    /// Set the base speed (should match LevelManager's move speed)
    /// </summary>
    public void SetBaseSpeed(float speed)
    {
        baseSpeed = speed;
    }
    
    /// <summary>
    /// Set the parallax speed multiplier
    /// </summary>
    public void SetParallaxSpeed(float speed)
    {
        parallaxSpeed = Mathf.Clamp01(speed);
    }
    
    /// <summary>
    /// Start moving the layer
    /// </summary>
    public void StartMoving()
    {
        isMoving = true;
    }
    
    /// <summary>
    /// Stop moving the layer
    /// </summary>
    public void StopMoving()
    {
        isMoving = false;
    }
    
    /// <summary>
    /// Check if layer is currently moving
    /// </summary>
    public bool IsMoving() => isMoving;
    
    /// <summary>
    /// Get the parallax speed multiplier
    /// </summary>
    public float GetParallaxSpeed() => parallaxSpeed;
}

