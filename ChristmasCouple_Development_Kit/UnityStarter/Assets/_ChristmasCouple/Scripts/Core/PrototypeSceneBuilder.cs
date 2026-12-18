using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using ChristmasCouple.CameraSystem;
using ChristmasCouple.Combat;
using ChristmasCouple.Player;
using ChristmasCouple.Save;

namespace ChristmasCouple.Core
{
    /// <summary>Contexte du niveau prototype construit au runtime.</summary>
    public sealed class PrototypeContext
    {
        public Transform Player;
        public ThirdPersonCamera Camera;
        public GameObject ProjectilePrefab;
        public Vector3 PlayerSpawn;
        public readonly List<Transform> EnemySpawnPoints = new List<Transform>();
    }

    /// <summary>
    /// Construit le village de Noël placeholder au runtime (M0/M1).
    /// Aucune scène sérialisée nécessaire : décor procédural en attendant
    /// les modèles 3D finaux (voir ART_AUDIO_GUIDE.md et DEV_STATUS.md).
    /// </summary>
    public static class PrototypeSceneBuilder
    {
        public static PrototypeContext Build()
        {
            PrototypeContext context = new PrototypeContext();

            // Nettoyage : retire caméras et lumières de la scène template.
            CleanupTemplateObjects();

            // Éclairage de nuit doux : ambient + lumière lunaire.
            RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
            RenderSettings.ambientLight = new Color(0.55f, 0.62f, 0.75f);

            GameObject moon = new GameObject("MoonLight");
            moon.transform.rotation = Quaternion.Euler(50f, -30f, 0f);
            MaterialFactory.CreateLight(moon, LightType.Directional, new Color(0.85f, 0.9f, 1f), 0.85f);

            BuildGround();
            BuildTree();
            BuildHouses();
            BuildLamps();
            BuildSnowmen();
            SnowSystem.Create(Vector3.zero);
            BuildSpawnPoints(context);
            BuildProjectileTemplate(context);
            BuildPlayer(context);
            BuildCamera(context);

            return context;
        }

        private static void CleanupTemplateObjects()
        {
            // Évite les doublons (caméra en double, Camera.main ambigu, lumières multiples).
            // Utilise uniquement l'API Scene — aucune méthode obsolète.
            Scene scene = SceneManager.GetActiveScene();
            if (!scene.IsValid())
                return;

            GameObject[] roots = scene.GetRootGameObjects();
            foreach (GameObject root in roots)
            {
                if (root == null)
                    continue;

                foreach (Camera cam in root.GetComponentsInChildren<Camera>(true))
                {
                    if (cam != null)
                        Object.Destroy(cam.gameObject);
                }

                foreach (Light light in root.GetComponentsInChildren<Light>(true))
                {
                    if (light != null && light.type == LightType.Directional)
                        Object.Destroy(light.gameObject);
                }
            }
        }

        private static void BuildGround()
        {
            GameObject ground = GameObject.CreatePrimitive(PrimitiveType.Plane);
            ground.name = "Ground";
            ground.transform.localScale = new Vector3(4f, 1f, 4f); // 40m x 40m
            ground.GetComponent<Renderer>().sharedMaterial =
                MaterialFactory.Create(MaterialFactory.Snow, 0.25f);

            // Bornes enneigées lisibles (GDD : limites de niveau claires).
            Color bank = new Color(0.82f, 0.89f, 0.95f);
            CreateBank(new Vector3(0f, 1f, 19.5f), new Vector3(40f, 2f, 1.2f), bank);
            CreateBank(new Vector3(0f, 1f, -19.5f), new Vector3(40f, 2f, 1.2f), bank);
            CreateBank(new Vector3(19.5f, 1f, 0f), new Vector3(1.2f, 2f, 40f), bank);
            CreateBank(new Vector3(-19.5f, 1f, 0f), new Vector3(1.2f, 2f, 40f), bank);
        }

        private static void CreateBank(Vector3 position, Vector3 scale, Color color)
        {
            GameObject bank = GameObject.CreatePrimitive(PrimitiveType.Cube);
            bank.name = "SnowBank";
            bank.transform.position = position;
            bank.transform.localScale = scale;
            bank.GetComponent<Renderer>().sharedMaterial = MaterialFactory.Create(color, 0.2f);
        }

