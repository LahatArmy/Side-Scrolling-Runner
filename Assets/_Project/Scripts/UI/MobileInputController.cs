using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

/// <summary>
/// Handles mobile input controls for jump and slide.
/// Works with both UI buttons and touch gestures.
/// </summary>
public class MobileInputController : MonoBehaviour
{
    [Header("Control Buttons")]
    [SerializeField] private Button jumpButton;
    [SerializeField] private Button slideButton;
    
    [Header("References")]
    [SerializeField] private PlayerController playerController;
    
    [Header("Touch Settings")]
    [SerializeField] private bool enableTouchGestures = true;
    [SerializeField] private float swipeThreshold = 50f;

    [Header("Gameplay State")]
    [SerializeField] private bool allowInputDuringCountdown = true;
    
    [Header("Button Feedback")]
    [SerializeField] private float buttonScaleFeedback = 0.9f;
    [SerializeField] private float feedbackDuration = 0.1f;
    
    private Vector2 touchStartPosition;
    private bool isTouching = false;
    
    private void Start()
    {
        SetupButtons();
    }
    
    private void SetupButtons()
    {
        // Setup Jump Button
        if (jumpButton != null)
        {
            jumpButton.onClick.AddListener(OnJumpButtonPressed);
            
            // Add visual feedback
            AddButtonFeedback(jumpButton);
        }
        else
        {
            Debug.LogWarning("MobileInputController: Jump button not assigned!");
        }
        
        // Setup Slide Button
        if (slideButton != null)
        {
            slideButton.onClick.AddListener(OnSlideButtonPressed);
            
            // Add visual feedback
            AddButtonFeedback(slideButton);
        }
        else
        {
            Debug.LogWarning("MobileInputController: Slide button not assigned!");
        }
    }
    
    private void Update()
    {
        // Handle touch gestures (optional, in addition to buttons)
        if (enableTouchGestures)
        {
            HandleTouchGestures();
        }
        
        // Handle keyboard input (for testing in editor)
        #if UNITY_EDITOR
        HandleKeyboardInput();
        #endif
    }
    
    private void HandleTouchGestures()
    {
        if (Input.touchCount > 0)
        {
            Touch touch = Input.GetTouch(0);
            
            switch (touch.phase)
            {
                case TouchPhase.Began:
                    touchStartPosition = touch.position;
                    isTouching = true;
                    break;
                    
                case TouchPhase.Ended:
                    if (isTouching)
                    {
                        Vector2 swipeDelta = touch.position - touchStartPosition;
                        
                        // Vertical swipes
                        if (Mathf.Abs(swipeDelta.y) > swipeThreshold)
                        {
                            if (swipeDelta.y > 0)
                            {
                                // Swipe up - Jump
                                OnJumpButtonPressed();
                            }
                            else
                            {
                                // Swipe down - Slide
                                OnSlideButtonPressed();
                            }
                        }
                    }
                    isTouching = false;
                    break;
            }
        }
    }
    
    private void HandleKeyboardInput()
    {
        // Space or Up Arrow - Jump
        if (Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.UpArrow) || Input.GetKeyDown(KeyCode.W))
        {
            OnJumpButtonPressed();
        }
        
        // Down Arrow or S - Slide
        if (Input.GetKeyDown(KeyCode.DownArrow) || Input.GetKeyDown(KeyCode.S))
        {
            OnSlideButtonPressed();
        }
    }
    
    private bool CanProcessInput(string action)
    {
        if (playerController == null)
        {
            Debug.LogWarning($"MobileInputController: Cannot {action} because PlayerController is missing.");
            return false;
        }

        GameManager gm = GameManager.Instance;

        if (gm == null)
        {
            Debug.LogWarning($"MobileInputController: GameManager instance is missing. Allowing {action} the player anyway.");
            return true;
        }

        GameState state = gm.GetCurrentState();

        if (state == GameState.GamePlaying)
        {
            return true;
        }

        if (allowInputDuringCountdown && (state == GameState.GameStarting || state == GameState.GameLoading))
        {
            return true;
        }

        Debug.Log($"MobileInputController: Ignoring {action} input while game state is {state}.");
        return false;
    }

    private void OnJumpButtonPressed()
    {
        if (!CanProcessInput("jump"))
        {
            return;
        }

        playerController.Jump();
        Debug.Log("MobileInputController: Jump!");
    }

    private void OnSlideButtonPressed()
    {
        if (!CanProcessInput("slide"))
        {
            return;
        }

        playerController.Slide();
        Debug.Log("MobileInputController: Slide!");
    }
    
    private void AddButtonFeedback(Button button)
    {
        if (button == null) return;
        
        // Add event trigger for visual feedback
        EventTrigger trigger = button.gameObject.GetComponent<EventTrigger>();
        if (trigger == null)
        {
            trigger = button.gameObject.AddComponent<EventTrigger>();
        }
        
        // Pointer Down
        EventTrigger.Entry pointerDown = new EventTrigger.Entry();
        pointerDown.eventID = EventTriggerType.PointerDown;
        pointerDown.callback.AddListener((data) => { OnButtonPressed(button); });
        trigger.triggers.Add(pointerDown);
        
        // Pointer Up
        EventTrigger.Entry pointerUp = new EventTrigger.Entry();
        pointerUp.eventID = EventTriggerType.PointerUp;
        pointerUp.callback.AddListener((data) => { OnButtonReleased(button); });
        trigger.triggers.Add(pointerUp);
    }
    
    private void OnButtonPressed(Button button)
    {
        // Scale down for feedback
        StartCoroutine(ScaleButton(button.transform, buttonScaleFeedback));
    }
    
    private void OnButtonReleased(Button button)
    {
        // Scale back to normal
        StartCoroutine(ScaleButton(button.transform, 1f));
    }
    
    private System.Collections.IEnumerator ScaleButton(Transform buttonTransform, float targetScale)
    {
        Vector3 originalScale = Vector3.one;
        Vector3 target = Vector3.one * targetScale;
        
        float elapsed = 0f;
        Vector3 startScale = buttonTransform.localScale;
        
        while (elapsed < feedbackDuration)
        {
            elapsed += Time.unscaledDeltaTime;
            buttonTransform.localScale = Vector3.Lerp(startScale, target, elapsed / feedbackDuration);
            yield return null;
        }
        
        buttonTransform.localScale = target;
    }
    
    /// <summary>
    /// Enable or disable controls
    /// </summary>
    public void SetControlsEnabled(bool enabled)
    {
        if (jumpButton != null)
        {
            jumpButton.interactable = enabled;
        }
        
        if (slideButton != null)
        {
            slideButton.interactable = enabled;
        }
    }
}

