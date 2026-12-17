using UnityEngine;
using ChristmasCouple.Save;

namespace ChristmasCouple.Progression
{
    /// <summary>
    /// Attribution des récompenses (TDD §5 Missions/Progression : RewardService).
    /// Une seule attribution par mission — jamais de pay-to-win (GDD §7).
    /// </summary>
    public static class RewardService
    {
        public static void Grant(int stars, int coins, string unlockId)
        {
            ProgressionData progression = SaveRepository.Progression;

            progression.stars += stars;
            progression.coins += coins;
            progression.missionsCompleted++;

            if (!string.IsNullOrEmpty(unlockId) && !progression.unlockedDecorations.Contains(unlockId))
                progression.unlockedDecorations.Add(unlockId);

            SaveRepository.Save();

            Debug.Log($"[ChristmasCouple] Récompenses : {stars} étoiles, {coins} flocons, déblocage « {unlockId} ».");
        }
    }
}
