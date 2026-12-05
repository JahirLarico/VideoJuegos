
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class Llamada_controller : MonoBehaviour
{
    [Header("Referencias")]
    [SerializeField] private Inventario_hud inventario;
    [SerializeField] private Dialogo_controller sistemaDialogos;
    [SerializeField] private Image iconoTelefono;

    [Header("Configuracion visual")]
    [SerializeField] private Color colorAviso = Color.yellow;
    [SerializeField] private float velocidadParpadeo = 3f;
    [SerializeField] private float aumentoTamano = 1.2f;

    private LineaDialogo[] dialogosActuales;

    private bool llamadaPendiente;
    private bool conversacionEnCurso;

    private Color colorOriginal;
    private Vector3 escalaOriginal;

    public static bool BloqueaPuertas { get; private set; }

    public bool LlamadaPendiente => llamadaPendiente;

    private void Awake()
    {
        BloqueaPuertas = false;

        if (iconoTelefono != null)
        {
            colorOriginal = iconoTelefono.color;
            escalaOriginal = iconoTelefono.transform.localScale;
        }
    }

    private void Update()
    {
        if (!llamadaPendiente || iconoTelefono == null)
            return;

        float intensidad = Mathf.PingPong(
            Time.unscaledTime * velocidadParpadeo,
            1f
        );

        iconoTelefono.color = Color.Lerp(
            colorOriginal,
            colorAviso,
            intensidad
        );

        float escala = Mathf.Lerp(1f, aumentoTamano, intensidad);

        iconoTelefono.transform.localScale =
            escalaOriginal * escala;
    }

    public void ActivarLlamada(LineaDialogo[] nuevosDialogos)
    {
        if (llamadaPendiente || conversacionEnCurso)
            return;

        if (nuevosDialogos == null || nuevosDialogos.Length == 0)
        {
            Debug.LogWarning("La llamada no tiene dialogos configurados.");
            return;
        }

        if (inventario == null ||
            sistemaDialogos == null ||
            iconoTelefono == null)
        {
            Debug.LogError("Faltan referencias en Llamada_controller.");
            return;
        }

        if (sistemaDialogos.DialogoActivo)
        {
            Debug.LogWarning("No se puede activar la llamada durante otro dialogo.");
            return;
        }

        dialogosActuales = nuevosDialogos;

        llamadaPendiente = true;
        BloqueaPuertas = true;

        Debug.Log("Llamada entrante. Selecciona el telefono y pulsa Q.");
    }

    public void ContestarLlamada()
    {
        if (!llamadaPendiente)
            return;

        if (dialogosActuales == null || sistemaDialogos == null)
            return;

        bool iniciado = sistemaDialogos.IniciarDialogo(dialogosActuales);

        if (!iniciado)
        {
            Debug.LogWarning("No se pudo iniciar la conversacion telefonica.");
            return;
        }

        llamadaPendiente = false;
        conversacionEnCurso = true;

        RestaurarIcono();

        StartCoroutine(EsperarFinalConversacion());
    }

    private IEnumerator EsperarFinalConversacion()
    {
        while (sistemaDialogos.DialogoActivo)
        {
            yield return null;
        }

        conversacionEnCurso = false;
        BloqueaPuertas = false;

        dialogosActuales = null;

        Debug.Log("La llamada ha terminado. La historia puede continuar.");
    }

    private void RestaurarIcono()
    {
        if (iconoTelefono == null)
            return;

        iconoTelefono.color = colorOriginal;
        iconoTelefono.transform.localScale = escalaOriginal;
    }

    private void OnDisable()
    {
        RestaurarIcono();
    }
}
