using System.Collections.Generic;
using UnityEngine;
using ChristmasCouple.Enemies;

namespace ChristmasCouple.Definitions
{
    /// <summary>Définition de personnage (TDD §7 ScriptableObjects).</summary>
    [CreateAssetMenu(menuName = "ChristmasCouple/Character Definition", fileName = "CharacterDefinition")]
    public sealed class CharacterDefinition : ScriptableObject
    {
        public string id = "character";
        public GameObject prefab;
        [Min(0f)] public float moveSpeed = 4.5f;
        [Min(1f)] public float maxHealth = 100f;
        public Sprite icon;
    }

    /// <summary>Définition d'ennemi (TDD §7 ScriptableObjects).</summary>
    [CreateAssetMenu(menuName = "ChristmasCouple/Enemy Definition", fileName = "EnemyDefinition")]
    public sealed class EnemyDefinition : ScriptableObject
    {
        public EnemyKind kind = EnemyKind.Flocon;
        public GameObject prefab;
        [Min(1f)] public float maxHealth = 30f;
        [Min(0f)] public float moveSpeed = 3.5f;
        [Min(0f)] public float damage = 8f;
        [Min(0f)] public float reward = 10f;
    }

    /// <summary>Définition de compétence (TDD §7 ScriptableObjects).</summary>
    [CreateAssetMenu(menuName = "ChristmasCouple/Ability Definition", fileName = "AbilityDefinition")]
    public sealed class AbilityDefinition : ScriptableObject
    {
        public string id = "ability";
        [Min(0f)] public float cooldown = 10f;
        [Min(0f)] public float cost = 0f;
        [Min(0f)] public float range = 5f;
        [TextArea] public string effectDescription = "";
    }

    /// <summary>Groupe d'apparition au sein d'une vague.</summary>
    [System.Serializable]
    public sealed class EnemyGroup
    {
        public EnemyKind kind = EnemyKind.Flocon;
        [Min(1)] public int count = 1;
    }

    /// <summary>Vague d'ennemis.</summary>
    [System.Serializable]
    public sealed class WaveSpec
    {
        public string label = "Vague";
        public List<EnemyGroup> groups = new List<EnemyGroup>();
        [Min(0.1f)] public float spawnInterval = 1.2f;
        public bool isBoss;
    }

    /// <summary>Définition de mission (TDD §7 ScriptableObjects).</summary>
    [CreateAssetMenu(menuName = "ChristmasCouple/Mission Definition", fileName = "MissionDefinition")]
    public sealed class MissionDefinition : ScriptableObject
    {
        public string title = "Le sapin s'éteint";
        [TextArea] public string description = "Récupérez les cristaux, défendez le sapin, vainquez le Garde-givre.";
        [Min(1)] public int crystalCount = 3;
        public List<WaveSpec> waves = new List<WaveSpec>();
        public WaveSpec bossWave = new WaveSpec { label = "Boss", isBoss = true };
        [Min(0)] public int rewardCoins = 120;
        public string rewardUnlockId = "decoration:guirlande_1";
    }
}
