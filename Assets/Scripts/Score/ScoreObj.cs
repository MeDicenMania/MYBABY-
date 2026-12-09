using UnityEngine;

public class ScoreObj : MonoBehaviour
{
    public AudioClip scoreSound;

    [SerializeField] int ScoreValue;

    public float volume = 1f;

    private bool collected;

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