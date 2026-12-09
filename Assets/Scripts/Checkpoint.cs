using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Collider))]
public class Checkpoint : MonoBehaviour
{
    [Header("Puntaje")]
    [SerializeField] int scoreValue = 100;   // GDD: +100 por checkpoint. Poné 0 si no lo queres sumar todavia

    [Header("Feedback (todo opcional)")]
    [SerializeField] Light checkpointLight;
    [SerializeField] Color inactiveColor = Color.gray;
    [SerializeField] Color activeColor = Color.green;
    [SerializeField] AudioClip activateSound;
    [SerializeField, Range(0f, 1f)] float volume = 1f;

    private bool activated;

    void Start()
    {
        SetColor(inactiveColor);
       
    }

    private void OnTriggerEnter(Collider other)
    {
        if (activated || !other.CompareTag("Player")) return;
        if (!other.TryGetComponent<PlayerController>(out PlayerController player)) return;
        if (player.isKnockedOut) return;

        // Se marca antes de nada: el Player tiene 2 colliders y este evento se dispara una vez por cada uno
        activated = true;

        player.SetCheckpoint();

        if (scoreValue != 0 && other.TryGetComponent<PlayerScore>(out PlayerScore score))
            score.addPoint(scoreValue);

        SetColor(activeColor);

        if (activateSound != null)
            AudioSource.PlayClipAtPoint(activateSound, transform.position, volume);

    }

    private void SetColor(Color color)
    {
        if (checkpointLight != null)
            checkpointLight.color = color;
    }
}