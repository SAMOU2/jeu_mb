using System.Collections;
using UnityEngine;
using ChristmasCouple.Combat;
using ChristmasCouple.Core;
using ChristmasCouple.Player;

#pragma warning disable UAL0010, UAL0013 // Gestion manuelle du lifecycle statique.

namespace ChristmasCouple.Enemies
{
    public enum EnemyKind
    {
        Flocon,
        GardeGlacon,
        Lutin,
        BossGardeFivre,
        BonhommeDeNeige
    }

    /// <summary>
    /// IA des ennemis (TDD §5 Enemies : EnemyBrain).
    /// États : Patrouille/Recherche → Poursuite → Attaque → Mort.
    /// Flocon : rapide et fragile. Garde-glaçon : lent et résistant.
    /// Lutin : attaque à distance. Boss : attaque de zone télégraphiée (GDD §6).
    /// </summary>
    public sealed class EnemyBrain : MonoBehaviour
    {
        [Header("Stats")]
        [SerializeField] private EnemyKind kind = EnemyKind.Flocon;
        [SerializeField, Min(0f)] private float moveSpeed = 3.5f;
        [SerializeField, Min(0f)] private float attackDamage = 8f;
        [SerializeField, Min(0f)] private float attackRange = 1.7f;
        [SerializeField, Min(0f)] private float attackCooldown = 1.2f;
        [SerializeField, Min(0f)] private float aggroRange = 22f;

        [Header("Distance (Lutin)")]
        [SerializeField] private bool ranged;
        [SerializeField, Min(0f)] private float preferredRange = 8f;
        [SerializeField, Min(0f)] private float projectileSpeed = 9f;

        [Header("Boss")]
        [SerializeField] private bool isBoss;
        [SerializeField, Min(0f)] private float aoeCooldown = 7f;
        [SerializeField, Min(0f)] private float aoeRadius = 5f;
        [SerializeField, Min(0f)] private float aoeDamage = 28f;
        [SerializeField, Min(0f)] private float aoeTelegraph = 1.2f;

        private CharacterController controller;
        private EnemyHealth health;
        private Transform target;
        private readonly CooldownController attackTimer = new CooldownController();
        private readonly CooldownController aoeTimer = new CooldownController();
        private float slowMultiplier = 1f;
        private float slowUntil;
        private float verticalVelocity = -2f;
        private bool castingAoe;
        private bool enraged;

        public EnemyKind Kind => kind;

        private void Awake()
        {
            controller = GetComponent<CharacterController>();
            health = GetComponent<EnemyHealth>();

            if (health != null)
                health.Died += OnDied;
        }

        private void OnDestroy()
        {
            if (health != null)
                health.Died -= OnDied;
        }

        public void Configure(EnemyKind newKind)
        {
            kind = newKind;

            switch (kind)
            {
                case EnemyKind.Flocon:
                    moveSpeed = 3.6f;
                    attackDamage = 8f;
                    attackRange = 1.6f;
                    attackCooldown = 1.2f;
                    ranged = false;
                    isBoss = false;
                    health.Configure(30f);
                    break;

                case EnemyKind.GardeGlacon:
                    moveSpeed = 2f;
                    attackDamage = 16f;
                    attackRange = 2f;
                    attackCooldown = 1.8f;
                    ranged = false;
                    isBoss = false;
                    health.Configure(90f);
                    break;

                case EnemyKind.Lutin:
                    moveSpeed = 3f;
                    attackDamage = 10f;
                    attackRange = 18f;
                    attackCooldown = 2f;
                    ranged = true;
                    preferredRange = 8f;
                    isBoss = false;
                    health.Configure(45f);
                    break;

                case EnemyKind.BossGardeFivre:
                    moveSpeed = 2.4f;
                    attackDamage = 22f;
                    attackRange = 2.6f;
                    attackCooldown = 2f;
                    ranged = false;
                    isBoss = true;
                    health.Configure(380f);
                    break;

                case EnemyKind.BonhommeDeNeige:
                    moveSpeed = 1.7f;
                    attackDamage = 14f;
                    attackRange = 2.2f;
                    attackCooldown = 2.3f;
                    ranged = false;
                    isBoss = false;
                    health.Configure(140f);
                    break;
            }
        }

