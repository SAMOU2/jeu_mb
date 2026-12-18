using UnityEngine;

#pragma warning disable UAL0010, UAL0013 // Gestion manuelle du lifecycle statique.

namespace ChristmasCouple.Core
{
    /// <summary>
    /// VFX de neige qui tombe, généré au runtime (aucun asset requis).
    /// Crée un champ de particules au-dessus du niveau.
    /// </summary>
    public sealed class SnowSystem : MonoBehaviour
    {
        public static SnowSystem Create(Vector3 center, float areaSize = 42f, float height = 14f)
        {
            GameObject go = new GameObject("SnowSystem");
            go.transform.position = center + Vector3.up * height;

            ParticleSystem ps = go.AddComponent<ParticleSystem>();
            ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);

            ParticleSystem.MainModule main = ps.main;
            main.playOnAwake = false;
            main.loop = true;
            main.startLifetime = new ParticleSystem.MinMaxCurve(7f, 11f);
            main.startSpeed = new ParticleSystem.MinMaxCurve(0.5f, 1.1f);
            main.startSize = new ParticleSystem.MinMaxCurve(0.03f, 0.09f);
            main.startColor = new Color(1f, 1f, 1f, 0.85f);
            main.maxParticles = 2000;
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            main.gravityModifier = 0.02f;

            ParticleSystem.EmissionModule emission = ps.emission;
            emission.rateOverTime = 140f;

            ParticleSystem.ShapeModule shape = ps.shape;
            shape.shapeType = ParticleSystemShapeType.Box;
            shape.scale = new Vector3(areaSize, 1f, areaSize);

            ParticleSystem.VelocityOverLifetimeModule velocity = ps.velocityOverLifetime;
            velocity.space = ParticleSystemSimulationSpace.World;
            velocity.x = new ParticleSystem.MinMaxCurve(-0.35f, -0.1f);
            velocity.y = new ParticleSystem.MinMaxCurve(-1.2f, -0.8f);

            ParticleSystemRenderer renderer = ps.GetComponent<ParticleSystemRenderer>();
            Shader shader = Shader.Find("Universal Render Pipeline/Particles/Unlit");
            if (shader == null) shader = Shader.Find("Particles/Standard Unlit");
            if (shader == null) shader = Shader.Find("Sprites/Default");

            Material material = new Material(shader);
            if (material.HasProperty("_BaseColor")) material.SetColor("_BaseColor", Color.white);
            if (material.HasProperty("_Color")) material.SetColor("_Color", Color.white);
            renderer.material = material;

            ps.Play();

            return go.AddComponent<SnowSystem>();
        }
    }
}
