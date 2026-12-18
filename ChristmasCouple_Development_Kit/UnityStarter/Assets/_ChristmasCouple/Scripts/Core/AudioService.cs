using System.Collections.Generic;
using UnityEngine;

#pragma warning disable UAL0010, UAL0013 // Gestion manuelle du lifecycle statique.

namespace ChristmasCouple.Core
{
    /// <summary>
    /// Effets sonores procéduraux (générés au lancement, aucun asset requis) :
    /// tirs, impacts, cristaux, nova, morts, vagues + vent d'hiver en boucle.
    /// </summary>
    public sealed class AudioService : MonoBehaviour
    {
        public static AudioService Instance { get; private set; }

        private AudioSource sfxSource;
        private AudioSource ambienceSource;
        private readonly Dictionary<string, AudioClip> clips = new Dictionary<string, AudioClip>();

        public static AudioService Create()
        {
            GameObject go = new GameObject("AudioService");
            return go.AddComponent<AudioService>();
        }

        private void Awake()
        {
            Instance = this;

            sfxSource = gameObject.AddComponent<AudioSource>();
            sfxSource.playOnAwake = false;
            sfxSource.spatialBlend = 0f;

            ambienceSource = gameObject.AddComponent<AudioSource>();
            ambienceSource.playOnAwake = false;
            ambienceSource.loop = true;
            ambienceSource.volume = 0.10f * GameSettings.Volume;

            BuildClips();
        }

        public void PlayAmbience()
        {
            if (ambienceSource != null && !ambienceSource.isPlaying && clips.TryGetValue("wind", out AudioClip wind))
            {
                ambienceSource.clip = wind;
                ambienceSource.Play();
            }
        }

        private void Update()
        {
            if (ambienceSource != null)
                ambienceSource.volume = 0.10f * GameSettings.Volume;
        }

        public void Play(string id, float volume = 1f, float pitchVariation = 0.08f)
        {
            if (sfxSource == null || !clips.TryGetValue(id, out AudioClip clip))
                return;

            sfxSource.pitch = 1f + Random.Range(-pitchVariation, pitchVariation);
            sfxSource.PlayOneShot(clip, volume * GameSettings.Volume);
        }

        private void BuildClips()
        {
            clips["throw"] = Synthesize("throw", 0.16f,
                t => Sweep(t, 0.16f, 620f, 180f, 0.32f) + Noise(t, 0.06f) * 0.10f);

            clips["hit"] = Synthesize("hit", 0.11f,
                t => Tone(t, 0.11f, 150f, 0.45f) + Noise(t, 0.05f) * 0.30f);

            clips["hurt"] = Synthesize("hurt", 0.18f,
                t => Sweep(t, 0.18f, 320f, 120f, 0.32f));

            clips["pickup"] = Synthesize("pickup", 0.34f,
                t => t < 0.12f
                    ? Tone(t, 0.12f, 880f, 0.28f)
                    : Tone(t - 0.12f, 0.22f, 1174f, 0.26f));

            clips["nova"] = Synthesize("nova", 0.5f,
                t => Sweep(t, 0.5f, 200f, 900f, 0.26f) + Noise(t, 0.25f) * 0.08f);

            clips["death"] = Synthesize("death", 0.3f,
                t => Sweep(t, 0.3f, 400f, 90f, 0.32f) + Noise(t, 0.12f) * 0.15f);

            clips["ui"] = Synthesize("ui", 0.05f,
                t => Tone(t, 0.05f, 700f, 0.22f));

            clips["wave"] = Synthesize("wave", 0.55f,
                t => Tone(t, 0.55f, 220f, 0.18f) + Tone(t, 0.55f, 277f, 0.13f) + Tone(t, 0.55f, 330f, 0.12f));

            clips["coin"] = Synthesize("coin", 0.18f,
                t => t < 0.08f
                    ? Tone(t, 0.08f, 1318f, 0.24f)
                    : Tone(t - 0.08f, 0.10f, 1760f, 0.22f));

            clips["wind"] = Synthesize("wind", 3f,
                t => (Mathf.PerlinNoise(t * 2.2f, 7.7f) * 2f - 1f) * 0.40f * (0.75f + 0.25f * Mathf.Sin(t * 2.1f)));
        }

        private static AudioClip Synthesize(string name, float duration, System.Func<float, float> wave)
        {
            const int sampleRate = 44100;
            int samples = Mathf.CeilToInt(duration * sampleRate);
            float[] data = new float[samples];

            for (int i = 0; i < samples; i++)
                data[i] = Mathf.Clamp(wave(i / (float)sampleRate), -1f, 1f);

            AudioClip clip = AudioClip.Create(name, samples, 1, sampleRate, false);
            clip.SetData(data, 0);
            return clip;
        }

        private static float Sweep(float t, float duration, float from, float to, float volume)
        {
            float f = Mathf.Lerp(from, to, t / duration);
            return Mathf.Sin(2f * Mathf.PI * f * t) * volume * Envelope(t, duration);
        }

        private static float Tone(float t, float duration, float frequency, float volume)
        {
            return Mathf.Sin(2f * Mathf.PI * frequency * t) * volume * Envelope(t, duration);
        }

        private static float Noise(float t, float duration)
        {
            return (Mathf.PerlinNoise(t * 90f, 0.37f) * 2f - 1f) * Envelope(t, duration);
        }

        private static float Envelope(float t, float duration)
        {
            float attack = Mathf.Clamp01(t / 0.012f);
            float release = Mathf.Clamp01((duration - t) / Mathf.Max(0.05f, duration * 0.5f));
            return attack * release;
        }
    }
}
