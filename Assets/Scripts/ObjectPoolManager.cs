using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ObjectPoolManager : MonoBehaviour
{
    public static ObjectPoolManager Instance { get; private set; }

    [System.Serializable]
    public class PoolConfig
    {
        public string name;            
        public GameObject prefab;      
        public int startAmount = 20;  
    }

    [SerializeField] private List<PoolConfig> poolList;

    private readonly Dictionary<GameObject, Stack<GameObject>> poolDictionary = 
        new Dictionary<GameObject, Stack<GameObject>>();

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);

        SetUpPool();
    }

    private void SetUpPool()
    {
        if (poolList == null) return;

        foreach(var config in poolList)
        {
            if (!poolDictionary.ContainsKey(config.prefab))
            {
                poolDictionary[config.prefab] = new Stack<GameObject>(config.startAmount);
            }

            Stack<GameObject> stack = poolDictionary[config.prefab];

            for(int i = 0; i < config.startAmount; i++)
            {
                GameObject obj = Instantiate(config.prefab);
                obj.SetActive(false);

                var origin = obj.AddComponent<PoolObjectOrigin>();
                origin.OriginPrefab = config.prefab;

                stack.Push(obj);
            }
        }
    }

    public GameObject GetFromPool(GameObject prefab, Vector3 position, Quaternion rotation)
    {
        if (prefab == null) return null;

        if (!poolDictionary.TryGetValue(prefab, out var stack))
        {
            stack = new Stack<GameObject>(10);
            poolDictionary[prefab] = stack;
        }

        GameObject obj;

        if (stack.Count > 0)
        {
            obj = stack.Pop();
        }
        else
        {
            obj = Instantiate(prefab);
            var tracker = obj.AddComponent<PoolObjectOrigin>();
            tracker.OriginPrefab = prefab;
        }

        obj.transform.SetPositionAndRotation(position, rotation);
        obj.SetActive(true);

        Debug.Log($"[Object Pool Manager]: Get {obj.gameObject.name} from Pool!");

        return obj;
    }

    public void PutBackToPool(GameObject instance)
    {
        if (instance == null) return;

        if (instance.TryGetComponent<PoolObjectOrigin>(out var origin) && origin.OriginPrefab != null)
        {
            instance.SetActive(false);

            Debug.Log($"[Object Pool Manager]: Get {origin.gameObject.name} from Pool!");

            if (!poolDictionary.TryGetValue(origin.OriginPrefab, out var stack))
            {
                stack = new Stack<GameObject>(10);
                poolDictionary[origin.OriginPrefab] = stack;
            }

            stack.Push(instance); 
        }
        else
        {
            Destroy(instance); 
        }
    }
}
