
using UnityEngine;

public class Activador_llamada_controller : MonoBehaviour
{
    [Header("Control de llamada")]
    [SerializeField] private Llamada_controller controladorLlamada;

    [Header("Control de la historia")]
    [SerializeField] private Historia_controller historia;

    [Header("Dialogo de esta llamada")]
    [SerializeField] private LineaDialogo[] dialogos;

    [Header("Control del dia")]
    [SerializeField] private Dia_controller controladorDia;
    [SerializeField] private int diaNecesario = 1;

    [Header("Requisito de trabajo")]
    [SerializeField] private bool esperarTrabajoDia2;

    private bool jugadorDentro;
    private bool llamadaActivada;

    private void Update()
    {
        if (!jugadorDentro || llamadaActivada)
            return;

        if (historia == null ||
            controladorLlamada == null ||
            controladorDia == null)
            return;

        if (controladorDia.DiaActual != diaNecesario)
            return;

        if (diaNecesario == 1)
        {
            if (!historia.PuedeUsarPuerta(2))
                return;
        }

        if (esperarTrabajoDia2)
        {
            if (!historia.TrabajoDelDia2Completado)
                return;
        }

        controladorLlamada.ActivarLlamada(dialogos);

        llamadaActivada = true;

        Debug.Log("Se activo la llamada del dia " + diaNecesario);
    }

    private void OnTriggerEnter(Collider otro)
    {
        if (!otro.CompareTag("Player"))
            return;

        jugadorDentro = true;
    }

    private void OnTriggerExit(Collider otro)
    {
        if (!otro.CompareTag("Player"))
            return;

        jugadorDentro = false;
    }
}
