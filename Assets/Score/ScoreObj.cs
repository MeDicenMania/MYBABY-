using UnityEngine;

public class ScoreObj : MonoBehaviour
{
    public AudioClip scoreSound;



    [SerializeField]  int ScoreValue;

    public float volume = 1f;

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
        if (!other.CompareTag("Player")) return;

        if (Collect(other.gameObject))
            Destroy(gameObject);

    }
}