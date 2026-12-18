using UnityEngine;
using ChristmasCouple.Enemies;
using ChristmasCouple.Missions;
using ChristmasCouple.Player;
using ChristmasCouple.Save;
using ChristmasCouple.UI;

#pragma warning disable UAL0010, UAL0013 // Gestion manuelle du lifecycle statique.

namespace ChristmasCouple.Core
{
    /// <summary>
    /// Point d'entrée du jeu (TDD §5 Core : GameBootstrap).
    /// Construit le niveau prototype au runtime, crée les managers et l'UI,
    /// puis enchaîne les états Menu → Playing → Results.
    ///
    /// Utilisation : créer une scène vide, ajouter un GameObject avec ce
    /// composant, appuyer sur Play. Tout se construit tout seul.
    /// </summary>
    public sealed class GameBootstrap : MonoBehaviour
    {
        public static GameBootstrap Instance { get; private set; }

        private PrototypeContext context;

        private void Awake()
        {
            Instance = this;

            Application.targetFrameRate = 60;
            Screen.sleepTimeout = SleepTimeout.NeverSleep;

#if UNITY_ANDROID && !UNITY_EDITOR
            Screen.orientation = ScreenOrientation.LandscapeLeft;
#endif

            SaveRepository.Load();

            // Monde placeholder (M1).
            context = PrototypeSceneBuilder.Build();

            // Managers (TDD §5 Core / Enemies / Missions).
            GameObject managers = new GameObject("Managers");
            managers.AddComponent<GameManager>();
            managers.AddComponent<ObjectPool>();

            if (context.ProjectilePrefab != null && ObjectPool.Instance != null)
                ObjectPool.Instance.Prewarm(context.ProjectilePrefab, 16);

            ProjectileTemplate.Set(context.ProjectilePrefab);

            WaveDirector waveDirector = managers.AddComponent<WaveDirector>();
            waveDirector.ConfigureSpawnPoints(context.EnemySpawnPoints);

            managers.AddComponent<MissionDirector>();

            AudioService audio = AudioService.Create();
            audio.PlayAmbience();

            MusicService.Create();
            SkySystem.Create();
            ComboTracker.Create();
            HitStop.Create();
            PerkSystem.Create();
            ChristmasCouple.UI.WorldSpaceHUD.Create();
            ChristmasCouple.UI.TutorialHints.Create();

            // Interface (HUD + contrôles tactiles + écrans).
            GameObject ui = new GameObject("GameUI");
            ui.AddComponent<TouchControls>();
            ui.AddComponent<HUDController>();
            ui.AddComponent<GameUIFlow>().SetBootstrap(this);

            Debug.Log("[ChristmasCouple] Prototype prêt. Menu principal affiché.");
        }

        /// <summary>Démarre (ou redémarre) la mission 1 depuis le début.</summary>
        public void StartMission()
        {
            if (WaveDirector.Instance != null)
                WaveDirector.Instance.ClearAll();

            if (MissionDirector.Instance != null)
                MissionDirector.Instance.ResetMission();

            if (PlayerHealth.Instance != null)
                PlayerHealth.Instance.ResetToSpawn();

            if (GameManager.Instance != null)
                GameManager.Instance.StartMission();

            if (MissionDirector.Instance != null)
                MissionDirector.Instance.StartMissionFlow();
        }

        /// <summary>Retour au menu principal avec nettoyage de la mission.</summary>
        public void ReturnToMenu()
        {
            if (WaveDirector.Instance != null)
                WaveDirector.Instance.ClearAll();

            if (MissionDirector.Instance != null)
                MissionDirector.Instance.ResetMission();

            if (PlayerHealth.Instance != null)
                PlayerHealth.Instance.ResetToSpawn();

            if (GameManager.Instance != null)
                GameManager.Instance.ReturnToMenu();
        }
    }
}
