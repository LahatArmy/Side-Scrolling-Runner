using UnityEngine;
using System;

/// <summary>
/// Manages player's runtime state including HP, coins, special items, and invincibility.
/// </summary>
public class PlayerState : MonoBehaviour
{
    [Header("Health Settings")]
    [SerializeField] private int maxHP = 3;
    [SerializeField] private float mercyInvincibilityDuration = 2f;
    
    [Header("Current State")]
    [SerializeField] private int currentHP;
    [SerializeField] private int coinsCollected;
    [SerializeField] private int specialItemsCollected;
    [SerializeField] private bool isInvincible;
    
    // Events
    public event Action<int, int> OnHPChanged; // (currentHP, maxHP)
    public event Action OnPlayerDied;
    public event Action<int> OnCoinCollected; // (totalCoins)
    public event Action<int> OnSpecialItemCollected; // (totalSpecialItems)
    public event Action OnDamageTaken;
    public event Action OnInvincibilityStarted;
    public event Action OnInvincibilityEnded;
    
    // Invincibility
    private float invincibilityTimer;
    
    private void Awake()
    {
        // Initialize state
        currentHP = maxHP;
        coinsCollected = 0;
        specialItemsCollected = 0;
        isInvincible = false;
    }
    
    private void Update()
    {
        HandleInvincibility();
    }
    
    private void HandleInvincibility()
    {
        if (isInvincible)
        {
            invincibilityTimer -= Time.deltaTime;
            
            if (invincibilityTimer <= 0)
            {
                EndInvincibility();
            }
        }
    }
    
    /// <summary>
    /// Take damage (reduce HP by 1)
    /// </summary>
    public void TakeDamage()
    {
        if (isInvincible || currentHP <= 0) return;
        
        currentHP--;
        currentHP = Mathf.Max(0, currentHP);
        
        Debug.Log($"PlayerState: Took damage! HP: {currentHP}/{maxHP}");
        
        // Trigger events
        OnHPChanged?.Invoke(currentHP, maxHP);
        OnDamageTaken?.Invoke();
        
        // Start mercy invincibility
        StartInvincibility(mercyInvincibilityDuration);
        
        // Check if dead
        if (currentHP <= 0)
        {
            Die();
        }
    }
    
    /// <summary>
    /// Collect a coin
    /// </summary>
    public void CollectCoin()
    {
        coinsCollected++;
        Debug.Log($"PlayerState: Coin collected! Total: {coinsCollected}");
        OnCoinCollected?.Invoke(coinsCollected);
    }
    
    /// <summary>
    /// Collect a special item
    /// </summary>
    public void CollectSpecialItem()
    {
        specialItemsCollected++;
        Debug.Log($"PlayerState: Special item collected! Total: {specialItemsCollected}");
        OnSpecialItemCollected?.Invoke(specialItemsCollected);
    }
    
    /// <summary>
    /// Start invincibility for a duration
    /// </summary>
    public void StartInvincibility(float duration)
    {
        isInvincible = true;
        invincibilityTimer = duration;
        OnInvincibilityStarted?.Invoke();
        Debug.Log($"PlayerState: Invincibility started for {duration}s");
    }
    
    /// <summary>
    /// End invincibility
    /// </summary>
    private void EndInvincibility()
    {
        isInvincible = false;
        OnInvincibilityEnded?.Invoke();
        Debug.Log("PlayerState: Invincibility ended");
    }
    
    /// <summary>
    /// Player dies
    /// </summary>
    private void Die()
    {
        Debug.Log("PlayerState: Player died!");
        OnPlayerDied?.Invoke();
    }
    
    /// <summary>
    /// Reset special items counter (used when skill is activated)
    /// </summary>
    public void ResetSpecialItems()
    {
        specialItemsCollected = 0;
    }
    
    /// <summary>
    /// Heal player (optional, for future use)
    /// </summary>
    public void Heal(int amount)
    {
        currentHP += amount;
        currentHP = Mathf.Min(currentHP, maxHP);
        OnHPChanged?.Invoke(currentHP, maxHP);
        Debug.Log($"PlayerState: Healed! HP: {currentHP}/{maxHP}");
    }
    
    // Getters
    public int GetCurrentHP() => currentHP;
    public int GetMaxHP() => maxHP;
    public int GetCoinsCollected() => coinsCollected;
    public int GetSpecialItemsCollected() => specialItemsCollected;
    public bool IsInvincible() => isInvincible;
    public bool IsAlive() => currentHP > 0;
}

