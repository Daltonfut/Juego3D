using System.Collections;
using UnityEngine;
using UnityEngine.AI;

public class GeneracionEnemigos : MonoBehaviour
{
    public Transform[] puntosInicio;

    public TimerEnemigos timerEnemigos;
    private float tasaRefrescoEnemigos = 3.0f;
    public float velocidadEnemigo = 3.0f;
    public float dificultadEnemigos = 0;

    public GameObject enemigo;
    public Transform parentObject;

    void Start()
    {
        timerEnemigos = FindObjectOfType<TimerEnemigos>();
        StartCoroutine(DificultadEnemigos());
    }

    void Update()
    {
        dificultadEnemigos = timerEnemigos.getTimerEnemigos();

        if (dificultadEnemigos > 0 && dificultadEnemigos < 20)
        {
            tasaRefrescoEnemigos = 3.0f;
            velocidadEnemigo = 3.0f;
        }
        if (dificultadEnemigos > 21 && dificultadEnemigos < 40)
        {
            tasaRefrescoEnemigos = 2.0f;
            velocidadEnemigo = 4.0f;
        }
        if (dificultadEnemigos > 41 && dificultadEnemigos < 60)
        {
            tasaRefrescoEnemigos = 1.0f;
            velocidadEnemigo = 5.0f;
        }
    }

    private void GeneraEnemigos()
    {
        if (puntosInicio.Length == 0 || enemigo == null) return;

        int aleatorioPuntosInicio = Random.Range(0, puntosInicio.Length);
        GameObject nuevoEnemigo = Instantiate(
            enemigo,
            puntosInicio[aleatorioPuntosInicio].position,
            puntosInicio[aleatorioPuntosInicio].rotation,
            parentObject
        );

        NavMeshAgent agent = nuevoEnemigo.GetComponent<NavMeshAgent>();
        agent.speed = velocidadEnemigo;
    }

    IEnumerator DificultadEnemigos()
    {
        while (true)
        {
            yield return new WaitForSeconds(tasaRefrescoEnemigos);
            GeneraEnemigos();
        }
    }
}
