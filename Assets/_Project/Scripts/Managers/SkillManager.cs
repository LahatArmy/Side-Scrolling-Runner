using UnityEngine;
using System;

/// <summary>
/// Manages character skills (Magnet, Shield, Invulnerable).
/// Handles skill activation, duration, and effects.
/// </summary>
public class SkillManager : MonoBehaviour
{
    [Header("Skill Settings")]
    [SerializeField] private float skillDuration = 10f;
    [SerializeField] private int specialItemsRequired = 10;
    
    [Header("Magnet Settings")]
    [SerializeField] private float magnetRange = 10f;
    [SerializeField] private float magnetPullSpeed = 15f;
    
    [Header("References")]
    [SerializeField] private PlayerState playerState;
    [SerializeField] private PlayerController playerController;
    [SerializeField] private HUDController hudController;
    [SerializeField] private CharacterData characterData;
    
    [Header("VFX (Optional)")]
    [SerializeField] private GameObject magnetVFX;
    [SerializeField] private GameObject shieldVFX;
    [SerializeField] private GameObject invulnerableVFX;

    [Header("Fallback Indicator Settings")]
    [SerializeField] private bool createFallbackIndicators = true;
    [SerializeField] private Color magnetIndicatorColor = new Color(0.35f, 0.85f, 1f, 0.6f);
    [SerializeField] private float magnetIndicatorRadius = 3.2f;
    [SerializeField] private float magnetIndicatorHeightOffset = 0.1f;
    [SerializeField] private Color shieldIndicatorColor = new Color(0f, 0.7f, 1f, 0.65f);
    [SerializeField] private float shieldIndicatorRadius = 1.4f;
    [SerializeField] private float shieldIndicatorHeightOffset = 0.2f;
    [SerializeField] private Color invulnerableIndicatorColor = new Color(1f, 0.85f, 0.2f, 0.65f);
    [SerializeField] private float invulnerableIndicatorRadius = 1.1f;
    [SerializeField] private float invulnerableIndicatorHeightOffset = 0.5f;
    [SerializeField, Range(0.02f, 0.3f)] private float indicatorLineWidth = 0.08f;
    [SerializeField, Range(8, 64)] private int indicatorSegments = 32;
    [SerializeField] private float fallbackIndicatorRotationSpeed = 85f;
    
    // Skill state
    private bool isSkillActive = false;
    private SkillType currentSkillType;
    private float skillTimer = 0f;
    private GameObject currentVFX;
    private bool usingFallbackVFX = false;
    private Material indicatorSharedMaterial;
    
    // Shield state
    private bool hasShield = false;
    
    // Events
    public event Action<SkillType> OnSkillActivated;
    public event Action<SkillType> OnSkillDeactivated;
    
    private void Start()
    {
        Initialize();
    }
    
    private void Initialize()
    {
        // Get character skill type
        if (characterData != null)
        {
            currentSkillType = characterData.skillType;
        }
        
        if (playerController == null)
        {
            playerController = GetComponent<PlayerController>();
        }

        if (playerState == null)
        {
            playerState = GetComponent<PlayerState>();
        }

        // Subscribe to special item collection
        if (playerState != null)
        {
            playerState.OnSpecialItemCollected += CheckSkillActivation;
        }
    }
    
    private void Update()
    {
        if (isSkillActive)
        {
            HandleActiveSkill();
            UpdateSkillTimer();
        }
    }
    
    private void CheckSkillActivation(int specialItems)
    {
        // Auto-activate skill when threshold is reached
        if (specialItems >= specialItemsRequired && !isSkillActive)
        {
            ActivateSkill();
        }
    }
    
    private void ActivateSkill()
    {
        isSkillActive = true;
        skillTimer = skillDuration;
        
        // Reset special items counter
        if (playerState != null)
        {
            playerState.ResetSpecialItems();
        }
        
        // Activate specific skill effect
        switch (currentSkillType)
        {
            case SkillType.Magnet:
                ActivateMagnet();
                break;
            case SkillType.Shield:
                ActivateShield();
                break;
            case SkillType.Invulnerable:
                ActivateInvulnerable();
                break;
        }
        
        OnSkillActivated?.Invoke(currentSkillType);
        Debug.Log($"SkillManager: {currentSkillType} skill activated!");
    }
    
    private void HandleActiveSkill()
    {
        switch (currentSkillType)
        {
            case SkillType.Magnet:
                HandleMagnet();
                break;
        }

        if (usingFallbackVFX && currentVFX != null)
        {
            currentVFX.transform.Rotate(Vector3.up, fallbackIndicatorRotationSpeed * Time.deltaTime, Space.Self);
        }
    }
    
    private void UpdateSkillTimer()
    {
        skillTimer -= Time.deltaTime;
        
        // Update HUD
        if (hudController != null)
        {
            hudController.ShowSkillTimer(skillDuration, skillTimer);
        }
        
        // Check if skill ended
        if (skillTimer <= 0)
        {
            DeactivateSkill();
        }
    }
    
    private void DeactivateSkill()
    {
        isSkillActive = false;
        skillTimer = 0f;
        
        // Deactivate specific skill effect
        switch (currentSkillType)
        {
            case SkillType.Magnet:
                DeactivateMagnet();
                break;
            case SkillType.Shield:
                DeactivateShield();
                break;
            case SkillType.Invulnerable:
                DeactivateInvulnerable();
                break;
        }
        
        // Hide HUD timer
        if (hudController != null)
        {
            hudController.HideSkillTimer();
        }
        
        OnSkillDeactivated?.Invoke(currentSkillType);
        Debug.Log($"SkillManager: {currentSkillType} skill deactivated");
    }
    
