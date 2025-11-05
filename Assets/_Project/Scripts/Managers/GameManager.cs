using UnityEngine;
using System;

/// <summary>
/// Main game manager that controls game states and coordinates between systems.
/// Singleton pattern for global access.
/// </summary>
public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }
    
    [Header("Game Settings")]
    [SerializeField] private CharacterData selectedCharacter;
    [SerializeField] private float countdownDuration = 3f;
    [SerializeField] private float respawnPauseDuration = 2f;
    
    [Header("References")]
    [SerializeField] private PlayerController playerController;
    [SerializeField] private PlayerState playerState;
    [SerializeField] private LevelManager levelManager;
    [SerializeField] private ScoreManager scoreManager;
    
    // Current game state
    private GameState currentState = GameState.GameLoading;
    
    // Events
    public event Action<GameState> OnGameStateChanged;
    public event Action OnCountdownStarted;
    public event Action<int> OnCountdownTick; // Countdown: 3, 2, 1
    public event Action OnGameStarted;
    public event Action OnGamePaused;
    public event Action OnGameResumed;
    public event Action OnGameOver;
    public event Action OnVictory;
    
    private float countdownTimer;
    private float respawnTimer;
    
    private void Awake()
    {
        // Singleton pattern
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
            return;
        }
    }
    
    private void Start()
    {
        Initialize();
    }
    
    private void Initialize()
    {
        // Subscribe to player events
        if (playerState != null)
        {
            playerState.OnPlayerDied += HandlePlayerDeath;
        }
        
        // Initialize character
        if (selectedCharacter != null)
        {
            InitializeCharacter(selectedCharacter);
        }
        
        // Start game sequence
        StartCountdown();
    }
    
    private void Update()
    {
        HandleCurrentState();
    }
    
    private void HandleCurrentState()
    {
        switch (currentState)
        {
            case GameState.GameStarting:
                HandleCountdown();
                break;
            case GameState.GamePaused:
                HandleRespawn();
                break;
        }
    }
    
    private void HandleCountdown()
    {
        countdownTimer -= Time.deltaTime;
        
        int currentCount = Mathf.CeilToInt(countdownTimer);
        if (currentCount > 0 && currentCount <= 3)
        {
            OnCountdownTick?.Invoke(currentCount);
        }
        
        if (countdownTimer <= 0)
        {
            StartGame();
        }
    }
    
    private void HandleRespawn()
    {
        respawnTimer -= Time.deltaTime;
        
        if (respawnTimer <= 0)
        {
            ResumeGame();
        }
    }
    
    private void InitializeCharacter(CharacterData character)
    {
        selectedCharacter = character;
        
        // Set character in player controller
        if (playerController != null)
        {
            playerController.Initialize(character);
        }
        
        // Set character in level manager
        if (levelManager != null)
        {
            levelManager.SetCharacter(character);
        }
        
        Debug.Log($"GameManager: Initialized character {character.characterName}");
    }
    
    private void StartCountdown()
    {
        ChangeState(GameState.GameStarting);
        countdownTimer = countdownDuration;
        OnCountdownStarted?.Invoke();
        Debug.Log("GameManager: Countdown started");
    }
    
    private void StartGame()
    {
        ChangeState(GameState.GamePlaying);
        OnGameStarted?.Invoke();
        Time.timeScale = 1f;
        Debug.Log("GameManager: Game started!");
    }
    
    public void PauseGame()
    {
        if (currentState != GameState.GamePlaying) return;
        
        ChangeState(GameState.GamePaused);
        respawnTimer = respawnPauseDuration;
        
        // Pause level movement
        if (levelManager != null)
        {
            levelManager.PauseLevel();
        }
        
        OnGamePaused?.Invoke();
        Debug.Log("GameManager: Game paused (respawn)");
    }
    
    public void ResumeGame()
    {
        if (currentState != GameState.GamePaused) return;
        
        ChangeState(GameState.GamePlaying);
        
        // Resume level movement
        if (levelManager != null)
        {
            levelManager.ResumeLevel();
        }
        
        OnGameResumed?.Invoke();
        Debug.Log("GameManager: Game resumed");
    }
    
    private void HandlePlayerDeath()
    {
        EndGame(false);
    }
    
    public void HandleVictory()
    {
        EndGame(true);
    }
    
    private void EndGame(bool victory)
    {
        if (victory)
        {
            ChangeState(GameState.GameVictory);
            OnVictory?.Invoke();
            Debug.Log("GameManager: Victory!");
        }
        else
        {
            ChangeState(GameState.GameOver);
            OnGameOver?.Invoke();
            Debug.Log("GameManager: Game Over!");
        }
        
        // Stop level
        if (levelManager != null)
        {
            levelManager.StopLevel();
        }
        
        Time.timeScale = 0f;
    }
    
    public void RestartGame()
    {
        Time.timeScale = 1f;
        UnityEngine.SceneManagement.SceneManager.LoadScene(
            UnityEngine.SceneManagement.SceneManager.GetActiveScene().name
        );
    }
    
    public void ReturnToMainMenu()
    {
        Time.timeScale = 1f;
        UnityEngine.SceneManagement.SceneManager.LoadScene("MainMenu");
    }
    
    private void ChangeState(GameState newState)
    {
        if (currentState == newState) return;
        
        currentState = newState;
        OnGameStateChanged?.Invoke(newState);
        Debug.Log($"GameManager: State changed to {newState}");
    }
    
    // Getters
    public GameState GetCurrentState() => currentState;
    public CharacterData GetSelectedCharacter() => selectedCharacter;
    public bool IsPlaying() => currentState == GameState.GamePlaying;
    
    private void OnDestroy()
    {
        // Unsubscribe from events
        if (playerState != null)
        {
            playerState.OnPlayerDied -= HandlePlayerDeath;
        }
    }
}

/// <summary>
/// Game states
/// </summary>
public enum GameState
{
    MainMenu,
    GameLoading,
    GameStarting,
    GamePlaying,
    GamePaused,
    GameOver,
    GameVictory
}

