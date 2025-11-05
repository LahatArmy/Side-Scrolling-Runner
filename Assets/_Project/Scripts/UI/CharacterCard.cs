using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class CharacterCard : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private Button cardButton;
    [SerializeField] private Image characterImage;
    [SerializeField] private TextMeshProUGUI characterNameText;
    [SerializeField] private TextMeshProUGUI speedText;
    [SerializeField] private TextMeshProUGUI skillText;
    
    private CharacterData characterData;
    private MenuManager menuManager;
    
    public void Initialize(CharacterData data, MenuManager manager)
    {
        characterData = data;
        menuManager = manager;
        
        // Set up UI elements
        if (characterImage != null && data.characterImage != null)
        {
            characterImage.sprite = data.characterImage;
        }
        
        if (characterNameText != null)
        {
            characterNameText.text = data.characterName;
        }
        
        if (speedText != null)
        {
            speedText.text = $"Speed: {data.speed}";
        }
        
        if (skillText != null)
        {
            skillText.text = $"Skill: {GetSkillDescription(data.skillType)}";
        }
        
        // Set up button click
        if (cardButton != null)
        {
            cardButton.onClick.RemoveAllListeners();
            cardButton.onClick.AddListener(OnCardClicked);
        }
    }
    
    private string GetSkillDescription(SkillType skill)
    {
        switch (skill)
        {
            case SkillType.Magnet:
                return "Magnet - Pulls nearby coins automatically";
            case SkillType.Shield:
                return "Shield - Protects from one obstacle hit";
            case SkillType.Invulnerable:
                return "Invulnerable - Immune to all damage";
            default:
                return "Unknown Skill";
        }
    }
    
    private void OnCardClicked()
    {
        if (characterData != null && menuManager != null)
        {
            menuManager.SelectCharacter(characterData);
        }
    }
    
    public CharacterData GetCharacterData()
    {
        return characterData;
    }
}

