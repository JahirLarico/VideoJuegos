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

    [Header("Uso obligatorio de la pildora")]
    [SerializeField] private Uso_obligatorio_controller controladorUsoPildora;

    [Header("Restauracion del efecto de la pildora")]
    [SerializeField] private Pildoras_controller controladorPildora;

    [Header("Control de los dias")]
    [SerializeField] private Dia_controller controladorDia;
    public override string TextoInteraccion
    {
        get
        {
            if (numeroPuerta == 3 &&
    (controladorUsoPildora == null ||
     controladorUsoPildora.UsoPendiente))
            {
                return "Debo tomar la pildora";
            }

            if (Llamada_controller.BloqueaPuertas)
                return "Contesta el telefono";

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
            return (numeroPuerta != 3 ||
 (controladorUsoPildora != null &&
  !controladorUsoPildora.UsoPendiente)) &&
                historia != null &&
                   transicionHora != null &&
                   iluminacion != null &&
                   !transicionHora.TransicionEnCurso &&
                   !Llamada_controller.BloqueaPuertas &&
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

            if (numeroPuerta == 3 &&
                controladorDia != null &&
                controladorDia.DiaActual == 2)
            {
                historia.ReiniciarProgresoPuertas();
            }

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

                if (controladorPildora != null)
                {
                    controladorPildora.RestaurarEfecto();
                }

                if (controladorDia != null)
                {
                    controladorDia.CambiarDia(2);
                }
                break;
        }
    }

    private void ActualizarPersonajeTrabajo()
    {
        if (personajeTrabajo == null)
            return;

        if (numeroPuerta == 2 &&
            controladorDia != null &&
            controladorDia.DiaActual == 1)
        {
            personajeTrabajo.SetActive(true);

            Debug.Log("El personaje del trabajo ha aparecido por primera vez.");
        }
        else if (numeroPuerta == 3)
        {
            personajeTrabajo.SetActive(false);

            Debug.Log("El personaje del trabajo ha desaparecido definitivamente.");
        }
    }

}
