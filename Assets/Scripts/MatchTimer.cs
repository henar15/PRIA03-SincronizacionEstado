using Unity.Netcode;
using UnityEngine;
using TMPro;

// Reloj de partida sincronizado.
// Solo el servidor cuenta el tiempo y lo guarda en una NetworkVariable;
// los clientes únicamente leen el valor y lo pintan en el Canvas.
public class MatchTimer : NetworkBehaviour
{
    // Texto del Canvas principal donde enseño el tiempo (lo asigno en el Inspector)
    [SerializeField] private TMP_Text timerText;

    // Segundos de partida. Todos pueden leer, solo el servidor puede escribir.
    // Uso un int porque solo me interesan segundos enteros: así solo se envía
    // por la red una vez por segundo y no en cada frame.
    private NetworkVariable<int> seconds =
        new NetworkVariable<int>(
            0,
            NetworkVariableReadPermission.Everyone,
            NetworkVariableWritePermission.Server
        );

    // Acumulador local del servidor para sumar los deltaTime
    private float elapsed;

    public override void OnNetworkSpawn()
    {
        // En el servidor reinicio el reloj al empezar la partida
        if (IsServer)
        {
            elapsed = 0f;
            seconds.Value = 0;
        }

        // Me suscribo a los cambios para refrescar el texto en todos los clientes
        seconds.OnValueChanged += OnSecondsChanged;

        // Late join: cuando un jugador entra tarde, NGO ya le manda el valor actual
        // de la NetworkVariable al hacer el spawn, así que lo pinto directamente.
        UpdateText(seconds.Value);
    }

    public override void OnNetworkDespawn()
    {
        seconds.OnValueChanged -= OnSecondsChanged;
    }

    private void Update()
    {
        // Solo el servidor avanza el reloj; los clientes no tocan nada
        if (!IsServer || !IsSpawned) return;

        elapsed += Time.deltaTime;

        int nuevosSegundos = Mathf.FloorToInt(elapsed);

        // Solo escribo cuando cambia el segundo, para no marcar la variable como modificada cada frame
        if (nuevosSegundos != seconds.Value)
            seconds.Value = nuevosSegundos;
    }

    private void OnSecondsChanged(int oldValue, int newValue)
    {
        UpdateText(newValue);
    }

    private void UpdateText(int totalSeconds)
    {
        if (timerText == null) return;

        int min = totalSeconds / 60;
        int seg = totalSeconds % 60;
        timerText.text = $"Tiempo: {min:00}:{seg:00}";
    }
}
