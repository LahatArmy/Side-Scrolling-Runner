using UnityEngine;
using System;

/// <summary>
/// Manages game scoring including distance tracking and star ratings.
/// </summary>
public class ScoreManager : MonoBehaviour
{
    [Header("Distance Targets (meters)")]
    [SerializeField] private float target1Distance = 1000f; // 1 Star
    [SerializeField] private float target2Distance = 2000f; // 2 Stars
    [SerializeField] private float target3Distance = 3000f; // 3 Stars (Victory)
    
    [Header("Distance Settings")]
    [SerializeField] private float distanceMultiplier = 1f; // Multiplier for converting to meters
    
    private float currentDistance = 0f;
    private int currentStars = 0;
    private float moveSpeed = 10f;
    
    // Events
    public event Action<float> OnDistanceChanged; // (currentDistance)
    public event Action<int> OnStarAchieved; // (stars: 1, 2, or 3)
    public event Action OnTargetReached; // Final target reached (victory)
    
    private bool target1Reached = false;
    private bool target2Reached = false;
    private bool target3Reached = false;
    
    private void Update()
    {
        if (GameManager.Instance != null && GameManager.Instance.IsPlaying())
        {
            UpdateDistance();
            CheckTargets();
        }
    }
    
    private void UpdateDistance()
    {
        // Increase distance based on move speed
        currentDistance += moveSpeed * Time.deltaTime * distanceMultiplier;
        OnDistanceChanged?.Invoke(currentDistance);
    }
    
    private void CheckTargets()
    {
        // Check Target 1 (1 Star)
        if (!target1Reached && currentDistance >= target1Distance)
        {
            target1Reached = true;
            currentStars = 1;
            OnStarAchieved?.Invoke(1);
            Debug.Log("ScoreManager: ⭐ 1 Star achieved!");
        }
        
        // Check Target 2 (2 Stars)
        if (!target2Reached && currentDistance >= target2Distance)
        {
            target2Reached = true;
            currentStars = 2;
            OnStarAchieved?.Invoke(2);
            Debug.Log("ScoreManager: ⭐⭐ 2 Stars achieved!");
        }
        
        // Check Target 3 (3 Stars - Victory!)
        if (!target3Reached && currentDistance >= target3Distance)
        {
            target3Reached = true;
            currentStars = 3;
            OnStarAchieved?.Invoke(3);
            OnTargetReached?.Invoke();
            Debug.Log("ScoreManager: ⭐⭐⭐ 3 Stars achieved! Victory!");
            
            // Trigger victory
            if (GameManager.Instance != null)
            {
                GameManager.Instance.HandleVictory();
            }
        }
    }
    
    /// <summary>
    /// Set move speed (from character)
    /// </summary>
    public void SetMoveSpeed(float speed)
    {
        moveSpeed = speed;
    }
    
    /// <summary>
    /// Get progress percentage to next star (0-1)
    /// </summary>
    public float GetProgressToNextStar()
    {
        if (currentDistance < target1Distance)
        {
            return currentDistance / target1Distance;
        }
        else if (currentDistance < target2Distance)
        {
            return (currentDistance - target1Distance) / (target2Distance - target1Distance);
        }
        else if (currentDistance < target3Distance)
        {
            return (currentDistance - target2Distance) / (target3Distance - target2Distance);
        }
        
        return 1f; // All targets reached
    }
    
    /// <summary>
    /// Get progress percentage to final target (0-1)
    /// </summary>
    public float GetProgressToFinalTarget()
    {
        return Mathf.Clamp01(currentDistance / target3Distance);
    }
    
    /// <summary>
    /// Reset score (for restart)
    /// </summary>
    public void ResetScore()
    {
        currentDistance = 0f;
        currentStars = 0;
        target1Reached = false;
        target2Reached = false;
        target3Reached = false;
        Debug.Log("ScoreManager: Score reset");
    }
    
    // Getters
    public float GetCurrentDistance() => currentDistance;
    public int GetCurrentStars() => currentStars;
    public float GetTarget1Distance() => target1Distance;
    public float GetTarget2Distance() => target2Distance;
    public float GetTarget3Distance() => target3Distance;
    public bool IsTarget1Reached() => target1Reached;
    public bool IsTarget2Reached() => target2Reached;
    public bool IsTarget3Reached() => target3Reached;
}

