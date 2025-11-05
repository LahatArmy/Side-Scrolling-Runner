using UnityEngine;

[CreateAssetMenu(fileName = "New Character", menuName = "Game/Character Data")]
public class CharacterData : ScriptableObject
{
    [Header("Character Info")]
    public string characterName;
    public Sprite characterImage;
    
    [Header("Stats")]
    [Range(1, 20)]
    public float speed = 10f;
    
    [Header("Skill")]
    public SkillType skillType;
    
    [Header("Scene")]
    public string sceneName; // e.g., "Game_Forest", "Game_City", "Game_Icy"
    
    [Header("Prefab Reference")]
    public GameObject characterPrefab; // Optional: Reference to character prefab
}

public enum SkillType
{
    Magnet,
    Shield,
    Invulnerable
}