        /// <summary>Ralentit l'ennemi (compétence « Nova de givre »).</summary>
        public void ApplySlow(float multiplier, float duration)
        {
            slowMultiplier = Mathf.Min(slowMultiplier, multiplier);
            slowUntil = Mathf.Max(slowUntil, Time.time + duration);
        }

        private void Update()
        {
            // Gel complet pendant la pause / les écrans.
            if (GameManager.Instance != null && GameManager.Instance.State != GameState.Playing)
                return;

            if (health == null || !health.IsAlive)
                return;

            // Phase enragée du boss (50% de vie) : plus rapide, plus fort, tout rouge.
            if (isBoss && !enraged && health.Health01 <= 0.5f)
                Enrage();

            if (Time.time >= slowUntil)
                slowMultiplier = 1f;

            if (target == null)
            {
                if (PlayerHealth.Instance == null || !PlayerHealth.Instance.IsAlive)
                    return;

                target = PlayerHealth.Instance.transform;
            }

            Vector3 toTarget = target.position - transform.position;
            toTarget.y = 0f;
            float distance = toTarget.magnitude;

            if (distance > aggroRange)
                return;

            // Boss : attaque de zone télégraphiée quand le joueur est proche.
            if (isBoss && !castingAoe && aoeTimer.IsReady && distance <= aoeRadius + 1f)
            {
                StartCoroutine(AoeAttack());
                return;
            }

            Vector3 direction = toTarget.sqrMagnitude > 0.01f ? toTarget.normalized : Vector3.zero;

            if (ranged)
            {
                if (distance > preferredRange)
                    Move(direction);
                else if (distance < preferredRange - 2f)
                    Move(-direction);
                else
                    Move(Vector3.zero);

                if (distance <= attackRange && attackTimer.IsReady)
                {
                    attackTimer.Start(attackCooldown);
                    FireProjectile();
                }
            }
            else
            {
                if (distance > attackRange)
                {
                    Move(direction);
                }
                else
                {
                    Move(Vector3.zero);

                    if (attackTimer.IsReady)
                    {
                        attackTimer.Start(attackCooldown);
                        MeleeAttack();
                    }
                }
            }

            if (direction.sqrMagnitude > 0.001f)
            {
                transform.rotation = Quaternion.Slerp(
                    transform.rotation,
                    Quaternion.LookRotation(direction),
                    8f * Time.deltaTime);
            }
        }

        private void Move(Vector3 direction)
        {
            if (controller == null)
                return;

            if (controller.isGrounded && verticalVelocity < 0f)
                verticalVelocity = -2f;

            verticalVelocity += -20f * Time.deltaTime;

            Vector3 velocity = direction * (moveSpeed * slowMultiplier) + Vector3.up * verticalVelocity;
            controller.Move(velocity * Time.deltaTime);
        }

        private void MeleeAttack()
        {
            PlayerHealth player = PlayerHealth.Instance;
            if (player == null || !player.IsAlive)
                return;

            float reach = attackRange + 0.8f;
            if ((player.transform.position - transform.position).sqrMagnitude > reach * reach)
                return;

            player.TakeDamage(new DamageInfo(attackDamage, Faction.Enemy, player.transform.position, gameObject));
        }

