
using System.Collections;
using UnityEngine;
public class Personaje2_controller : Interactuable_controller
{
    [Header("Sistema de dialogos")]
    [SerializeField] private Dialogo_controller sistemaDialogos;

    [Header("Dialogo del personaje")]
    [SerializeField] private string nombrePersonaje = "Desconocido";

    [TextArea(2, 5)]
    [SerializeField] private string[] mensajes;

    [Header("Desbloqueo de la pildora")]
    [SerializeField] private Inventario_hud inventario;

    private bool dialogoIniciado;
    private bool conversacionFinalizada;

    public override string TextoInteraccion
    {
        get { return "Hablar"; }
    }

    public override bool PuedeInteractuar
    {
        get
        {
            return !dialogoIniciado && !conversacionFinalizada;
        }
    }

    public override void Interactuar()
    {
        if (dialogoIniciado || conversacionFinalizada)
            return;

        IniciarConversacion();
    }

    private void IniciarConversacion()
    {
        if (sistemaDialogos == null)
        {
            Debug.LogError("No hay Dialogo_controller asignado.");
            return;
        }

        if (mensajes == null || mensajes.Length == 0)
            return;

        LineaDialogo[] nuevosDialogos =
            new LineaDialogo[mensajes.Length];

        for (int i = 0; i < mensajes.Length; i++)
        {
            nuevosDialogos[i] = new LineaDialogo
            {
                posicion = 2,
                nombre = nombrePersonaje,
                texto = mensajes[i]
            };
        }

        bool iniciado =
            sistemaDialogos.IniciarDialogo(nuevosDialogos);

        if (!iniciado)
            return;

        dialogoIniciado = true;

        StartCoroutine(EsperarFinalDialogo());
    }

    private IEnumerator EsperarFinalDialogo()
    {
        while (sistemaDialogos.DialogoActivo)
        {
            yield return null;
        }

        dialogoIniciado = false;
        conversacionFinalizada = true;

        if (inventario != null)
        {
            inventario.DesbloquearPildora();
        }
        else
        {
            Debug.LogWarning("No hay Inventario_hud asignado.");
        }
    }
}
