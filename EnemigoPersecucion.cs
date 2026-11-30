using UnityEngine;
using UnityEngine.AI;

public class EnemigoPersecucion : MonoBehaviour
{
    [SerializeField] private Transform jugador;
    [SerializeField] private float rangoDeteccion = 15f;
    [SerializeField] private float intervaloRecalculo = 0.2f;

    private NavMeshAgent agente;
    private float temporizador;

    private void Awake()
    {
        agente = GetComponent<NavMeshAgent>();
    }

    private void Update()
    {
        float distancia = Vector3.Distance(transform.position, jugador.position);

        // Si el jugador esta lejos, el enemigo se queda quieto
        if (distancia > rangoDeteccion)
        {
            agente.ResetPath();
            return;
        }

        // Recalcular la ruta solo cada cierto tiempo
        temporizador -= Time.deltaTime;
        if (temporizador <= 0f)
        {
            agente.SetDestination(jugador.position);
            temporizador = intervaloRecalculo;
        }

        // Llego al rango de ataque
        if (!agente.pathPending && agente.remainingDistance <= agente.stoppingDistance)
        {
            // Aqui se activaria el ataque
        }
    }
}
