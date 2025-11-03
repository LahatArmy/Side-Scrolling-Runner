using UnityEditor;
using UnityEngine;
using Project.ScriptableObjects;
using System.IO;

namespace Project.EditorTools
{
    public static class CreateDefaultCharacters
    {
        private const string CharactersFolder = "Assets/_Project/ScriptableObjects/Characters";

        [MenuItem("Tools/Project/Create Default Characters")] 
        public static void Create()
        {
            if (!AssetDatabase.IsValidFolder("Assets/_Project"))
            {
                AssetDatabase.CreateFolder("Assets", "_Project");
            }

            if (!AssetDatabase.IsValidFolder("Assets/_Project/ScriptableObjects"))
            {
                AssetDatabase.CreateFolder("Assets/_Project", "ScriptableObjects");
            }

            if (!AssetDatabase.IsValidFolder(CharactersFolder))
            {
                AssetDatabase.CreateFolder("Assets/_Project/ScriptableObjects", "Characters");
            }

            CreateCharacterAsset("The Forester", 10f, SkillType.Magnet, "Game_Forest.unity");
            CreateCharacterAsset("The Urban Runner", 13f, SkillType.Shield, "Game_City.unity");
            CreateCharacterAsset("The Mountaineer", 8f, SkillType.Invulnerable, "Game_Icy.unity");

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            Debug.Log("[CreateDefaultCharacters] Created/updated default CharacterData assets.");
        }

        private static void CreateCharacterAsset(string displayName, float speed, SkillType skill, string stageScene)
        {
            var path = Path.Combine(CharactersFolder, Sanitize(displayName) + ".asset");
            var existing = AssetDatabase.LoadAssetAtPath<CharacterData>(path);
            if (existing == null)
            {
                var asset = ScriptableObject.CreateInstance<CharacterData>();
                asset.displayName = displayName;
                asset.description = $"{displayName} with {skill} skill.";
                asset.speed = speed;
                asset.skill = skill;
                asset.stageSceneName = stageScene;
                AssetDatabase.CreateAsset(asset, path);
            }
            else
            {
                existing.displayName = displayName;
                existing.description = $"{displayName} with {skill} skill.";
                existing.speed = speed;
                existing.skill = skill;
                existing.stageSceneName = stageScene;
                EditorUtility.SetDirty(existing);
            }
        }

        private static string Sanitize(string name)
        {
            foreach (var c in Path.GetInvalidFileNameChars())
            {
                name = name.Replace(c, '_');
            }
            return name.Replace(' ', '_');
        }
    }
}


