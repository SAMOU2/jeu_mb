using UnityEngine;

namespace ChristmasCouple.Core
{
    public sealed class GameBootstrap : MonoBehaviour
    {
        private void Awake()
        {
            Application.targetFrameRate = 60;
            Screen.sleepTimeout = SleepTimeout.NeverSleep;
            Screen.orientation = ScreenOrientation.LandscapeLeft;

            Debug.Log("[ChristmasCouple] Bootstrap complete.");
        }
    }
}
