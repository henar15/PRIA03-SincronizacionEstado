using Unity.Netcode;
using Unity.Netcode.Components;
using UnityEngine; 
using UnityEngine.InputSystem;

[RequireComponent(typeof(NetworkObject))]
[RequireComponent(typeof(NetworkTransform))]
[RequireComponent(typeof(PlayerInput))]
public class PlayerMovement : NetworkBehaviour
{
    [SerializeField] private float speed = 5f;

    private Vector2 moveInput;
    private PlayerInput playerInput;

    private void Awake()
    {
        playerInput = GetComponent<PlayerInput>();
    }

    public override void OnNetworkSpawn()
    {
        // Solo el owner usa input
        if (!IsOwner)
            playerInput.enabled = false;
    }

    // New Input System: Action "Move" (Vector2)
    public void OnMove(InputValue value)
    {
        moveInput = value.Get<Vector2>();
    }

    private void FixedUpdate()
    {
        if (!IsOwner) return;

        /*Vector3 dir = new Vector3(moveInput.x, 0f, moveInput.y);

        if (dir.sqrMagnitude > 0.05f)
        {
            transform.position += dir * speed * Time.deltaTime;
        }*/
        // El cliente NO mueve
        SendMoveRpc(moveInput);
    }
    
    [Rpc(SendTo.Server)]
    private void SendMoveRpc(Vector2 input)
    {
        // El servidor mueve realmente
        Vector3 dir = new Vector3(input.x, 0f, input.y);

        if (dir.sqrMagnitude > 0.01f)
        {
            transform.position += dir * speed * Time.fixedDeltaTime;
        }
    }
    
}


