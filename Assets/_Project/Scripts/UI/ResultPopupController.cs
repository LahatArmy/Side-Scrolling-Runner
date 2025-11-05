using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;

/// <summary>
/// Controls the end-game result popup (Victory or Game Over).
/// Displays final stats and provides retry/menu options.
/// </summary>
public class ResultPopupController : MonoBehaviour
{
    [Header("Popup Panel")]
    [SerializeField] private GameObject popupPanel;
    
    [Header("Title")]
    [SerializeField] private TextMeshProUGUI titleText;
    [SerializeField] private string victoryTitle = "VICTORY!";
    [SerializeField] private string gameOverTitle = "GAME OVER!";
    
    [Header("Star Display")]
    [SerializeField] private List<Image> starIcons = new List<Image>();
    [SerializeField] private Sprite fullStarSprite;
    [SerializeField] private Sprite emptyStarSprite;
    
    [Header("Stats Display")]
    [SerializeField] private TextMeshProUGUI distanceText;
    [SerializeField] private TextMeshProUGUI coinsText;
    [SerializeField] private TextMeshProUGUI finalScoreText;
    
    [Header("Buttons")]
    [SerializeField] private Button retryButton;
    [SerializeField] private Button mainMenuButton;
    
    [Header("References")]
    [SerializeField] private GameManager gameManager;
    [SerializeField] private ScoreManager scoreManager;
    [SerializeField] private PlayerState playerState;
    
    [Header("Animation")]
    [SerializeField] private float fadeInDuration = 0.5f;
    [SerializeField] private float starAnimationDelay = 0.2f;
    
    private CanvasGroup canvasGroup;
    
    private void Awake()
    {
        // Get or add canvas group for fade animation
        canvasGroup = popupPanel.GetComponent<CanvasGroup>();
        if (canvasGroup == null)
        {
            canvasGroup = popupPanel.AddComponent<CanvasGroup>();
        }
        
        // Hide popup initially
        HidePopup();
    }
    
    private void Start()
    {
        SubscribeToEvents();
        SetupButtons();
    }
    
    private void SubscribeToEvents()
    {
        if (gameManager != null)
        {
            gameManager.OnGameOver += ShowGameOver;
            gameManager.OnVictory += ShowVictory;
        }
    }
    
    private void SetupButtons()
    {
        if (retryButton != null)
        {
            retryButton.onClick.AddListener(OnRetryClicked);
        }
        
        if (mainMenuButton != null)
        {
            mainMenuButton.onClick.AddListener(OnMainMenuClicked);
        }
    }
    
    private void ShowGameOver()
    {
        ShowPopup(false);
    }
    
    private void ShowVictory()
    {
        ShowPopup(true);
    }
    
    private void ShowPopup(bool isVictory)
    {
        // Get stats
        int stars = scoreManager != null ? scoreManager.GetCurrentStars() : 0;
        float distance = scoreManager != null ? scoreManager.GetCurrentDistance() : 0f;
        float targetDistance = scoreManager != null ? scoreManager.GetTarget3Distance() : 3000f;
        int coins = playerState != null ? playerState.GetCoinsCollected() : 0;
        
        // Update title
        if (titleText != null)
        {
            titleText.text = isVictory ? victoryTitle : gameOverTitle;
            titleText.color = isVictory ? Color.green : Color.red;
        }
        
        // Update stars
        UpdateStarDisplay(stars);
        
        // Update stats
        if (distanceText != null)
        {
            distanceText.text = $"{Mathf.FloorToInt(distance)}m / {Mathf.FloorToInt(targetDistance)}m";
        }
        
        if (coinsText != null)
        {
            coinsText.text = $"Coins: {coins}";
        }
        
        if (finalScoreText != null)
        {
            int finalScore = CalculateFinalScore(stars, distance, coins);
            finalScoreText.text = $"Score: {finalScore}";
        }
        
        // Show popup with animation
        popupPanel.SetActive(true);
        StartCoroutine(FadeInPopup());
    }
    
    private void UpdateStarDisplay(int starsEarned)
    {
        for (int i = 0; i < starIcons.Count; i++)
        {
            if (starIcons[i] != null)
            {
                starIcons[i].sprite = (i < starsEarned) ? fullStarSprite : emptyStarSprite;
                
                // Animate stars (optional)
                StartCoroutine(AnimateStar(starIcons[i].transform, i));
            }
        }
    }
    
    private System.Collections.IEnumerator FadeInPopup()
    {
        if (canvasGroup == null) yield break;
        
        float elapsed = 0f;
        canvasGroup.alpha = 0f;
        
        while (elapsed < fadeInDuration)
        {
            elapsed += Time.unscaledDeltaTime;
            canvasGroup.alpha = Mathf.Lerp(0f, 1f, elapsed / fadeInDuration);
            yield return null;
        }
        
        canvasGroup.alpha = 1f;
    }
    
    private System.Collections.IEnumerator AnimateStar(Transform starTransform, int index)
    {
        // Wait for delay
        yield return new WaitForSecondsRealtime(index * starAnimationDelay);
        
        // Scale animation
        Vector3 originalScale = starTransform.localScale;
        starTransform.localScale = Vector3.zero;
        
        float elapsed = 0f;
        float duration = 0.3f;
        
        while (elapsed < duration)
        {
            elapsed += Time.unscaledDeltaTime;
            float scale = Mathf.Lerp(0f, 1f, elapsed / duration);
            starTransform.localScale = originalScale * scale;
            yield return null;
        }
        
        starTransform.localScale = originalScale;
    }
    
    private int CalculateFinalScore(int stars, float distance, int coins)
    {
        // Simple scoring formula
        int score = 0;
        score += stars * 1000; // 1000 points per star
        score += Mathf.FloorToInt(distance); // 1 point per meter
        score += coins * 10; // 10 points per coin
        return score;
    }
    
    private void HidePopup()
    {
        if (popupPanel != null)
        {
            popupPanel.SetActive(false);
        }
    }
    
    private void OnRetryClicked()
    {
        if (gameManager != null)
        {
            gameManager.RestartGame();
        }
    }
    
    private void OnMainMenuClicked()
    {
        if (gameManager != null)
        {
            gameManager.ReturnToMainMenu();
        }
    }
    
    private void OnDestroy()
    {
        if (gameManager != null)
        {
            gameManager.OnGameOver -= ShowGameOver;
            gameManager.OnVictory -= ShowVictory;
        }
    }
}

