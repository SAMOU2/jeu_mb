using System.Collections.Generic;
using UnityEngine;

#pragma warning disable UAL0010, UAL0013 // Gestion manuelle du lifecycle statique.

namespace ChristmasCouple.Core
{
    /// <summary>Pooling générique (TDD §8 : projectiles, effets, ennemis).</summary>
    public sealed class ObjectPool : MonoBehaviour
    {
        public static ObjectPool Instance { get; private set; }

        private readonly Dictionary<GameObject, Stack<GameObject>> pools = new Dictionary<GameObject, Stack<GameObject>>();
        private readonly Dictionary<GameObject, Transform> roots = new Dictionary<GameObject, Transform>();

        private void Awake()
        {
            Instance = this;
        }

        public void Prewarm(GameObject prefab, int count)
        {
            for (int i = 0; i < count; i++)
            {
                GameObject instance = Create(prefab);
                instance.SetActive(false);
                StackOf(prefab).Push(instance);
            }
        }

        public GameObject Get(GameObject prefab)
        {
            Stack<GameObject> pool = StackOf(prefab);
            GameObject instance = pool.Count > 0 ? pool.Pop() : Create(prefab);
            instance.SetActive(true);
            return instance;
        }

        public void Release(GameObject prefab, GameObject instance)
        {
            if (instance == null)
                return;

            instance.SetActive(false);
            instance.transform.SetParent(RootOf(prefab), false);
            StackOf(prefab).Push(instance);
        }

        public void Clear()
        {
            foreach (Transform root in roots.Values)
            {
                if (root != null)
                    Destroy(root.gameObject);
            }

            pools.Clear();
            roots.Clear();
        }

        private GameObject Create(GameObject prefab)
        {
            GameObject instance = Instantiate(prefab, RootOf(prefab));
            instance.name = prefab.name;
            return instance;
        }

        private Stack<GameObject> StackOf(GameObject prefab)
        {
            if (!pools.TryGetValue(prefab, out Stack<GameObject> stack))
            {
                stack = new Stack<GameObject>();
                pools[prefab] = stack;
            }

            return stack;
        }

        private Transform RootOf(GameObject prefab)
        {
            if (!roots.TryGetValue(prefab, out Transform root) || root == null)
            {
                GameObject rootGo = new GameObject("Pool_" + prefab.name);
                root = rootGo.transform;
                roots[prefab] = root;
            }

            return root;
        }
    }
}
