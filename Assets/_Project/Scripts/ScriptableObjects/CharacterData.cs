using UnityEngine;

namespace Project.ScriptableObjects
{
    public enum SkillType
    {
        Magnet = 0,
        Shield = 1,
        Invulnerable = 2
    }

    [CreateAssetMenu(fileName = "CharacterData", menuName = "Project/Character Data", order = 0)]
    public class CharacterData : ScriptableObject
    {
        public string displayName;
        [TextArea]
        public string description;

        [Header("Stats")]
        [Min(0f)] public float speed = 10f;
        public SkillType skill = SkillType.Magnet;

        [Header("References")]
        public GameObject characterPrefab;
        public Sprite icon;

        [Header("Stage")] 
        public string stageSceneName;
    }
}


