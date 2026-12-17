using UnityEngine;

namespace ChristmasCouple.Combat
{
    /// <summary>Faction d'une entité. Pas de dégâts entre joueurs (GDD §6).</summary>
    public enum Faction
    {
        Player,
        Enemy
    }

    /// <summary>Contrat de dégâts du TDD : les dégâts circulent avec leur source.</summary>
    public readonly struct DamageInfo
    {
        public readonly float Amount;
        public readonly Faction Source;
        public readonly Vector3 Point;
        public readonly GameObject Instigator;

        public DamageInfo(float amount, Faction source, Vector3 point, GameObject instigator)
        {
            Amount = amount;
            Source = source;
            Point = point;
            Instigator = instigator;
        }
    }

    public interface IDamageable
    {
        Faction Team { get; }
        bool IsAlive { get; }
        void TakeDamage(in DamageInfo damage);
    }
}
