using UnityEngine;

namespace ChristmasCouple.Combat
{
    /// <summary>Recharge simple de capacité (TDD §5 Combat).</summary>
    public sealed class CooldownController
    {
        private float readyTime;

        public bool IsReady => Time.time >= readyTime;

        public float Remaining => Mathf.Max(0f, readyTime - Time.time);

        public float Remaining01(float duration)
        {
            if (duration <= 0f)
                return 0f;

            return Mathf.Clamp01(Remaining / duration);
        }

        public void Start(float duration)
        {
            readyTime = Time.time + Mathf.Max(0f, duration);
        }
    }
}
