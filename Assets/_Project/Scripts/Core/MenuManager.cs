using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.Collections;
using System.Collections.Generic;

public class MenuManager : MonoBehaviour
{
    [Header("Character Data")]
    [SerializeField] private List<CharacterData> characterDataList = new List<CharacterData>();
    
    [Header("UI References")]
    [SerializeField] private GameObject characterCardPrefab;
    [SerializeField] private RectTransform cardContainer;
    [SerializeField] private Button nextButton;
    [SerializeField] private Button previousButton;
    
    [Header("Carousel Settings")]
    [SerializeField] private float cardSpacing = 500f; // Distance between cards
    [SerializeField] private float centerScale = 1.0f; // Scale of center card
    [SerializeField] private float sideScale = 0.7f; // Scale of side cards
    [SerializeField] private float animationSpeed = 5f; // Speed of sliding animation
    [SerializeField] private float swipeThreshold = 50f; // Minimum distance for swipe
    
    private List<GameObject> cardObjects = new List<GameObject>();
    private List<CharacterCard> cards = new List<CharacterCard>();
    private int currentIndex = 0;
    
    // Swipe detection
    private Vector2 touchStartPos;
    private bool isSwiping = false;
    
    private void Start()
    {
        InitializeCards();
        SetupButtons();
        UpdateCarousel();
    }
    
    private void InitializeCards()
    {
        if (characterDataList == null || characterDataList.Count == 0)
        {
            Debug.LogError("MenuManager: No character data assigned!");
            return;
        }
        
        if (characterCardPrefab == null)
        {
            Debug.LogError("MenuManager: Character card prefab not assigned!");
            return;
        }
        
        if (cardContainer == null)
        {
            Debug.LogError("MenuManager: Card container not assigned!");
            return;
        }
        
        // Clear existing cards
        foreach (Transform child in cardContainer)
        {
            Destroy(child.gameObject);
        }
        cardObjects.Clear();
        cards.Clear();
        
        // Create cards for each character
        for (int i = 0; i < characterDataList.Count; i++)
        {
            GameObject cardObj = Instantiate(characterCardPrefab, cardContainer);
            CharacterCard card = cardObj.GetComponent<CharacterCard>();
            
            if (card != null)
            {
                card.Initialize(characterDataList[i], this);
                cards.Add(card);
                cardObjects.Add(cardObj);
                
                // Disable button for non-center cards initially
                Button btn = cardObj.GetComponent<Button>();
                if (btn != null)
                {
                    btn.interactable = (i == currentIndex);
                }
            }
            else
            {
                Debug.LogError("MenuManager: Card prefab doesn't have CharacterCard component!");
            }
        }
        
        Debug.Log($"MenuManager: Initialized {cards.Count} character cards");
    }
    
    private void SetupButtons()
    {
        if (nextButton != null)
        {
            nextButton.onClick.AddListener(NextCard);
        }
        
        if (previousButton != null)
        {
            previousButton.onClick.AddListener(PreviousCard);
        }
    }
    
    private void Update()
    {
        // Handle swipe input for both mobile and editor
        HandleSwipeInput();
        
        // Smoothly update card positions and scales
        UpdateCarousel();
    }
    
    private void HandleSwipeInput()
    {
        // Touch input (mobile)
        if (Input.touchCount > 0)
        {
            Touch touch = Input.GetTouch(0);
            
            if (touch.phase == TouchPhase.Began)
            {
                touchStartPos = touch.position;
                isSwiping = true;
            }
            else if (touch.phase == TouchPhase.Ended && isSwiping)
            {
                Vector2 swipeDelta = touch.position - touchStartPos;
                
                if (Mathf.Abs(swipeDelta.x) > swipeThreshold)
                {
                    if (swipeDelta.x > 0)
                    {
                        // Swipe right - go to previous
                        PreviousCard();
                    }
                    else
                    {
                        // Swipe left - go to next
                        NextCard();
                    }
                }
                
                isSwiping = false;
            }
        }
        
        // Mouse input (editor testing)
        #if UNITY_EDITOR
        if (Input.GetMouseButtonDown(0))
        {
            touchStartPos = Input.mousePosition;
            isSwiping = true;
        }
        else if (Input.GetMouseButtonUp(0) && isSwiping)
        {
            Vector2 swipeDelta = (Vector2)Input.mousePosition - touchStartPos;
            
            if (Mathf.Abs(swipeDelta.x) > swipeThreshold)
            {
                if (swipeDelta.x > 0)
                {
                    PreviousCard();
                }
                else
                {
                    NextCard();
                }
            }
            
            isSwiping = false;
        }
        #endif
    }
    
    private void UpdateCarousel()
    {
        if (cardObjects.Count == 0) return;
        
        for (int i = 0; i < cardObjects.Count; i++)
        {
            RectTransform cardRect = cardObjects[i].GetComponent<RectTransform>();
            if (cardRect == null) continue;
            
            // Calculate position relative to current center card
            int offset = i - currentIndex;
            
            // Handle circular wrapping
            if (offset > cardObjects.Count / 2)
                offset -= cardObjects.Count;
            else if (offset < -cardObjects.Count / 2)
                offset += cardObjects.Count;
            
            // Target position
            float targetX = offset * cardSpacing;
            
            // Target scale
            float targetScale = (offset == 0) ? centerScale : sideScale;
            
            // Smoothly interpolate position
            Vector2 currentPos = cardRect.anchoredPosition;
            Vector2 targetPos = new Vector2(targetX, 0);
            cardRect.anchoredPosition = Vector2.Lerp(currentPos, targetPos, Time.deltaTime * animationSpeed);
            
            // Smoothly interpolate scale
            Vector3 currentScale = cardRect.localScale;
            Vector3 targetScaleVec = Vector3.one * targetScale;
            cardRect.localScale = Vector3.Lerp(currentScale, targetScaleVec, Time.deltaTime * animationSpeed);
            
            // Only show cards that are near the center (left, center, right)
            bool isVisible = Mathf.Abs(offset) <= 1;
            cardObjects[i].SetActive(isVisible);
            
            // Only center card is interactable
            Button btn = cardObjects[i].GetComponent<Button>();
            if (btn != null)
            {
                btn.interactable = (offset == 0);
            }
            
            // Set canvas group alpha for fade effect (optional)
            CanvasGroup canvasGroup = cardObjects[i].GetComponent<CanvasGroup>();
            if (canvasGroup == null)
            {
                canvasGroup = cardObjects[i].AddComponent<CanvasGroup>();
            }
            canvasGroup.alpha = (offset == 0) ? 1f : 0.6f;
        }
    }
    
    public void NextCard()
    {
        currentIndex = (currentIndex + 1) % cardObjects.Count;
        Debug.Log($"MenuManager: Moving to card {currentIndex}");
    }
    
    public void PreviousCard()
    {
        currentIndex--;
        if (currentIndex < 0)
            currentIndex = cardObjects.Count - 1;
        Debug.Log($"MenuManager: Moving to card {currentIndex}");
    }
    
    public void SelectCharacter(CharacterData characterData)
    {
        if (characterData == null)
        {
            Debug.LogError("MenuManager: Character data is null!");
            return;
        }
        
        if (string.IsNullOrEmpty(characterData.sceneName))
        {
            Debug.LogError($"MenuManager: Scene name not set for {characterData.characterName}!");
            return;
        }
        
        Debug.Log($"MenuManager: Loading {characterData.sceneName} for {characterData.characterName}");
        SceneManager.LoadScene(characterData.sceneName);
    }
}
