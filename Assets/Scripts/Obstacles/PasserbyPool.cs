using UnityEngine;
using UnityEngine.Pool;

public class PasserbyPool : MonoBehaviour
{
    [Tooltip("Prefab del transeunte")]
    [SerializeField] private PasserbyScript passerbyPrefab;
    [Tooltip("El eje azul (Z) de cada punto tiene que apuntar hacia donde van a avanzar")]
    [SerializeField] private Transform[] spawnPoints;
    [SerializeField] private float spawnRate = 1f;
    [SerializeField] private bool collectionCheck = true;

    private IObjectPool<PasserbyScript> _pool;
    private float cooldownSpawn;

    private const int DefaultCapacity = 5;
    private const int MaxCapacity = 20;

    void Awake()
    {
        _pool = new ObjectPool<PasserbyScript>(
            CreatePasser, OnGet, OnRelease, OnDestroyPooledObject,
            collectionCheck, DefaultCapacity, MaxCapacity);
    }

    void FixedUpdate()
    {
        if (spawnPoints == null || spawnPoints.Length == 0) return;

        cooldownSpawn -= Time.fixedDeltaTime;
        if (cooldownSpawn > 0f) return;
        cooldownSpawn = spawnRate;

        Transform point = spawnPoints[Random.Range(0, spawnPoints.Length)];

        PasserbyScript passerby = _pool.Get();
        passerby.Spawn(point);   // reemplaza al SetPositionAndRotation
    }

    PasserbyScript CreatePasser()
    {
        PasserbyScript instance = Instantiate(passerbyPrefab);
        instance.SetPool(_pool);
        return instance;
    }

    void OnGet(PasserbyScript p) => p.gameObject.SetActive(true);
    void OnRelease(PasserbyScript p) => p.gameObject.SetActive(false);
    void OnDestroyPooledObject(PasserbyScript p) => Destroy(p.gameObject);
}