using UnityEngine;

public class BrokenGlassTrap : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        // En ragdoll "other" es un hueso, el PlayerController esta en la raiz
        PlayerController player = other.GetComponentInParent<PlayerController>();
        if (player == null) return;

        if (player.IsDead) return;   // ya muriendo: no hacer nada

        //PARA CUALQUIER OTRO OBJETO/PELIGRO LETAL USAR "if (player.IsDead) return; player.Die();"

        player.Die();
    }
}