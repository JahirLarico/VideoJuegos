using UnityEngine;

public class Puerta_controller : Interactuable_controller
{
   [Header("Identificacion de la puerta")]
    [SerializeField] private int numeroPuerta = 1;

    [Header("Control de la historia")]
    [SerializeField] private Historia_controller historia;

    [Header("Sistema de transicion")]
    [SerializeField] private Transicion_puerta transicionHora;

    [Header("Control de iluminacion")]
    [SerializeField] private Iluminacion_controller iluminacion;

    [Header("Personaje del trabajo")]
    [SerializeField] private GameObject personajeTrabajo;

    public override string TextoInteraccion
    {
        get
        {
            if (historia == null)
                return textoInteraccion;

            if (!historia.PuedeUsarPuerta(numeroPuerta))
                return "Aun no debo venir";

            return base.TextoInteraccion;
        }
    }

    public override bool PuedeInteractuar
    {
        get
        {
            return historia != null &&
                   transicionHora != null &&
                   iluminacion != null &&
                   !transicionHora.TransicionEnCurso &&
                   historia.PuedeUsarPuerta(numeroPuerta);
        }
    }

    public override void Interactuar()
    {
        if (historia == null ||
            transicionHora == null ||
            iluminacion == null)
        {
            Debug.LogError(
                "Falta asignar Historia, Transicion o Iluminacion en la puerta "
                + numeroPuerta
            );
            return;
        }

        if (!PuedeInteractuar)
            return;

        transicionHora.IniciarTransicion(() =>
        {
            AplicarHorario();
            ActualizarPersonajeTrabajo();

            historia.RegistrarCambioPuerta(numeroPuerta);

            Debug.Log("Se completo la transicion de la puerta " + numeroPuerta);
        });
    }

    private void AplicarHorario()
    {
        switch (numeroPuerta)
        {
            case 1:
                iluminacion.AplicarTarde();
                break;

            case 2:
                iluminacion.AplicarNoche();
                break;

            case 3:
                iluminacion.AplicarManana();
                break;

            default:
                Debug.LogWarning(
                    "No hay un horario configurado para la puerta " + numeroPuerta
                );
                break;
        }
    }

    private void ActualizarPersonajeTrabajo()
    {
        if (personajeTrabajo == null)
            return;

        if (numeroPuerta == 2)
        {
            personajeTrabajo.SetActive(true);
            Debug.Log("El personaje del trabajo ha aparecido.");
        }
        else if (numeroPuerta == 3)
        {
            personajeTrabajo.SetActive(false);
            Debug.Log("El personaje del trabajo ha desaparecido.");
        }
    }
}
