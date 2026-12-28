using Unity.Netcode;
using Unity.Netcode.Components;
using UnityEngine; 
using UnityEngine.InputSystem;

// Script copiado del video, no está en los Scripts de los proyectos
[DisallowMultipleComponent]
[RequireComponent(typeof(NetworkRigidbody))]
[RequireComponent(typeof(Rigidbody))]
[RequireComponent(typeof(NetworkObject))]
[RequireComponent(typeof(NetworkTransform))]
[RequireComponent(typeof(PlayerInput))]
public class PlayerMovementRb : NetworkBehaviour
{
    [SerializeField] private float maxSpeed = 7f;
    [SerializeField] private float acceleration = 30f;
    [SerializeField] private float deadZone = 0.1f;
    

    private Vector2 moveInput;
    private PlayerInput playerInput;
    private Rigidbody rb;
    

    private void Awake()
    {
        playerInput = GetComponent<PlayerInput>();
        rb = GetComponent<Rigidbody>();
    }

    public override void OnNetworkSpawn()
    {
        // Solo el owner usa input
        if (!IsOwner)
            playerInput.enabled = false;
        
    }

    public void FixedUpdate()
    {
        if (!IsOwner) return;
        
        SendMoveRpc(moveInput);
    }
    
    // New Input System: Action "Move" (Vector2)
    public void OnMove(InputValue value)
    {
        moveInput = value.Get<Vector2>();
    }
    
    [Rpc(SendTo.Server)]
    private void SendMoveRpc(Vector2 input)
    {
        Vector3 dir = new Vector3(input.x, 0f, input.y);

        // Aplicar zona muerta
        if (dir.sqrMagnitude < deadZone * deadZone)
            dir = Vector3.zero;

        // Evitar mayor velocidad en diagonal
        dir = Vector3.ClampMagnitude(dir, 1f);

        // Velocidad horizontal deseada
        Vector3 targetVelocity = dir * maxSpeed;

        // Velocidad horizontal actual
        Vector3 horizontalVel = new Vector3(
            rb.linearVelocity.x,
            0f,
            rb.linearVelocity.z
        );

        // Calcular el cambio de velocidad necesario
        Vector3 velocityChange = targetVelocity - horizontalVel;

        // Limitar el cambio según la aceleración
        velocityChange = Vector3.ClampMagnitude(
            velocityChange,
            acceleration * Time.fixedDeltaTime
        );

        rb.AddForce(velocityChange, ForceMode.VelocityChange);
    }
    
}