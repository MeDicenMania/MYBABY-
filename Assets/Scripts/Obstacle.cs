using UnityEngine;

public class Obstacle : MonoBehaviour
{
    [Header("Configuracion del impacto")]
    public float bounceForce;

    private void OnCollisionEnter(Collision collision)
    {
        PlayerController player = collision.collider.GetComponentInParent<PlayerController>();
        if (player == null || player.isKnockedOut) return;

        Vector3 pushDirection = (player.transform.position - transform.position).normalized;

        pushDirection.y = 0.5f;
        pushDirection.Normalize();

        player.HitAndFall(pushDirection, bounceForce);
    }
}