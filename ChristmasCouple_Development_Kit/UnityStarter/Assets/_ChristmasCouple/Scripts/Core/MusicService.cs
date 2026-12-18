using UnityEngine;

#pragma warning disable UAL0010, UAL0013 // Gestion manuelle du lifecycle statique.

namespace ChristmasCouple.Core
{
    /// <summary>
    /// Musique d'ambiance procédurale : carillon d'hiver en boucle (accords Do–La–Fa–Sol
    /// + mélodie pentatonique), entièrement synthétisé au lancement. Aucun asset requis.
    /// </summary>
    public class MusicService : MonoBehaviour
    {
        private const int SampleRate = 22050;
        private const float LoopLength = 16f;
        private const float BaseVolume = 0.22f;

        public static MusicService Instance { get; private set; }

        private AudioSource source;

        public static void Create()
        {
            GameObject go = new GameObject("MusicService");
            go.AddComponent<MusicService>();
        }

        private void Awake()
        {
            Instance = this;

            source = gameObject.AddComponent<AudioSource>();
            source.clip = ComposeLoop();
            source.loop = true;
            source.playOnAwake = false;
            source.volume = BaseVolume * GameSettings.Volume;
            source.Play();
        }

        private void Update()
        {
            if (source != null)
                source.volume = BaseVolume * GameSettings.Volume;
        }

        private AudioClip ComposeLoop()
        {
            int totalSamples = Mathf.RoundToInt(SampleRate * LoopLength);
            float[] samples = new float[totalSamples];

            // Accords de fond : Do, La, Fa, Sol (une mesure de 4 s chacun).
            float[] chordRoots = { 130.81f, 110f, 87.31f, 98f };

            for (int c = 0; c < 4; c++)
            {
                float start = c * 4f;
                AddNote(samples, start, chordRoots[c], 4.2f, 0.10f);
                AddNote(samples, start, chordRoots[c] * 1.2f, 4.2f, 0.07f);  // tierce
                AddNote(samples, start, chordRoots[c] * 1.5f, 4.2f, 0.06f);  // quinte
            }

            // Mélodie de carillon (Do majeur pentatonique).
            float[] pentatonic = { 261.63f, 293.66f, 329.63f, 392f, 440f, 523.25f, 587.33f, 659.25f };

            Random.State savedState = Random.state;
            Random.InitState(20261224); // déterministe : toujours la même mélodie

            float time = 0.35f;
            while (time < LoopLength - 0.5f)
            {
                if (Random.value < 0.75f)
                {
                    float note = pentatonic[Random.Range(0, pentatonic.Length)];
                    AddNote(samples, time, note, 1.6f, Random.Range(0.06f, 0.12f));
                }
                time += Random.Range(0.45f, 0.85f);
            }

            Random.state = savedState;

            // Léger fondu aux extrémités pour une boucle sans clic.
            int fadeSamples = SampleRate / 8;
            for (int i = 0; i < fadeSamples; i++)
            {
                float t = i / (float)fadeSamples;
                samples[i] *= t;
                samples[totalSamples - 1 - i] *= t;
            }

            AudioClip clip = AudioClip.Create("CarillonHiver", totalSamples, 1, SampleRate, false);
            clip.SetData(samples, 0);
            return clip;
        }

        private static void AddNote(float[] buffer, float startTime, float frequency, float duration, float amplitude)
        {
            int start = Mathf.RoundToInt(startTime * SampleRate);
            int length = Mathf.RoundToInt(duration * SampleRate);

            for (int i = 0; i < length && start + i < buffer.Length; i++)
            {
                float t = i / (float)SampleRate;
                float envelope = Mathf.Exp(-2.2f * t) * Mathf.Min(1f, t * 60f);
                float sample = Mathf.Sin(2f * Mathf.PI * frequency * t) * 0.8f
                             + Mathf.Sin(4f * Mathf.PI * frequency * t) * 0.2f;
                buffer[start + i] += sample * envelope * amplitude;
            }
        }
    }
}