        private static void BuildTree()
        {
            GameObject tree = new GameObject("SapinMagique");
            tree.transform.position = Vector3.zero;

            GameObject trunk = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            Object.DestroyImmediate(trunk.GetComponent<Collider>());
            trunk.transform.SetParent(tree.transform, false);
            trunk.transform.localPosition = new Vector3(0f, 1f, 0f);
            trunk.transform.localScale = new Vector3(0.5f, 1f, 0.5f);
            trunk.GetComponent<Renderer>().sharedMaterial = MaterialFactory.Create(MaterialFactory.WoodBrown);

            CreateCone(tree.transform, new Vector3(0f, 1.2f, 0f), 2.6f, 2.4f);
            CreateCone(tree.transform, new Vector3(0f, 3.0f, 0f), 2.0f, 2.2f);
            CreateCone(tree.transform, new Vector3(0f, 4.6f, 0f), 1.4f, 2.0f);

            // Étoile dorée + lumière chaude (ART_AUDIO_GUIDE §3).
            GameObject star = GameObject.CreatePrimitive(PrimitiveType.Cube);
            Object.DestroyImmediate(star.GetComponent<Collider>());
            star.name = "Etoile";
            star.transform.SetParent(tree.transform, false);
            star.transform.localPosition = new Vector3(0f, 6.3f, 0f);
            star.transform.localScale = Vector3.one * 0.5f;
            star.transform.localRotation = Quaternion.Euler(0f, 45f, 0f);
            star.GetComponent<Renderer>().sharedMaterial =
                MaterialFactory.Create(MaterialFactory.WarmGold, 0.7f, MaterialFactory.WarmGold);

            MaterialFactory.CreateLight(star, LightType.Point, MaterialFactory.WarmGold, 1.4f, 12f);

            // Guirlande lumineuse si débloquée (progression visible — GDD §7).
            if (SaveRepository.Progression.unlockedDecorations.Contains("decoration:guirlande_1"))
                BuildGarland(tree.transform);
        }

        private static void BuildGarland(Transform tree)
        {
            for (int i = 0; i < 18; i++)
            {
                float t = i / 17f;
                float angle = t * Mathf.PI * 5f;
                float radius = Mathf.Lerp(2.3f, 0.7f, t);
                float y = Mathf.Lerp(1.1f, 5.6f, t);

                GameObject bulb = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                Object.DestroyImmediate(bulb.GetComponent<Collider>());
                bulb.name = "Guirlande";
                bulb.transform.SetParent(tree, false);
                bulb.transform.localPosition = new Vector3(Mathf.Cos(angle) * radius, y, Mathf.Sin(angle) * radius);
                bulb.transform.localScale = Vector3.one * 0.16f;

                Color color = i % 2 == 0 ? MaterialFactory.WarmGold : MaterialFactory.MagicCyan;
                bulb.GetComponent<Renderer>().sharedMaterial = MaterialFactory.Create(color, 0.7f, color * 1.6f);
            }
        }

        private static void CreateCone(Transform parent, Vector3 localPosition, float radius, float height)
        {
            GameObject cone = new GameObject("Cone");
            cone.transform.SetParent(parent, false);
            cone.transform.localPosition = localPosition;

            MeshFilter filter = cone.AddComponent<MeshFilter>();
            MeshRenderer renderer = cone.AddComponent<MeshRenderer>();
            filter.sharedMesh = MeshFactory.CreateCone(radius, height);
            renderer.sharedMaterial = MaterialFactory.Create(MaterialFactory.TreeGreen, 0.4f);
        }

        private static void BuildHouses()
        {
            Vector3[] positions =
            {
                new Vector3(-12f, 0f, -10f),
                new Vector3(12f, 0f, -9f),
                new Vector3(-11f, 0f, 11f)
            };

            float[] yaws = { 35f, -30f, 145f };

            for (int i = 0; i < positions.Length; i++)
                BuildHouse(positions[i], yaws[i], i);
        }

        private static void BuildHouse(Vector3 position, float yaw, int index)
        {
            GameObject house = new GameObject("Maison_" + index);
            house.transform.position = position;
            house.transform.rotation = Quaternion.Euler(0f, yaw, 0f);

            GameObject body = GameObject.CreatePrimitive(PrimitiveType.Cube);
            body.transform.SetParent(house.transform, false);
            body.transform.localPosition = new Vector3(0f, 1.3f, 0f);
            body.transform.localScale = new Vector3(4f, 2.6f, 3.4f);
            body.GetComponent<Renderer>().sharedMaterial =
                MaterialFactory.Create(MaterialFactory.WallCream, 0.3f);

            GameObject roof = new GameObject("Toit");
            roof.transform.SetParent(house.transform, false);
            roof.transform.localPosition = new Vector3(0f, 2.6f, 0f);

            MeshFilter filter = roof.AddComponent<MeshFilter>();
            MeshRenderer roofRenderer = roof.AddComponent<MeshRenderer>();
            filter.sharedMesh = MeshFactory.CreatePyramid(5f, 4.4f, 2f);
            roofRenderer.sharedMaterial = MaterialFactory.Create(MaterialFactory.ChristmasRed, 0.4f);

            // Fenêtres chaudes (émissif) et porte.
            CreateWindow(house.transform, new Vector3(-1.1f, 1.5f, 1.75f));
            CreateWindow(house.transform, new Vector3(1.1f, 1.5f, 1.75f));

            GameObject door = GameObject.CreatePrimitive(PrimitiveType.Cube);
            Object.DestroyImmediate(door.GetComponent<Collider>());
            door.transform.SetParent(house.transform, false);
            door.transform.localPosition = new Vector3(0f, 0.85f, 1.75f);
            door.transform.localScale = new Vector3(0.9f, 1.7f, 0.12f);
            door.GetComponent<Renderer>().sharedMaterial = MaterialFactory.Create(MaterialFactory.WoodBrown);
        }

