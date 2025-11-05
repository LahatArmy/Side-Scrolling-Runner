using UnityEngine;
using System.Collections.Generic;

/// <summary>
/// Manages all parallax background layers.
/// Synchronizes with LevelManager for speed and pause/resume.
/// </summary>
public class ParallaxBackground : MonoBehaviour
{
    [Header("Layer Setup")]
    [SerializeField] private List<ParallaxLayer> parallaxLayers = new List<ParallaxLayer>();
    [SerializeField] private bool autoFindLayers = true;
    
    [Header("Speed Settings")]
    [SerializeField] private float baseSpeed = 10f; // Syncs with LevelManager
    [SerializeField] private bool syncWithLevelManager = true;
    
    [Header("References")]
    [SerializeField] private LevelManager levelManager;
    
    private bool isInitialized = false;
    
    private void Awake()
    {
        // Auto-find layers if enabled
        if (autoFindLayers)
        {
            FindAllLayers();
        }
    }
    
    private void Start()
    {
        Initialize();
    }
    
    private void Initialize()
    {
        // Try to find LevelManager if not assigned
        if (levelManager == null && syncWithLevelManager)
        {
            levelManager = FindObjectOfType<LevelManager>();
            if (levelManager == null)
            {
                Debug.LogWarning("ParallaxBackground: LevelManager not found. Using default base speed.");
                syncWithLevelManager = false;
            }
        }
        
        // Get base speed from LevelManager if syncing
        if (syncWithLevelManager && levelManager != null)
        {
            baseSpeed = levelManager.GetMoveSpeed();
        }
        
        // Initialize all layers
        foreach (ParallaxLayer layer in parallaxLayers)
        {
            if (layer != null)
            {
                layer.SetBaseSpeed(baseSpeed);
                layer.StartMoving();
            }
        }
        
        isInitialized = true;
        Debug.Log($"ParallaxBackground: Initialized with {parallaxLayers.Count} layers at base speed {baseSpeed}");
    }
    
    private void Update()
    {
        // Continuously sync speed with LevelManager if enabled
        if (syncWithLevelManager && levelManager != null)
        {
            float currentSpeed = levelManager.GetMoveSpeed();
            if (!Mathf.Approximately(currentSpeed, baseSpeed))
            {
                SetBaseSpeed(currentSpeed);
            }
        }
    }
    
    private void FindAllLayers()
    {
        parallaxLayers.Clear();
        
        // Find all ParallaxLayer components in children
        ParallaxLayer[] foundLayers = GetComponentsInChildren<ParallaxLayer>(true);
        parallaxLayers.AddRange(foundLayers);
        
        // Sort layers by parallax speed (slower = farther back)
        parallaxLayers.Sort((a, b) => a.GetParallaxSpeed().CompareTo(b.GetParallaxSpeed()));
        
        Debug.Log($"ParallaxBackground: Found {parallaxLayers.Count} parallax layers");
    }
    
    /// <summary>
    /// Set the base speed for all layers
    /// </summary>
    public void SetBaseSpeed(float speed)
    {
        baseSpeed = speed;
        foreach (ParallaxLayer layer in parallaxLayers)
        {
            if (layer != null)
            {
                layer.SetBaseSpeed(speed);
            }
        }
    }
    
    /// <summary>
    /// Start all parallax layers moving
    /// </summary>
    public void StartParallax()
    {
        foreach (ParallaxLayer layer in parallaxLayers)
        {
            if (layer != null)
            {
                layer.StartMoving();
            }
        }
        Debug.Log("ParallaxBackground: Started all layers");
    }
    
    /// <summary>
    /// Stop all parallax layers
    /// </summary>
    public void StopParallax()
    {
        foreach (ParallaxLayer layer in parallaxLayers)
        {
            if (layer != null)
            {
                layer.StopMoving();
            }
        }
        Debug.Log("ParallaxBackground: Stopped all layers");
    }
    
    /// <summary>
    /// Pause all parallax layers (alias for StopParallax)
    /// </summary>
    public void PauseParallax()
    {
        StopParallax();
    }
    
    /// <summary>
    /// Resume all parallax layers (alias for StartParallax)
    /// </summary>
    public void ResumeParallax()
    {
        StartParallax();
    }
    
    /// <summary>
    /// Add a new layer at runtime
    /// </summary>
    public void AddLayer(ParallaxLayer layer)
    {
        if (layer != null && !parallaxLayers.Contains(layer))
        {
            parallaxLayers.Add(layer);
            layer.SetBaseSpeed(baseSpeed);
            
            // Re-sort layers
            parallaxLayers.Sort((a, b) => a.GetParallaxSpeed().CompareTo(b.GetParallaxSpeed()));
        }
    }
    
    /// <summary>
    /// Remove a layer
    /// </summary>
    public void RemoveLayer(ParallaxLayer layer)
    {
        if (layer != null && parallaxLayers.Contains(layer))
        {
            parallaxLayers.Remove(layer);
        }
    }
    
    /// <summary>
    /// Get all parallax layers
    /// </summary>
    public List<ParallaxLayer> GetLayers() => parallaxLayers;
    
    /// <summary>
    /// Manually refresh/find all layers
    /// </summary>
    public void RefreshLayers()
    {
        FindAllLayers();
        if (isInitialized)
        {
            Initialize();
        }
    }
    
    /// <summary>
    /// Set LevelManager reference
    /// </summary>
    public void SetLevelManager(LevelManager manager)
    {
        levelManager = manager;
        if (levelManager != null && syncWithLevelManager)
        {
            SetBaseSpeed(levelManager.GetMoveSpeed());
        }
    }
}