        private void FireProjectile()
        {
            PlayerHealth player = PlayerHealth.Instance;
            GameObject prefab = ProjectileTemplate.Get();

            if (player == null || !player.IsAlive || prefab == null || ObjectPool.Instance == null)
                return;

            Vector3 origin = transform.position + Vector3.up * 1.4f;
            Vector3 direction = (player.transform.position + Vector3.up * 1f - origin).normalized;

            GameObject projectile = ObjectPool.Instance.Get(prefab);
            projectile.transform.position = origin;

            Projectile ball = projectile.GetComponent<Projectile>();
            if (ball != null)
                ball.Launch(Faction.Enemy, attackDamage, direction, projectileSpeed, 4f, prefab);
        }

        private IEnumerator AoeAttack()
        {
            castingAoe = true;
            aoeTimer.Start(aoeCooldown);

            // Anneau de télégraphe (GDD : les attaques importantes sont lisibles).
            GameObject ring = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            Object.Destroy(ring.GetComponent<Collider>());
            ring.transform.position = transform.position + Vector3.up * 0.06f;

            Renderer ringRenderer = ring.GetComponent<Renderer>();
            if (ringRenderer != null)
                ringRenderer.sharedMaterial = MaterialFactory.Create(
                    MaterialFactory.ChristmasRed, 0.2f, MaterialFactory.ChristmasRed);

            float t = 0f;
            while (t < aoeTelegraph)
            {
                t += Time.deltaTime;
                float scale = Mathf.Lerp(0.5f, aoeRadius * 2f, t / aoeTelegraph);
                ring.transform.localScale = new Vector3(scale, 0.02f, scale);
                yield return null;
            }

            Object.Destroy(ring);

            PlayerHealth player = PlayerHealth.Instance;
            if (player != null && player.IsAlive &&
                (player.transform.position - transform.position).sqrMagnitude <= aoeRadius * aoeRadius)
            {
                player.TakeDamage(new DamageInfo(aoeDamage, Faction.Enemy, player.transform.position, gameObject));
            }

            castingAoe = false;
        }

        private void Enrage()
        {
            enraged = true;
            moveSpeed *= 1.35f;
            attackDamage *= 1.4f;
            attackCooldown *= 0.75f;
            aoeCooldown *= 0.6f;

            foreach (Renderer renderer in GetComponentsInChildren<Renderer>())
            {
                Color tint = Color.Lerp(MaterialFactory.BossPurple, MaterialFactory.ChristmasRed, 0.65f);
                renderer.sharedMaterial = MaterialFactory.Create(tint, 0.5f, MaterialFactory.ChristmasRed * 0.8f);
            }

            ImpactFX.Burst(transform.position + Vector3.up, MaterialFactory.ChristmasRed, 24, 0.3f);
            HitStop.Freeze(0.12f);

            if (AudioService.Instance != null)
                AudioService.Instance.Play("wave", 1f);
        }

        private void OnDied(EnemyHealth _)
        {
            StopAllCoroutines();
            enabled = false;

            if (controller != null)
                controller.enabled = false;
        }
    }

    /// <summary>Template partagé des projectiles (joueurs et Lutins).</summary>
    public static class ProjectileTemplate
    {
        private static GameObject template;

        public static void Set(GameObject prefab)
        {
            template = prefab;
        }

        public static GameObject Get()
        {
            return template;
        }
    }

