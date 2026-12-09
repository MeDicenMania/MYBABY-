using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Collider))]
public class Checkpoint : MonoBehaviour
{
    [Header("Puntaje")]
    [SerializeField] int scoreValue = 100;   // GDD: +100 por checkpoint. si no queremo sumar nada se cambia a 0

    [Header("Feedback (todo opcional)")]
    [SerializeField] Renderer glowRenderer;
    [SerializeField] Color inactiveColor = Color.gray;
    [SerializeField] Color activeColor = Color.green;
    [SerializeField] AudioClip activateSound;
    [SerializeField, Range(0f, 1f)] float volume = 1f;
    [SerializeField] GameObject message;      // texto UI "Checkpoint Alcanzado"
    [SerializeField] float messageDuration = 2f;

    private bool activated;

    void Start()
    {
        SetColor(inactiveColor);
        if (message != null) message.SetActive(false);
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

        if (message != null)
            StartCoroutine(ShowMessage());
    }

    private void SetColor(Color color)
    {
        if (glowRenderer != null)
            glowRenderer.material.color = color;
    }

    private IEnumerator ShowMessage()
    {
        message.SetActive(true);
        yield return new WaitForSeconds(messageDuration);
        message.SetActive(false);
    }
}