    // ========== MAGNET SKILL ==========
    private void ActivateMagnet()
    {
        ClearCurrentVFX();

        if (magnetVFX != null && playerController != null)
        {
            currentVFX = Instantiate(magnetVFX, playerController.transform);
            usingFallbackVFX = false;
        }
        else
        {
            currentVFX = SpawnFallbackIndicator("MagnetIndicator", magnetIndicatorColor, magnetIndicatorRadius, magnetIndicatorHeightOffset);
        }
    }
    
    private void HandleMagnet()
    {
        if (playerController == null) return;
        
        // Find all coins in range
        Collider[] colliders = Physics.OverlapSphere(playerController.transform.position, magnetRange);
        
        foreach (Collider col in colliders)
        {
            if (col.CompareTag("Coin"))
            {
                // Pull coin towards player
                Vector3 direction = (playerController.transform.position - col.transform.position).normalized;
                col.transform.position += direction * magnetPullSpeed * Time.deltaTime;
            }
        }
    }
    
    private void DeactivateMagnet()
    {
        ClearCurrentVFX();
    }
    
    // ========== SHIELD SKILL ==========
    private void ActivateShield()
    {
        hasShield = true;
        
        ClearCurrentVFX();

        if (shieldVFX != null && playerController != null)
        {
            currentVFX = Instantiate(shieldVFX, playerController.transform);
            usingFallbackVFX = false;
        }
        else
        {
            currentVFX = SpawnFallbackIndicator("ShieldIndicator", shieldIndicatorColor, shieldIndicatorRadius, shieldIndicatorHeightOffset);
        }
    }
    
    private void DeactivateShield()
    {
        hasShield = false;

        ClearCurrentVFX();
    }
    
    /// <summary>
    /// Check if shield is active and consume it if hit
    /// </summary>
    public bool ConsumeShield()
    {
        if (hasShield)
        {
            Debug.Log("SkillManager: Shield consumed!");
            DeactivateSkill();
            return true;
        }
        return false;
    }
    
    // ========== INVULNERABLE SKILL ==========
    private void ActivateInvulnerable()
    {
        // Set player invincible for duration
        if (playerState != null)
        {
            playerState.StartInvincibility(skillDuration);
        }
        
        ClearCurrentVFX();

        if (invulnerableVFX != null && playerController != null)
        {
            currentVFX = Instantiate(invulnerableVFX, playerController.transform);
            usingFallbackVFX = false;
        }
        else
        {
            currentVFX = SpawnFallbackIndicator("InvulnerableIndicator", invulnerableIndicatorColor, invulnerableIndicatorRadius, invulnerableIndicatorHeightOffset);
        }
    }
    
    private void DeactivateInvulnerable()
    {
        ClearCurrentVFX();
    }
    
    // Getters
    public bool IsSkillActive() => isSkillActive;
    public SkillType GetCurrentSkillType() => currentSkillType;
    public bool HasShield() => hasShield;
    
    private void OnDestroy()
    {
        if (playerState != null)
        {
            playerState.OnSpecialItemCollected -= CheckSkillActivation;
        }

        ClearCurrentVFX();

        if (indicatorSharedMaterial != null)
        {
            Destroy(indicatorSharedMaterial);
            indicatorSharedMaterial = null;
        }
    }
    
    private void OnDrawGizmos()
    {
        // Visualize magnet range when active
        if (isSkillActive && currentSkillType == SkillType.Magnet && playerController != null)
        {
            Gizmos.color = Color.cyan;
            Gizmos.DrawWireSphere(playerController.transform.position, magnetRange);
        }
    }

    private void ClearCurrentVFX()
    {
        if (currentVFX != null)
        {
            Destroy(currentVFX);
            currentVFX = null;
        }

        usingFallbackVFX = false;
    }

    private GameObject SpawnFallbackIndicator(string name, Color color, float radius, float heightOffset)
    {
        if (!createFallbackIndicators)
        {
            return null;
        }

        Transform anchor = playerController != null ? playerController.transform : transform;

        GameObject indicator = new GameObject(name);
        indicator.transform.SetParent(anchor, false);
        indicator.transform.localPosition = Vector3.up * heightOffset;

        LineRenderer lineRenderer = indicator.AddComponent<LineRenderer>();
        lineRenderer.useWorldSpace = false;
        lineRenderer.loop = true;
        lineRenderer.positionCount = Mathf.Max(3, indicatorSegments);
        lineRenderer.widthMultiplier = indicatorLineWidth;
        lineRenderer.alignment = LineAlignment.View;
        lineRenderer.numCornerVertices = 4;
        lineRenderer.numCapVertices = 4;

        if (indicatorSharedMaterial == null)
        {
            Shader shader = Shader.Find("Sprites/Default");
            if (shader != null)
            {
                indicatorSharedMaterial = new Material(shader)
                {
                    name = "SkillIndicatorMaterial"
                };
            }
        }

        if (indicatorSharedMaterial != null)
        {
            lineRenderer.sharedMaterial = indicatorSharedMaterial;
        }

        lineRenderer.startColor = color;
        lineRenderer.endColor = color;

        Vector3[] points = new Vector3[lineRenderer.positionCount];
        for (int i = 0; i < points.Length; i++)
        {
            float angle = (float)i / points.Length * Mathf.PI * 2f;
            points[i] = new Vector3(Mathf.Cos(angle) * radius, 0f, Mathf.Sin(angle) * radius);
        }

        lineRenderer.SetPositions(points);

        usingFallbackVFX = true;
        return indicator;
    }
}

