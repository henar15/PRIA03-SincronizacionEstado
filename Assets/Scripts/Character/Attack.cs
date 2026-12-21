using Unity.Netcode;
using UnityEngine;
using UnityEngine.InputSystem;

public class Attack : NetworkBehaviour
{
    [Header("Attack")]
    [Tooltip("Distancia máxima del ataque.")]
    [SerializeField] private float attackRange = 2f;

    [Tooltip("Fuerza del empujón.")]
    [SerializeField] private float pushForce = 6f;

    [Tooltip("Tiempo entre ataques.")]
    [SerializeField] private float cooldown = 0.5f;

    // Añado el daño que hace cada empujón para poder ajustarlo desde el Inspector
    [Tooltip("Vida que quita cada empujón.")]
    [SerializeField] private int damage = 10;

    private float lastAttackTime;
    private CharacterMotorCC _cm;

    private void Awake()
    {
            _cm = GetComponent<CharacterMotorCC>();
    }

    // Input action
    public void OnAttack(InputValue value)
    {
        if (!IsOwner) return;

        if (!value.isPressed) return;

        if (Time.time - lastAttackTime < cooldown) return;

        lastAttackTime = Time.time;

        AttackServerRpc(transform.position, transform.forward);
    }

    [Rpc(SendTo.Server)]
    private void AttackServerRpc(Vector3 pos, Vector3 forward)
    {
        Collider[] hits = Physics.OverlapSphere(pos + forward, attackRange);

        foreach (Collider c in hits)
        {
            CharacterMotorCC motor = c.GetComponent<CharacterMotorCC>();

            if (motor == null || motor==_cm) continue;

            Vector3 dir = (motor.transform.position - pos).normalized;

            motor.ApplyExternalForce(dir * pushForce);

            // Además del empujón, le quito vida al jugador golpeado.
            // Esto se ejecuta en el servidor (estamos dentro del ServerRpc), así que
            // puedo escribir en su NetworkVariable de vida y se replica sola a todos los clientes.
            PlayerStats stats = motor.GetComponent<PlayerStats>();
            if (stats != null)
            {
                // ServerSetHealth ya hace el Clamp entre 0 y 100, así que la vida nunca baja de 0
                stats.ServerSetHealth(stats.Health - damage);
            }
        }
    }
}