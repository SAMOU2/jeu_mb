using System;
using UnityEngine;

#pragma warning disable UAL0010, UAL0013 // Gestion manuelle du lifecycle statique.

namespace ChristmasCouple.Core
{
    public enum GameState
    {
        Menu,
        Playing,
        Paused,
        Results
    }

    /// <summary>Machine à états globale (TDD §5 Core : GameStateMachine).</summary>
    public sealed class GameManager : MonoBehaviour
    {
        public static GameManager Instance { get; private set; }

        public GameState State { get; private set; } = GameState.Menu;
        public int LivesLeft { get; private set; } = 3;
        public int DeathsThisMission { get; private set; }
        public int Stars { get; private set; }
        public int Coins { get; private set; }
        public bool MissionVictory { get; private set; }

        public event Action<GameState> StateChanged;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
        }

        public void StartMission()
        {
            LivesLeft = 3;
            DeathsThisMission = 0;
            Stars = 0;
            Coins = 0;
            MissionVictory = false;
            SetState(GameState.Playing);
        }

        public void RegisterDeath()
        {
            DeathsThisMission++;
            LivesLeft = Mathf.Max(0, LivesLeft - 1);
        }

        public void Pause()
        {
            if (State == GameState.Playing)
                SetState(GameState.Paused);
        }

        public void Resume()
        {
            if (State == GameState.Paused)
                SetState(GameState.Playing);
        }

        public void Victory(int stars, int coins)
        {
            Stars = stars;
            Coins = coins;
            MissionVictory = true;
            SetState(GameState.Results);
        }

        public void Defeat()
        {
            MissionVictory = false;
            SetState(GameState.Results);
        }

        public void ReturnToMenu()
        {
            SetState(GameState.Menu);
        }

        private void SetState(GameState next)
        {
            State = next;
            Time.timeScale = next == GameState.Paused ? 0f : 1f;
            StateChanged?.Invoke(next);
        }
    }
}
