using System.Collections.Generic;
using UnityEngine;

namespace ChristmasCouple.Core
{
    /// <summary>Pooling générique (TDD §8 : projectiles, effets, ennemis).</summary>
    public sealed class ObjectPool : MonoBehaviour
    {
        public static ObjectPool Instance { get; private set; }

        private readonly Dictionary<int, Stack<GameObject>> pools = new Dictionary<int, Stack<GameObject>>();
        private readonly Dictionary<int, Transform> roots = new Dictionary<int, Transform>();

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
            int key = prefab.GetInstanceID();
            if (!pools.TryGetValue(key, out Stack<GameObject> stack))
            {
                stack = new Stack<GameObject>();
                pools[key] = stack;
            }

            return stack;
        }

        private Transform RootOf(GameObject prefab)
        {
            int key = prefab.GetInstanceID();
            if (!roots.TryGetValue(key, out Transform root) || root == null)
            {
                GameObject rootGo = new GameObject("Pool_" + prefab.name);
                root = rootGo.transform;
                roots[key] = root;
            }

            return root;
        }
    }
}