    /// <summary>Fabrique d'ennemis placeholder (capsule colorée + accessoires).</summary>
    public static class EnemyFactory
    {
        public static GameObject Create(EnemyKind kind, Vector3 position)
        {
            GameObject root = new GameObject("Enemy_" + kind);
            root.transform.position = position;

            CharacterController controller = root.AddComponent<CharacterController>();
            controller.height = 1.9f;
            controller.radius = 0.45f;
            controller.center = new Vector3(0f, 0.95f, 0f);

            float scale;
            Color color;

            switch (kind)
            {
                case EnemyKind.GardeGlacon:
                    scale = 1.1f;
                    color = MaterialFactory.IceBlue;
                    break;
                case EnemyKind.Lutin:
                    scale = 0.85f;
                    color = MaterialFactory.TreeGreen;
                    break;
                case EnemyKind.BossGardeFivre:
                    scale = 1.6f;
                    color = MaterialFactory.BossPurple;
                    break;
                case EnemyKind.BonhommeDeNeige:
                    scale = 1.15f;
                    color = MaterialFactory.Snow;
                    break;
                default:
                    scale = 0.75f;
                    color = MaterialFactory.MagicCyan;
                    break;
            }

            GameObject visual = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            Object.DestroyImmediate(visual.GetComponent<Collider>());
            visual.transform.SetParent(root.transform, false);
            visual.transform.localPosition = new Vector3(0f, scale, 0f);
            visual.transform.localScale = new Vector3(0.9f, 1f, 0.9f) * scale;

            Renderer renderer = visual.GetComponent<Renderer>();
            if (renderer != null)
                renderer.sharedMaterial = MaterialFactory.Create(color, 0.5f);

            // Couronne/pyramide pour le boss : silhouette distincte (ART_AUDIO_GUIDE §4).
            if (kind == EnemyKind.BossGardeFivre)
            {
                GameObject crown = new GameObject("Crown");
                crown.transform.SetParent(root.transform, false);
                crown.transform.localPosition = new Vector3(0f, 2.9f, 0f);

                MeshFilter filter = crown.AddComponent<MeshFilter>();
                MeshRenderer crownRenderer = crown.AddComponent<MeshRenderer>();
                filter.sharedMesh = MeshFactory.CreatePyramid(1.2f, 1.2f, 0.9f);
                crownRenderer.sharedMaterial = MaterialFactory.Create(
                    MaterialFactory.WarmGold, 0.7f, MaterialFactory.WarmGold);
            }

            // Bonhomme de neige : silhouette à 3 boules + chapeau + nez.
            if (kind == EnemyKind.BonhommeDeNeige)
            {
                visual.SetActive(false);

                CreateSnowball(root.transform, new Vector3(0f, 0.55f, 0f), 1.15f);
                CreateSnowball(root.transform, new Vector3(0f, 1.5f, 0f), 0.82f);
                CreateSnowball(root.transform, new Vector3(0f, 2.15f, 0f), 0.58f);

                GameObject hat = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                Object.DestroyImmediate(hat.GetComponent<Collider>());
                hat.transform.SetParent(root.transform, false);
                hat.transform.localPosition = new Vector3(0f, 2.62f, 0f);
                hat.transform.localScale = new Vector3(0.52f, 0.18f, 0.52f);
                hat.GetComponent<Renderer>().sharedMaterial = MaterialFactory.Create(MaterialFactory.ChristmasRed, 0.4f);

                GameObject nose = GameObject.CreatePrimitive(PrimitiveType.Capsule);
                Object.DestroyImmediate(nose.GetComponent<Collider>());
                nose.transform.SetParent(root.transform, false);
                nose.transform.localPosition = new Vector3(0f, 2.12f, 0.36f);
                nose.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
                nose.transform.localScale = new Vector3(0.12f, 0.2f, 0.12f);
                nose.GetComponent<Renderer>().sharedMaterial = MaterialFactory.Create(MaterialFactory.WarmGold, 0.4f);
            }

            EnemyHealth enemyHealth = root.AddComponent<EnemyHealth>();
            EnemyBrain brain = root.AddComponent<EnemyBrain>();
            brain.Configure(kind);

            return root;
        }

        private static void CreateSnowball(Transform parent, Vector3 localPosition, float diameter)
        {
            GameObject sphere = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            Object.DestroyImmediate(sphere.GetComponent<Collider>());
            sphere.transform.SetParent(parent, false);
            sphere.transform.localPosition = localPosition;
            sphere.transform.localScale = Vector3.one * diameter;
            sphere.GetComponent<Renderer>().sharedMaterial = MaterialFactory.Create(MaterialFactory.Snow, 0.35f);
        }
    }
}
