using UnityEngine;
using UnityEngine.AI;

public class zombie : MonoBehaviour
{
    public Transform jugador;
    private NavMeshAgent agent;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();

        NavMeshHit hit;
        if (!agent.isOnNavMesh && NavMesh.SamplePosition(transform.position, out hit, 5f, NavMesh.AllAreas))
        {
            transform.position = hit.position;
        }
    }

    void Update()
    {
        if (jugador != null && agent.isOnNavMesh)
        {
            agent.SetDestination(jugador.position);
        }
    }
}
