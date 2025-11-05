using UnityEngine;
using System.Collections.Generic;

/// <summary>
/// Manages level generation by spawning and managing level chunks.
/// Implements the "treadmill" effect where chunks move towards the player.
/// </summary>
public class LevelManager : MonoBehaviour
{
    [Header("Initial Platform")]
    [SerializeField] private InitialPlatform initialPlatform; // Reference to the starting platform
    
    [Header("Level Chunks")]
    [SerializeField] private List<GameObject> levelChunkPrefabs = new List<GameObject>();
    [SerializeField] private Transform chunkParent; // Parent for organization
    
    [Header("Spawn Settings")]
    [SerializeField] private float spawnXPosition = 50f; // Where to spawn chunks
    [SerializeField] private float initialChunkCount = 3; // Initial chunks to spawn
    [SerializeField] private float spawnCheckDistance = 30f; // Distance to check for spawning new chunk
    
    [Header("Game Settings")]
    [SerializeField] private float targetDistance = 3000f; // Final target distance
    [SerializeField] private CharacterData currentCharacter;
    
    [Header("Background")]
    [SerializeField] private ParallaxBackground parallaxBackground; // Reference to parallax background
    
    private List<LevelChunk> activeChunks = new List<LevelChunk>();
    private float totalDistanceGenerated = 0f;
    private float moveSpeed = 10f;
    private bool isGenerating = true;
    private Vector3 nextSpawnPosition;
    
    private void Start()
    {
        Initialize();
    }
    
    private void Initialize()
    {
        if (chunkParent == null)
        {
            GameObject parent = new GameObject("LevelChunks");
            chunkParent = parent.transform;
        }
        
        // Initialize parallax background
        if (parallaxBackground == null)
        {
            parallaxBackground = FindObjectOfType<ParallaxBackground>();
        }
        
        if (parallaxBackground != null)
        {
            parallaxBackground.SetLevelManager(this);
            parallaxBackground.SetBaseSpeed(moveSpeed);
            parallaxBackground.StartParallax();
            Debug.Log("LevelManager: Parallax background initialized");
        }
        
        // Start initial platform movement
        if (initialPlatform != null)
        {
            initialPlatform.SetMoveSpeed(moveSpeed);
            initialPlatform.StartMoving();
            Debug.Log("LevelManager: Initial platform started moving");
        }
        
        // Set initial spawn position
        nextSpawnPosition = new Vector3(spawnXPosition, 0, 0);
        
        // Spawn initial chunks
        for (int i = 0; i < initialChunkCount; i++)
        {
            SpawnRandomChunk();
        }
        
        Debug.Log($"LevelManager: Initialized with {activeChunks.Count} chunks");
    }
    
    private void Update()
    {
        CheckForNewChunkSpawn();
        CleanupDistantChunks();
    }
    
    private void CheckForNewChunkSpawn()
    {
        if (!isGenerating) return;
        
        // Check if we need to spawn a new chunk
        if (nextSpawnPosition.x < spawnCheckDistance)
        {
            // Check if we've reached target distance
            if (totalDistanceGenerated < targetDistance)
            {
                SpawnRandomChunk();
            }
            else
            {
                isGenerating = false;
                Debug.Log("LevelManager: Reached target distance, stopped generating chunks");
            }
        }
    }
    
    private void SpawnRandomChunk()
    {
        if (levelChunkPrefabs == null || levelChunkPrefabs.Count == 0)
        {
            Debug.LogError("LevelManager: No level chunk prefabs assigned!");
            return;
        }
        
        // Select random chunk
        GameObject chunkPrefab = levelChunkPrefabs[Random.Range(0, levelChunkPrefabs.Count)];
        
        // Instantiate chunk
        GameObject chunkObj = Instantiate(chunkPrefab, nextSpawnPosition, Quaternion.identity, chunkParent);
        LevelChunk chunk = chunkObj.GetComponent<LevelChunk>();
        
        if (chunk != null)
        {
            // Set speed based on character
            chunk.SetMoveSpeed(moveSpeed);
            chunk.Activate();
            
            activeChunks.Add(chunk);
            
            // Update next spawn position
            float chunkLength = chunk.GetChunkLength();
            nextSpawnPosition += Vector3.right * chunkLength;
            totalDistanceGenerated += chunkLength;
            
            Debug.Log($"LevelManager: Spawned chunk at {chunkObj.transform.position.x}, Total distance: {totalDistanceGenerated}");
        }
        else
        {
            Debug.LogError("LevelManager: Chunk prefab doesn't have LevelChunk component!");
            Destroy(chunkObj);
        }
    }
    
    private void CleanupDistantChunks()
    {
        // Remove chunk references that have been destroyed
        for (int i = activeChunks.Count - 1; i >= 0; i--)
        {
            LevelChunk chunk = activeChunks[i];

            if (chunk == null)
            {
                activeChunks.RemoveAt(i);
                continue;
            }

            // If chunk has been despawned (destroyed at end of frame), the GameObject becomes inactive
            if (!chunk.gameObject.activeInHierarchy)
            {
                activeChunks.RemoveAt(i);
            }
        }
    }
    
    /// <summary>
    /// Set the character data (affects speed)
    /// </summary>
    public void SetCharacter(CharacterData character)
    {
        currentCharacter = character;
        if (character != null)
        {
            moveSpeed = character.speed;
            
            // Update parallax background speed
            if (parallaxBackground != null)
            {
                parallaxBackground.SetBaseSpeed(moveSpeed);
            }
            
            // Update initial platform speed
            if (initialPlatform != null)
            {
                initialPlatform.SetMoveSpeed(moveSpeed);
            }
            
            // Update all active chunks
            foreach (LevelChunk chunk in activeChunks)
            {
                chunk.SetMoveSpeed(moveSpeed);
            }
        }
    }
    
    /// <summary>
    /// Pause level movement
    /// </summary>
    public void PauseLevel()
    {
        // Pause parallax background
        if (parallaxBackground != null)
        {
            parallaxBackground.PauseParallax();
        }
        
        // Stop initial platform
        if (initialPlatform != null)
        {
            initialPlatform.StopMoving();
        }
        
        // Pause all active chunks
        foreach (LevelChunk chunk in activeChunks)
        {
            if (chunk != null)
            {
                chunk.Deactivate();
            }
        }
        
        isGenerating = false;
        Debug.Log($"LevelManager: Level paused - {activeChunks.Count} chunks deactivated");
    }
    
    /// <summary>
    /// Resume level movement
    /// </summary>
    public void ResumeLevel()
    {
        // Resume parallax background
        if (parallaxBackground != null)
        {
            parallaxBackground.ResumeParallax();
        }
        
        // Resume initial platform
        if (initialPlatform != null)
        {
            initialPlatform.StartMoving();
        }
        
        // Resume all active chunks (don't reset them)
        foreach (LevelChunk chunk in activeChunks)
        {
            if (chunk != null)
            {
                chunk.Resume();
            }
        }
        
        isGenerating = totalDistanceGenerated < targetDistance;
        Debug.Log($"LevelManager: Level resumed - {activeChunks.Count} chunks resumed");
    }
    
    /// <summary>
    /// Stop level generation completely
    /// </summary>
    public void StopLevel()
    {
        PauseLevel();
        Debug.Log("LevelManager: Level stopped");
    }
    
    // Getters
    public float GetTotalDistanceGenerated() => totalDistanceGenerated;
    public float GetTargetDistance() => targetDistance;
    public float GetMoveSpeed() => moveSpeed;
}