        private static void CreateWindow(Transform parent, Vector3 localPosition)
        {
            GameObject window = GameObject.CreatePrimitive(PrimitiveType.Cube);
            Object.DestroyImmediate(window.GetComponent<Collider>());
            window.name = "Fenetre";
            window.transform.SetParent(parent, false);
            window.transform.localPosition = localPosition;
            window.transform.localScale = new Vector3(0.8f, 0.8f, 0.12f);
            window.GetComponent<Renderer>().sharedMaterial =
                MaterialFactory.Create(MaterialFactory.WarmGold, 0.6f, MaterialFactory.WarmGold * 1.2f);
        }

        private static void BuildLamps()
        {
            BuildLamp(new Vector3(5.5f, 0f, -3.5f));
            BuildLamp(new Vector3(-5.5f, 0f, 4.5f));
        }

        private static void BuildLamp(Vector3 position)
        {
            GameObject lamp = new GameObject("Lampadaire");
            lamp.transform.position = position;

            GameObject pole = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            Object.DestroyImmediate(pole.GetComponent<Collider>());
            pole.transform.SetParent(lamp.transform, false);
            pole.transform.localPosition = new Vector3(0f, 1.2f, 0f);
            pole.transform.localScale = new Vector3(0.12f, 1.2f, 0.12f);
            pole.GetComponent<Renderer>().sharedMaterial = MaterialFactory.Create(MaterialFactory.WoodBrown);

            GameObject bulb = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            Object.DestroyImmediate(bulb.GetComponent<Collider>());
            bulb.transform.SetParent(lamp.transform, false);
            bulb.transform.localPosition = new Vector3(0f, 2.55f, 0f);
            bulb.transform.localScale = Vector3.one * 0.35f;
            bulb.GetComponent<Renderer>().sharedMaterial =
                MaterialFactory.Create(MaterialFactory.WarmGold, 0.8f, MaterialFactory.WarmGold * 1.5f);

            MaterialFactory.CreateLight(bulb, LightType.Point, MaterialFactory.WarmGold, 1.1f, 9f);
        }

        private static void BuildSnowmen()
        {
            Vector3[] positions =
            {
                new Vector3(-6.5f, 0f, 4.2f),
                new Vector3(6.2f, 0f, -3.8f),
                new Vector3(-4.2f, 0f, -6.4f),
                new Vector3(8.4f, 0f, 5.6f),
                new Vector3(1.8f, 0f, 8.2f)
            };

            foreach (Vector3 position in positions)
                DestructibleProp.Create(position);
        }

        private static void BuildSpawnPoints(PrototypeContext context)
        {
            for (int i = 0; i < 4; i++)
            {
                float angle = Mathf.PI * 0.5f * i;
                Vector3 position = new Vector3(Mathf.Cos(angle), 0f, Mathf.Sin(angle)) * 15f;

                GameObject point = new GameObject("Spawn_Enemy_" + i);
                point.transform.position = position;
                context.EnemySpawnPoints.Add(point.transform);
            }
        }

        private static void BuildProjectileTemplate(PrototypeContext context)
        {
            GameObject template = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            template.name = "ProjectileTemplate";
            template.transform.localScale = Vector3.one * 0.32f;
            Object.DestroyImmediate(template.GetComponent<Collider>());
            template.GetComponent<Renderer>().sharedMaterial =
                MaterialFactory.Create(MaterialFactory.Snow, 0.6f, MaterialFactory.MagicCyan * 0.6f);
            template.AddComponent<Projectile>();

            TrailRenderer trail = template.AddComponent<TrailRenderer>();
            trail.time = 0.22f;
            trail.startWidth = 0.16f;
            trail.endWidth = 0.01f;
            trail.minVertexDistance = 0.05f;
            Shader trailShader = Shader.Find("Sprites/Default");
            if (trailShader != null)
                trail.material = new Material(trailShader);
            trail.startColor = new Color(0.75f, 0.93f, 1f, 0.9f);
            trail.endColor = new Color(0.75f, 0.93f, 1f, 0f);

            template.SetActive(false);

            context.ProjectilePrefab = template;
        }

