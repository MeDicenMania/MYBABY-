using UnityEngine;

public class CameraController : MonoBehaviour
{
    [Header("Objetivo")]
    public Transform target;
    public float heightOffset = 1.5f;

    [Header("Ragdoll")]
    public PlayerController player;          // el Player
    public Transform ragdollHips;            // mixamorig:Hips
    public float ragdollHeightOffset = 0.5f; // las caderas estan mas bajas que el centro del bebe parado
    public float followSmooth = 8f;          // suavizado SOLO al entrar/salir del ragdoll

    [Header("config de orbita")]
    public float distance = 6f;
    public float mouseSensitivityX = 3f;
    public float mouseSensitivityY = 3f;

    [Header("Limites verticales")]
    public float minYAngle;
    public float maxYAngle;

    private float currentX;
    private float currentY;

    private Vector3 followPos;
    private bool smoothing;
    private bool initialized;

    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void LateUpdate()
    {
        Debug.Log("target: " + target + " | currentY: " + currentY);
        if (target == null) return;

        currentX += Input.GetAxis("Mouse X") * mouseSensitivityX;
        currentY -= Input.GetAxis("Mouse Y") * mouseSensitivityY;
        currentY = Mathf.Clamp(currentY, minYAngle, maxYAngle);

        Quaternion rotation = Quaternion.Euler(currentY, currentX, 0);

        bool ragdoll = player != null && player.isKnockedOut && ragdollHips != null;
        Vector3 desired = ragdoll
            ? ragdollHips.position + Vector3.up * ragdollHeightOffset
            : target.position + Vector3.up * heightOffset;

        if (!initialized)
        {
            followPos = desired;
            initialized = true;
        }

        if (ragdoll) smoothing = true;

        if (smoothing)
        {
            float dist = Vector3.Distance(followPos, desired);
            if (dist > 10f)                       // respawn lejos: salto directo
            {
                followPos = desired;
                smoothing = false;
            }
            else
            {
                followPos = Vector3.Lerp(followPos, desired, 1f - Mathf.Exp(-followSmooth * Time.deltaTime));
                if (!ragdoll && dist < 0.05f)     // ya alcanzo al bebe: vuelve al seguimiento directo
                {
                    followPos = desired;
                    smoothing = false;
                }
            }
        }
        else
        {
            followPos = desired;                  // igual que antes: sin retraso
        }

        transform.position = followPos - (rotation * Vector3.forward * distance);
        transform.rotation = rotation;
    }
}