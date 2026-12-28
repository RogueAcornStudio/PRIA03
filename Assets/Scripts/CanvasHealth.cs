using UnityEngine;

// Este componente se encarga de hacer que un Canvas en el mundo 3D
// siempre mire hacia una cámara concreta (efecto billboard).
// Es típico en barras de vida, nombres de jugador o indicadores flotantes.
public class CanvasHealth : MonoBehaviour
{
    // Referencia a la cámara hacia la que el canvas debe orientarse.
    // Se marca como SerializeField para poder asignarla desde el Inspector
    // sin hacerla pública en la API del componente.
    [SerializeField] private Camera targetCamera;

    private void Awake()
    {
        if (targetCamera == null)
            targetCamera = Camera.main;
    }

    private void LateUpdate()
    {
        if (targetCamera == null) return;

        transform.LookAt(targetCamera.transform);
        transform.Rotate(0f, 180f, 0f);
    }
}