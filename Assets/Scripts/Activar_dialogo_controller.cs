
using UnityEngine;
using System.Collections;

public class Activar_dialogo_controller : MonoBehaviour
{
    [Header("Sistema de dialogos")]
    [SerializeField] private Dialogo_controller sistemaDialogos;

    [Header("Dialogo que se reproducira")]
    [SerializeField] private LineaDialogo[] dialogos;

    [Header("Configuracion")]
    [SerializeField] private bool activarUnaSolaVez = true;

    private bool jugadorDentro;
    private bool dialogoActivado;

    [Header("Uso obligatorio de la pildora")]
    [SerializeField] private bool exigirPildoraAlTerminar;
    [SerializeField] private Uso_obligatorio_controller controladorUsoPildora;

    [Header("Control del dia")]
    [SerializeField] private Dia_controller controladorDia;
    [SerializeField] private int diaNecesario = 1;

    [Header("Requisito de trabajo")]
    [SerializeField] private bool esperarTrabajoDia2;
    [SerializeField] private Historia_controller historia;

    private void Update()
    {
        if (!jugadorDentro)
            return;

        if (controladorDia == null ||
            controladorDia.DiaActual != diaNecesario)
            return;

        if (activarUnaSolaVez && dialogoActivado)
            return;

        if (esperarTrabajoDia2)
        {
            if (historia == null ||
                !historia.TrabajoDelDia2Completado)
                return;
        }

        if (sistemaDialogos == null ||
            sistemaDialogos.DialogoActivo)
            return;

        if (dialogos == null || dialogos.Length == 0)
            return;

        bool iniciado = sistemaDialogos.IniciarDialogo(dialogos);

        if (iniciado)
        {
            dialogoActivado = true;
            jugadorDentro = false;

            if (exigirPildoraAlTerminar)
                StartCoroutine(EsperarFinalDialogo());
        }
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

    private IEnumerator EsperarFinalDialogo()
    {
        while (sistemaDialogos.DialogoActivo)
        {
            yield return null;
        }

        if (controladorUsoPildora != null)
        {
            controladorUsoPildora.ExigirUsoPildora();
        }
    }
}
