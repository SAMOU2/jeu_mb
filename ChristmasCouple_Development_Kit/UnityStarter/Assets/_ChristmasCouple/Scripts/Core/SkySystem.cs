using UnityEngine;

namespace ChristmasCouple.Core
{
    /// <summary>
    /// Ciel nocturne procédural : champ d'étoiles scintillantes autour du village.
    /// </summary>
    public class SkySystem : MonoBehaviour
    {
        public static void Create()
        {
            GameObject go = new GameObject("SkySystem");
            go.AddComponent<SkySystem>();

            ParticleSystem stars = go.AddComponent<ParticleSystem>();

            ParticleSystem.MainModule main = stars.main;
            main.loop = true;
            main.startLifetime = 4f;
            main.startSpeed = 0f;
            main.startSize = new ParticleSystem.MinMaxCurve(0.3f, 0.7f);
            main.maxParticles = 320;
            main.gravityModifier = 0f;
            main.startColor = new Color(1f, 1f, 0.95f, 1f);

            ParticleSystem.EmissionModule emission = stars.emission;
            emission.rateOverTime = 70f;

            ParticleSystem.ShapeModule shape = stars.shape;
            shape.shapeType = ParticleSystemShapeType.Sphere;
            shape.radius = 70f;
            shape.radiusThickness = 0.02f; // fine coquille = dôme céleste
            shape.position = new Vector3(0f, 5f, 0f);

            // Scintillement : apparition/disparition en fondu sur la durée de vie.
            Gradient gradient = new Gradient();
            gradient.SetKeys(
                new[] { new GradientColorKey(Color.white, 0f), new GradientColorKey(Color.white, 1f) },
                new[]
                {
                    new GradientAlphaKey(0f, 0f),
                    new GradientAlphaKey(1f, 0.25f),
                    new GradientAlphaKey(1f, 0.75f),
                    new GradientAlphaKey(0f, 1f)
                });

            ParticleSystem.ColorOverLifetimeModule color = stars.colorOverLifetime;
            color.enabled = true;
            color.color = new ParticleSystem.MinMaxGradient(gradient);

            ParticleSystemRenderer renderer = stars.GetComponent<ParticleSystemRenderer>();
            Shader shader = Shader.Find("Universal Render Pipeline/Particles/Unlit");
            if (shader == null)
                shader = Shader.Find("Particles/Standard Unlit");
            if (shader == null)
                shader = Shader.Find("Sprites/Default");
            if (shader != null)
                renderer.material = new Material(shader);

            stars.Play();
        }
    }
}
