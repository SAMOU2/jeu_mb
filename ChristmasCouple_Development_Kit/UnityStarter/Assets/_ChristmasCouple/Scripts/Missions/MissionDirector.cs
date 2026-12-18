using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using ChristmasCouple.Core;
using ChristmasCouple.Definitions;
using ChristmasCouple.Enemies;
using ChristmasCouple.Progression;

#pragma warning disable UAL0010, UAL0013 // Gestion manuelle du lifecycle statique.

namespace ChristmasCouple.Missions
{
    /// <summary>
    /// Déroulé de la mission 1 « Le sapin s'éteint » (GDD §9) :
    /// 1. Ramasser 3 cristaux lumineux.
    /// 2. Défendre le sapin pendant 3 vagues.
    /// 3. Vainquez le boss Garde-givre.
    /// 4. Récompenses et victoire.
    /// </summary>
    public sealed class MissionDirector : MonoBehaviour
    {
        public static MissionDirector Instance { get; private set; }

        [SerializeField] private MissionDefinition missionAsset;

        private readonly List<CrystalPickup> crystals = new List<CrystalPickup>();
        private Coroutine flow;

        public MissionDefinition Mission { get; private set; }
        public int CrystalsCollected { get; private set; }
        public int CrystalsRequired { get; private set; }
        public int CurrentWave { get; private set; }
        public int TotalWaves { get; private set; }
        public string ObjectiveText { get; private set; } = "";

        public event Action<string> ObjectiveChanged;
        public event Action<int, int> CrystalProgress;

        private void Awake()
        {
            Instance = this;
        }

        public void SetMission(MissionDefinition definition)
        {
            missionAsset = definition;
        }

        public void StartMissionFlow()
        {
            if (flow != null)
                StopCoroutine(flow);

            flow = StartCoroutine(MissionFlow());
        }

        public void ResetMission()
        {
            if (flow != null)
                StopCoroutine(flow);

            flow = null;

            foreach (CrystalPickup crystal in crystals)
            {
                if (crystal != null)
                    Destroy(crystal.gameObject);
            }

            crystals.Clear();
            CrystalsCollected = 0;
            CrystalsRequired = 0;
            CurrentWave = 0;
            SetObjective("");
        }

        public void NotifyCrystalCollected(CrystalPickup crystal)
        {
            CrystalsCollected++;
            CrystalProgress?.Invoke(CrystalsCollected, CrystalsRequired);
        }

        /// <summary>Mission par défaut utilisée si aucun asset n'est assigné.</summary>
        public static MissionDefinition BuildDefaultMission()
        {
            MissionDefinition mission = ScriptableObject.CreateInstance<MissionDefinition>();
            mission.title = "Le sapin s'éteint";
            mission.description = "Récupérez 3 cristaux lumineux, défendez le sapin, puis battez le Garde-givre.";
            mission.crystalCount = 3;
            mission.waves = new List<WaveSpec>
            {
                new WaveSpec
                {
                    label = "Vague 1",
                    spawnInterval = 1.2f,
                    groups = new List<EnemyGroup>
                    {
                        new EnemyGroup { kind = EnemyKind.Flocon, count = 4 }
                    }
                },
                new WaveSpec
                {
                    label = "Vague 2",
                    spawnInterval = 1.1f,
                    groups = new List<EnemyGroup>
                    {
                        new EnemyGroup { kind = EnemyKind.Flocon, count = 3 },
                        new EnemyGroup { kind = EnemyKind.GardeGlacon, count = 2 },
                        new EnemyGroup { kind = EnemyKind.BonhommeDeNeige, count = 1 }
                    }
                },
                new WaveSpec
                {
                    label = "Vague 3",
                    spawnInterval = 1f,
                    groups = new List<EnemyGroup>
                    {
                        new EnemyGroup { kind = EnemyKind.Flocon, count = 3 },
                        new EnemyGroup { kind = EnemyKind.GardeGlacon, count = 2 },
                        new EnemyGroup { kind = EnemyKind.Lutin, count = 2 },
                        new EnemyGroup { kind = EnemyKind.BonhommeDeNeige, count = 2 }
                    }
                }
            };
            mission.bossWave = new WaveSpec
            {
                label = "Garde-givre",
                isBoss = true,
                spawnInterval = 1f,
                groups = new List<EnemyGroup>
                {
                    new EnemyGroup { kind = EnemyKind.BossGardeFivre, count = 1 }
                }
            };
            mission.rewardCoins = 150;
            mission.rewardUnlockId = "decoration:guirlande_1";
            return mission;
        }

        private IEnumerator MissionFlow()
        {
            Mission = missionAsset != null ? missionAsset : BuildDefaultMission();

            CrystalsRequired = Mission.crystalCount;
            CrystalsCollected = 0;
            TotalWaves = Mission.waves.Count;
            CurrentWave = 0;
            Perks.Reset();

            // Phase 1 — cristaux.
            SetObjective("Phase 1 — Ramassez les 3 cristaux lumineux autour du sapin");
            SpawnCrystals();

            while (CrystalsCollected < CrystalsRequired)
                yield return null;

            // Phase 2 — vagues de défense.
            for (int i = 0; i < Mission.waves.Count; i++)
            {
                CurrentWave = i + 1;
                SetObjective($"Phase 2 — Défendez le sapin : vague {i + 1}/{Mission.waves.Count}");
                yield return WaveDirector.Instance.RunWave(Mission.waves[i], i + 1);

                // Pause roguelite : choisissez une amélioration avant la suite.
                if (PerkSystem.Instance != null)
                    yield return PerkSystem.Instance.ChoosePerk();
            }

            // Phase 3 — boss.
            SetObjective("Phase finale — Vainquez le Garde-givre !");
            yield return WaveDirector.Instance.RunWave(Mission.bossWave, Mission.waves.Count + 1);

            // Récompenses et victoire.
            GameManager manager = GameManager.Instance;
            int stars = manager != null ? Mathf.Clamp(3 - manager.DeathsThisMission, 1, 3) : 3;
            int coins = Mission.rewardCoins + 30 * Mission.waves.Count;

            RewardService.Grant(stars, coins, Mission.rewardUnlockId);
            SetObjective("Mission accomplie !");

            if (manager != null)
                manager.Victory(stars, coins);

            flow = null;
        }

        private void SpawnCrystals()
        {
            for (int i = 0; i < CrystalsRequired; i++)
            {
                float angle = Mathf.PI * 2f * i / Mathf.Max(1, CrystalsRequired) + 0.5f;
                Vector3 position = new Vector3(Mathf.Cos(angle), 1f, Mathf.Sin(angle)) * 6.5f;
                crystals.Add(CrystalPickup.Create(position, transform));
            }
        }

        private void SetObjective(string text)
        {
            ObjectiveText = text;
            ObjectiveChanged?.Invoke(text);
        }
    }
}
