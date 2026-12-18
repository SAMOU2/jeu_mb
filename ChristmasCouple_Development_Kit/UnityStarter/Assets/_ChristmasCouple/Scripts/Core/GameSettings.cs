#pragma warning disable UAL0010, UAL0013 // Gestion manuelle du lifecycle statique.

namespace ChristmasCouple.Core
{
    /// <summary>
    /// Réglages du joueur (souris, volume), persistés dans la sauvegarde.
    /// </summary>
    public static class GameSettings
    {
        public static float MouseSensitivity = 1f;
        public static float Volume = 0.8f;
    }
}
