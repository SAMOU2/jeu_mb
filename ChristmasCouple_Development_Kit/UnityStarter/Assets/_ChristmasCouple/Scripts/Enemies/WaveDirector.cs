using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using ChristmasCouple.Definitions;
using Random = UnityEngine.Random;

#pragma warning disable UAL0010, UAL0013 // Gestion manuelle du lifecycle statique.

namespace ChristmasCouple.Enemies
{
    /// <summary>
    /// Vague d'ennemis (TDD §5 Enemies : WaveDirector).
    /// Déclenche l'apparition par groupes et attend que le champ soit dégagé.
    /// </summary>
    public sealed class WaveDirector : MonoBehaviour
    {
        public static WaveDirector Instance { get; private set; }

        private readonly List<Transform> spawnPoints = new List<Transform>();
        private readonly List<EnemyHealth> alive = new List<EnemyHealth>();

        public int AliveEnemies => alive.Count;
        public bool WaveRunning { get; private set; }

        public event Action<int> WaveStarted;
        public event Action<int> WaveCleared;

        private void Awake()
        {
            Instance = this;
        }

        public void ConfigureSpawnPoints(IEnumerable<Transform> points)
        {
            spawnPoints.Clear();

            foreach (Transform point in points)
            {
                if (point != null)
                    spawnPoints.Add(point);
            }
        }

        public IEnumerator RunWave(WaveSpec spec, int waveIndex)
        {
            WaveRunning = true;
            WaveStarted?.Invoke(waveIndex);

            foreach (EnemyGroup group in spec.groups)
            {
                for (int i = 0; i < group.count; i++)
                {
                    Spawn(group.kind);
                    yield return new WaitForSeconds(spec.spawnInterval);
                }
            }

            while (alive.Count > 0)
                yield return null;

            WaveRunning = false;
            WaveCleared?.Invoke(waveIndex);
        }

        private void Spawn(EnemyKind kind)
        {
            Vector3 position;

            if (spawnPoints.Count > 0)
            {
                Transform point = spawnPoints[Random.Range(0, spawnPoints.Count)];
                Vector3 jitter = Random.insideUnitSphere * 1.5f;
                jitter.y = 0f;
                position = point.position + jitter;
            }
            else
            {
                position = new Vector3(Random.Range(-12f, 12f), 0.1f, 12f);
            }

            position.y = 0.1f;

            GameObject enemy = EnemyFactory.Create(kind, position);
            EnemyHealth enemyHealth = enemy.GetComponent<EnemyHealth>();

            if (enemyHealth != null)
            {
                alive.Add(enemyHealth);
                enemyHealth.Died += OnEnemyDied;
            }
        }

        private void OnEnemyDied(EnemyHealth enemy)
        {
            alive.Remove(enemy);

            if (enemy != null)
                enemy.Died -= OnEnemyDied;
        }

        public void ClearAll()
        {
            StopAllCoroutines();
            WaveRunning = false;
            alive.Clear();
            EnemyHealth.ClearAll();
        }
    }
}
