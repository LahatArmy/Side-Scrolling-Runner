using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;

/// <summary>
/// Controls the in-game HUD display.
/// Shows HP, coins, distance progress, and skill meter.
/// </summary>
public class HUDController : MonoBehaviour
{
    [Header("HP Display")]
    [SerializeField] private List<Image> hpIcons = new List<Image>();
    [SerializeField] private Sprite fullHeartSprite;
    [SerializeField] private Sprite emptyHeartSprite;
    
    [Header("Coin Display")]
    [SerializeField] private TextMeshProUGUI coinText;
    
    [Header("Distance Progress Bar")]
    [SerializeField] private Slider distanceProgressBar;
    [SerializeField] private Image playerIconOnBar;
    [SerializeField] private TextMeshProUGUI distanceText;
    [SerializeField] private GameObject star1Marker;
    [SerializeField] private GameObject star2Marker;
    [SerializeField] private GameObject star3Marker;
    
    [Header("Skill Meter")]
    [SerializeField] private Slider skillMeter;
    [SerializeField] private Image skillIcon;
    [SerializeField] private TextMeshProUGUI skillText;
    [SerializeField] private int skillActivationThreshold = 10; // Special items needed
    
    [Header("Skill Timer (When Active)")]
    [SerializeField] private GameObject skillTimerPanel;
    [SerializeField] private Image skillTimerRadial;
    [SerializeField] private TextMeshProUGUI skillTimerText;
    
    [Header("Countdown Display")]
    [SerializeField] private GameObject countdownPanel;
    [SerializeField] private TextMeshProUGUI countdownText;
    
    [Header("References")]
    [SerializeField] private PlayerState playerState;
    [SerializeField] private ScoreManager scoreManager;
    [SerializeField] private GameManager gameManager;
    
    private void Start()
    {
        Initialize();
        SubscribeToEvents();
    }
    
    private void Initialize()
    {
        // Hide countdown panel initially
        if (countdownPanel != null)
        {
            countdownPanel.SetActive(false);
        }
        
        // Hide skill timer panel initially
        if (skillTimerPanel != null)
        {
            skillTimerPanel.SetActive(false);
        }
        
        // Initialize displays
        UpdateHPDisplay(3, 3);
        UpdateCoinDisplay(0);
        UpdateDistanceDisplay(0f, 3000f);
        UpdateSkillMeter(0);
    }
    
    private void SubscribeToEvents()
    {
        // Player State events
        if (playerState != null)
        {
            playerState.OnHPChanged += UpdateHPDisplay;
            playerState.OnCoinCollected += UpdateCoinDisplay;
            playerState.OnSpecialItemCollected += UpdateSkillMeter;
        }
        
        // Score Manager events
        if (scoreManager != null)
        {
            scoreManager.OnDistanceChanged += (distance) => 
            {
                UpdateDistanceDisplay(distance, scoreManager.GetTarget3Distance());
            };
        }
        
        // Game Manager events
        if (gameManager != null)
        {
            gameManager.OnCountdownStarted += ShowCountdown;
            gameManager.OnCountdownTick += UpdateCountdown;
            gameManager.OnGameStarted += HideCountdown;
        }
    }
    
    private void UpdateHPDisplay(int currentHP, int maxHP)
    {
        for (int i = 0; i < hpIcons.Count; i++)
        {
            if (i < maxHP)
            {
                hpIcons[i].gameObject.SetActive(true);
                hpIcons[i].sprite = (i < currentHP) ? fullHeartSprite : emptyHeartSprite;
            }
            else
            {
                hpIcons[i].gameObject.SetActive(false);
            }
        }
    }
    
    private void UpdateCoinDisplay(int coins)
    {
        if (coinText != null)
        {
            coinText.text = coins.ToString();
        }
    }
    
    private void UpdateDistanceDisplay(float currentDistance, float targetDistance)
    {
        // Update progress bar
        if (distanceProgressBar != null)
        {
            float progress = Mathf.Clamp01(currentDistance / targetDistance);
            distanceProgressBar.value = progress;
        }
        
        // Update distance text
        if (distanceText != null)
        {
            distanceText.text = $"{Mathf.FloorToInt(currentDistance)}m / {Mathf.FloorToInt(targetDistance)}m";
        }
    }
    
    private void UpdateSkillMeter(int specialItems)
    {
        if (skillMeter != null)
        {
            float progress = Mathf.Clamp01((float)specialItems / skillActivationThreshold);
            skillMeter.value = progress;
        }
        
        if (skillText != null)
        {
            skillText.text = $"{specialItems}/{skillActivationThreshold}";
        }
    }
    
    /// <summary>
    /// Show skill active timer
    /// </summary>
    public void ShowSkillTimer(float duration, float currentTime)
    {
        if (skillTimerPanel != null)
        {
            skillTimerPanel.SetActive(true);
        }
        
        if (skillTimerRadial != null)
        {
            skillTimerRadial.fillAmount = currentTime / duration;
        }
        
        if (skillTimerText != null)
        {
            skillTimerText.text = Mathf.CeilToInt(currentTime).ToString();
        }
    }
    
    /// <summary>
    /// Hide skill timer
    /// </summary>
    public void HideSkillTimer()
    {
        if (skillTimerPanel != null)
        {
            skillTimerPanel.SetActive(false);
        }
    }
    
    private void ShowCountdown()
    {
        if (countdownPanel != null)
        {
            countdownPanel.SetActive(true);
        }
    }
    
    private void UpdateCountdown(int count)
    {
        if (countdownText != null)
        {
            countdownText.text = count.ToString();
        }
    }
    
    private void HideCountdown()
    {
        if (countdownPanel != null)
        {
            countdownPanel.SetActive(false);
        }
    }
    
    /// <summary>
    /// Set skill icon based on character skill
    /// </summary>
    public void SetSkillIcon(Sprite icon)
    {
        if (skillIcon != null)
        {
            skillIcon.sprite = icon;
        }
    }
    
    private void OnDestroy()
    {
        // Unsubscribe from events
        if (playerState != null)
        {
            playerState.OnHPChanged -= UpdateHPDisplay;
            playerState.OnCoinCollected -= UpdateCoinDisplay;
            playerState.OnSpecialItemCollected -= UpdateSkillMeter;
        }
        
        if (gameManager != null)
        {
            gameManager.OnCountdownStarted -= ShowCountdown;
            gameManager.OnCountdownTick -= UpdateCountdown;
            gameManager.OnGameStarted -= HideCountdown;
        }
    }
}

