using System;
using UnityEngine;

#pragma warning disable UAL0010, UAL0013 // Gestion manuelle du lifecycle statique.

namespace ChristmasCouple.Core
{
    /// <summary>
    /// Matériaux et lumières procéduraux. Compatible URP (Lit) avec repli
    /// sur le pipeline Standard si nécessaire. Palette : ART_AUDIO_GUIDE.md.
    /// </summary>
    public static class MaterialFactory
    {
        // Palette indicative du guide artistique.
        public static readonly Color Snow = new Color32(234, 244, 248, 255);
        public static readonly Color NightBlue = new Color32(23, 50, 77, 255);
        public static readonly Color MagicCyan = new Color32(121, 217, 242, 255);
        public static readonly Color ChristmasRed = new Color32(200, 62, 69, 255);
        public static readonly Color TreeGreen = new Color32(47, 118, 87, 255);
        public static readonly Color WarmGold = new Color32(245, 201, 107, 255);
        public static readonly Color WoodBrown = new Color32(122, 86, 55, 255);
        public static readonly Color WallCream = new Color32(232, 214, 196, 255);
        public static readonly Color IceBlue = new Color32(96, 148, 214, 255);
        public static readonly Color BossPurple = new Color32(118, 92, 168, 255);

        public static Material Create(Color color, float smoothness = 0.35f, Color? emission = null)
        {
            Shader shader = Shader.Find("Universal Render Pipeline/Lit");
            if (shader == null) shader = Shader.Find("Standard");
            if (shader == null) shader = Shader.Find("Unlit/Color");

            Material material = new Material(shader);

            if (material.HasProperty("_BaseColor")) material.SetColor("_BaseColor", color);
            if (material.HasProperty("_Color")) material.SetColor("_Color", color);
            if (material.HasProperty("_Smoothness")) material.SetFloat("_Smoothness", smoothness);
            if (material.HasProperty("_Glossiness")) material.SetFloat("_Glossiness", smoothness);

            // Placeholder double-face : la géométrie procédurale reste visible des deux côtés.
            if (material.HasProperty("_Cull")) material.SetInt("_Cull", 0);

            if (emission.HasValue && material.HasProperty("_EmissionColor"))
            {
                material.EnableKeyword("_EMISSION");
                material.SetColor("_EmissionColor", emission.Value);
            }

            return material;
        }

        public static Light CreateLight(GameObject host, LightType type, Color color, float intensity, float range = 10f)
        {
            Light light = host.GetComponent<Light>();
            if (light == null)
                light = host.AddComponent<Light>();

            light.type = type;
            light.color = color;
            light.intensity = intensity;
            light.range = range;
            light.shadows = type == LightType.Directional ? LightShadows.Soft : LightShadows.None;

            EnsureUniversalComponent(host,
                "UnityEngine.Rendering.Universal.UniversalAdditionalLightData, Unity.RenderPipelines.Universal.Runtime");

            return light;
        }

        /// <summary>
        /// Ajoute les composants compagnons URP au runtime, sans dépendance
        /// de compilation stricte (fonctionne avec ou sans URP installé).
        /// </summary>
        public static void EnsureUniversalComponent(GameObject host, string typeName)
        {
            Type type = Type.GetType(typeName);
            if (type != null && host.GetComponent(type) == null)
                host.AddComponent(type);
        }
    }
}
