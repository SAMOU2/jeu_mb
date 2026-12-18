using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

#pragma warning disable UAL0010, UAL0013 // Gestion manuelle du lifecycle statique.

namespace ChristmasCouple.Save
{
    /// <summary>Profil local du joueur (TDD §5 Save : PlayerProfile).</summary>
    [Serializable]
    public sealed class PlayerProfile
    {
        public string playerName = "Joueur";
        public bool leftHanded;
        public float cameraSensitivity = 1f;
        public float volume = 0.8f;
    }

    /// <summary>Progression (TDD §5 Save : ProgressionData).</summary>
    [Serializable]
    public sealed class ProgressionData
    {
        public int coins;
        public int stars;
        public int missionsCompleted;
        public List<string> unlockedDecorations = new List<string>();
    }

    /// <summary>
    /// Sauvegarde locale JSON (TDD §5 Save : SaveRepository).
    /// Le cloud save viendra plus tard sur cette même interface.
    /// </summary>
    public static class SaveRepository
    {
        [Serializable]
        private sealed class SaveFile
        {
            public PlayerProfile profile = new PlayerProfile();
            public ProgressionData progression = new ProgressionData();
        }

        private static SaveFile data;

        private static string FilePath =>
            Path.Combine(Application.persistentDataPath, "christmascouple_save.json");

        public static PlayerProfile Profile
        {
            get
            {
                EnsureLoaded();
                return data.profile;
            }
        }

        public static ProgressionData Progression
        {
            get
            {
                EnsureLoaded();
                return data.progression;
            }
        }

        public static void Load()
        {
            EnsureLoaded();
        }

        public static void Save()
        {
            EnsureLoaded();

            data.profile.cameraSensitivity = ChristmasCouple.Core.GameSettings.MouseSensitivity;
            data.profile.volume = ChristmasCouple.Core.GameSettings.Volume;

            try
            {
                File.WriteAllText(FilePath, JsonUtility.ToJson(data, true));
            }
            catch (Exception exception)
            {
                Debug.LogWarning($"[ChristmasCouple] Sauvegarde impossible : {exception.Message}");
            }
        }

        private static void EnsureLoaded()
        {
            if (data != null)
                return;

            try
            {
                if (File.Exists(FilePath))
                    data = JsonUtility.FromJson<SaveFile>(File.ReadAllText(FilePath));
            }
            catch (Exception exception)
            {
                Debug.LogWarning($"[ChristmasCouple] Lecture de la sauvegarde impossible : {exception.Message}");
            }

            if (data == null) data = new SaveFile();
            if (data.profile == null) data.profile = new PlayerProfile();
            if (data.progression == null) data.progression = new ProgressionData();
            if (data.progression.unlockedDecorations == null)
                data.progression.unlockedDecorations = new List<string>();

            ChristmasCouple.Core.GameSettings.MouseSensitivity = data.profile.cameraSensitivity;
            ChristmasCouple.Core.GameSettings.Volume = data.profile.volume;
        }
    }
}
