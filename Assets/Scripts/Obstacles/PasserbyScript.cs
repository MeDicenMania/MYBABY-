using UnityEngine;
using UnityEngine.Pool;

public class PasserbyScript : MonoBehaviour
{
    [SerializeField] private PasserbyData data;

    [Tooltip("Gira el frente del objeto en Y. Probá 0, 90, 180 o -90 hasta que mire para donde avanza")]
    [SerializeField] private float yawOffset = 0f;

    private IObjectPool<PasserbyScript> _objectPool;
    private bool released;

    private Quaternion baseRotation;   // rotacion original del prefab (la que corrige el modelo)
    private Vector3 moveDir = Vector3.forward;

    void Awake()
    {
        baseRotation = transform.rotation;
    }

    public void SetPool(IObjectPool<PasserbyScript> pool) => _objectPool = pool;

    // Lo llama el pool cada vez que lo saca
    public void Spawn(Transform point)
    {
        released = false;

        // Direccion de avance: horizontal, siempre la del spawn point
        Vector3 dir = point.forward;
        dir.y = 0f;
        moveDir = dir.sqrMagnitude > 0.001f ? dir.normalized : Vector3.forward;

        // Hacia donde mira el modelo: solo el offset lo gira, el avance no cambia
        Quaternion yaw = Quaternion.LookRotation(moveDir, Vector3.up);
        transform.SetPositionAndRotation(
            point.position,
            yaw * Quaternion.Euler(0f, yawOffset, 0f) * baseRotation);
    }

    void Update()
    {
        transform.Translate(moveDir * data.walkSpeed * Time.deltaTime, Space.World);
    }

    void OnCollisionEnter(Collision collision)
    {
        PlayerController player = collision.gameObject.GetComponent<PlayerController>();

        if (player != null && !player.isKnockedOut)
        {
            Vector3 pushDirection = (collision.transform.position - transform.position).normalized;
            pushDirection.y = 0.5f;
            pushDirection.Normalize();

            player.HitAndFall(pushDirection, data.bounceForce);
        }

        if (collision.gameObject.layer == LayerMask.NameToLayer("Pared"))
        {
            Deactivate();
        }
           
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Back") || other.gameObject.layer == LayerMask.NameToLayer("Pared"))
            Deactivate();
    }

    public void Deactivate()
    {
        if (released || _objectPool == null) return;
        released = true;
        _objectPool.Release(this);
    }
}