        private static void BuildPlayer(PrototypeContext context)
        {
            GameObject player = new GameObject("Player");
            player.tag = "Player";
            player.transform.position = new Vector3(0f, 0.05f, -8f);
            context.PlayerSpawn = player.transform.position;

            CharacterController controller = player.AddComponent<CharacterController>();
            controller.height = 1.8f;
            controller.radius = 0.42f;
            controller.center = new Vector3(0f, 0.9f, 0f);

            // Corps placeholder : capsule rouge de Noël + tête + chapeau.
            GameObject body = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            Object.DestroyImmediate(body.GetComponent<Collider>());
            body.transform.SetParent(player.transform, false);
            body.transform.localPosition = new Vector3(0f, 0.95f, 0f);
            body.transform.localScale = new Vector3(0.85f, 0.95f, 0.85f);
            body.GetComponent<Renderer>().sharedMaterial =
                MaterialFactory.Create(MaterialFactory.ChristmasRed, 0.45f);

            GameObject head = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            Object.DestroyImmediate(head.GetComponent<Collider>());
            head.transform.SetParent(player.transform, false);
            head.transform.localPosition = new Vector3(0f, 1.95f, 0f);
            head.transform.localScale = Vector3.one * 0.45f;
            head.GetComponent<Renderer>().sharedMaterial = MaterialFactory.Create(MaterialFactory.WallCream, 0.5f);

            GameObject hat = new GameObject("Chapeau");
            hat.transform.SetParent(player.transform, false);
            hat.transform.localPosition = new Vector3(0f, 2.15f, 0f);

            MeshFilter filter = hat.AddComponent<MeshFilter>();
            MeshRenderer hatRenderer = hat.AddComponent<MeshRenderer>();
            filter.sharedMesh = MeshFactory.CreateCone(0.32f, 0.6f);
            hatRenderer.sharedMaterial = MaterialFactory.Create(MaterialFactory.ChristmasRed, 0.4f);

            GameObject pompom = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            Object.DestroyImmediate(pompom.GetComponent<Collider>());
            pompom.transform.SetParent(player.transform, false);
            pompom.transform.localPosition = new Vector3(0f, 2.8f, 0f);
            pompom.transform.localScale = Vector3.one * 0.16f;
            pompom.GetComponent<Renderer>().sharedMaterial = MaterialFactory.Create(MaterialFactory.Snow, 0.6f);

            // Composants gameplay (TDD §5 Player).
            player.AddComponent<PlayerInputRouter>();
            player.AddComponent<PlayerMotor>();
            player.AddComponent<PlayerDodge>();
            player.AddComponent<PlayerAnimator>();
            PlayerCombat combat = player.AddComponent<PlayerCombat>();
            combat.SetProjectilePrefab(context.ProjectilePrefab);
            player.AddComponent<PlayerHealth>();
            player.AddComponent<PlayerAbilityController>();

            context.Player = player.transform;
        }

        private static void BuildCamera(PrototypeContext context)
        {
            GameObject cameraGo = new GameObject("Main Camera");
            cameraGo.tag = "MainCamera";
            cameraGo.transform.position = context.PlayerSpawn + new Vector3(0f, 5f, -7f);

            Camera cam = cameraGo.AddComponent<Camera>();
            cam.fieldOfView = 55f;
            cam.nearClipPlane = 0.1f;
            cam.farClipPlane = 120f;
            cam.backgroundColor = MaterialFactory.NightBlue;
            cam.clearFlags = CameraClearFlags.SolidColor;

            cameraGo.AddComponent<AudioListener>();

            MaterialFactory.EnsureUniversalComponent(cameraGo,
                "UnityEngine.Rendering.Universal.UniversalAdditionalCameraData, Unity.RenderPipelines.Universal.Runtime");

            ThirdPersonCamera thirdPerson = cameraGo.AddComponent<ThirdPersonCamera>();
            thirdPerson.SetTarget(context.Player);
            context.Camera = thirdPerson;

            PlayerMotor motor = context.Player.GetComponent<PlayerMotor>();
            if (motor != null)
                motor.SetCameraTransform(cameraGo.transform);
        }
    }
}
