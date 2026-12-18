using UnityEngine;

#pragma warning disable UAL0010, UAL0013 // Gestion manuelle du lifecycle statique.

namespace ChristmasCouple.Core
{
    /// <summary>
    /// Ciel nocturne procédural : champ d'étoiles scintillantes autour du village.
    /// </summary>
    public class SkySystem : MonoBehaviour
    {
        private static Transform auroraRoot;

        private void Update()
        {
            if (auroraRoot != null)
                auroraRoot.Rotate(0f, 1.6f * Time.deltaTime, 0f, Space.World);
        }

        public static void Create()
        {
            GameObject go = new GameObject("SkySystem");
            go.AddComponent<SkySystem>();

            ParticleSystem stars = go.AddComponent<ParticleSystem>();
            stars.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);

            ParticleSystem.MainModule main = stars.main;
            main.playOnAwake = false;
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

            // Aurore boréale : rubans translucides qui tournoient lentement.
            auroraRoot = new GameObject("Aurore").transform;
            auroraRoot.SetParent(go.transform, false);

            Color[] auroraColors =
            {
                new Color(0.35f, 1f, 0.75f, 0.22f),
                new Color(0.45f, 0.75f, 1f, 0.20f),
                new Color(0.7f, 0.5f, 1f, 0.18f)
            };

            for (int i = 0; i < auroraColors.Length; i++)
            {
                GameObject ribbon = GameObject.CreatePrimitive(PrimitiveType.Quad);
                Object.DestroyImmediate(ribbon.GetComponent<Collider>());
                ribbon.name = "RubanAurore";
                ribbon.transform.SetParent(auroraRoot, false);
                ribbon.transform.localPosition = new Vector3(0f, 42f + i * 7f, 26f - i * 6f);
                ribbon.transform.localRotation = Quaternion.Euler(78f, i * 40f, 0f);
                ribbon.transform.localScale = new Vector3(64f, 13f, 1f);

                Shader auroraShader = Shader.Find("Sprites/Default");
                Material material = auroraShader != null ? new Material(auroraShader) : new Material(Shader.Find("Unlit/Color"));
                material.color = auroraColors[i];
                ribbon.GetComponent<Renderer>().sharedMaterial = material;

                // Face visible depuis le sol.
                GameObject back = Instantiate(ribbon, auroraRoot);
                back.name = "RubanAuroreDos";
                back.transform.localRotation *= Quaternion.Euler(0f, 180f, 0f);
                back.transform.localPosition += Vector3.back * 0.1f;
            }
        }
    }
}
