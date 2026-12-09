using UnityEngine;

public class ScoreObj : MonoBehaviour
{
    public AudioClip scoreSound;

    [SerializeField] int ScoreValue;

    public float volume = 1f;

    [Header("Animacion")]
    public float rotationSpeed = 60f;  // grados por segundo (bajalo para que gire mas lento)
    public float bobHeight = 0.1f;     // cuanto sube y baja
    public float bobSpeed = 1.5f;      // velocidad de la levitacion

    private bool collected;
    private Vector3 startPos;
    private float phase;

    void Start()
    {
        startPos = transform.position;
        phase = Random.value * Mathf.PI * 2f;  // que no floten todas sincronizadas
    }

    void Update()
    {
        // Gira en el lugar sobre el eje vertical
        transform.Rotate(0f, rotationSpeed * Time.deltaTime, 0f, Space.World);

        // Sube y baja un poquito
        float offset = Mathf.Sin(Time.time * bobSpeed + phase) * bobHeight;
        transform.position = startPos + Vector3.up * offset;
    }

    public bool Collect(GameObject player)
    {
        PlayerScore score = player.GetComponent<PlayerScore>();
        if (score == null || !score.addPoint(ScoreValue)) return false;

        if (scoreSound != null)
            AudioSource.PlayClipAtPoint(scoreSound, transform.position, volume);

        return true;
    }

    void OnTriggerEnter(Collider other)
    {
        if (collected) return;

        // Funciona con la raiz (caminando) y con cualquier hueso (ragdoll)
        PlayerController player = other.GetComponentInParent<PlayerController>();
        if (player == null) return;
        if (player.IsDead) return;

        // Sin chequeo de isKnockedOut a proposito: cuenta tambien en ragdoll
        if (Collect(player.gameObject))
        {
            collected = true;   // evita sumar dos veces si tocan varios colliders en el mismo frame
            Destroy(gameObject);
        }
    }
}