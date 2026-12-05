using UnityEngine;
using TMPro;

public class Interaccion_controller : MonoBehaviour
{
    [Header("Deteccion")]
    [SerializeField] private Camera camara;
    [SerializeField] private float distanciaMaxima = 5f;
    [SerializeField] private KeyCode teclaInteraccion = KeyCode.E;

    [Header("Interfaz")]
    [SerializeField] private TMP_Text textoInteraccion;

    private Interactuable_controller objetoActual;

    private void Start()
    {
        if (camara == null)
            camara = Camera.main;

        if (textoInteraccion != null)
            textoInteraccion.gameObject.SetActive(false);
    }

    private void Update()
    {
        if (Menu_pause_controller.JuegoPausado ||
            Dialogo_controller.ControlesBloqueados)
        {
            OcultarTexto();
            return;
        }

        DetectarObjeto();

        if (objetoActual != null &&
            objetoActual.PuedeInteractuar &&
            Input.GetKeyDown(teclaInteraccion))
        {
            objetoActual.Interactuar();
        }
    }

    private void DetectarObjeto()
    {
        objetoActual = null;

        if (camara == null)
        {
            OcultarTexto();
            return;
        }

        Ray rayo = camara.ViewportPointToRay(
            new Vector3(0.5f, 0.5f, 0f)
        );


        RaycastHit[] impactos = Physics.RaycastAll(
    rayo,
    distanciaMaxima
);

        System.Array.Sort(
            impactos,
            (a, b) => a.distance.CompareTo(b.distance)
        );

        objetoActual = null;

        foreach (RaycastHit impacto in impactos)
        {
            Interactuable_controller interactuable =
                impacto.collider.GetComponentInParent<Interactuable_controller>();

            if (interactuable != null)
            {
                objetoActual = interactuable;
                break;
            }
        }

        if (objetoActual == null ||
            !objetoActual.PuedeMostrarInteraccion)
        {
            OcultarTexto();
            return;
        }

        MostrarTexto(objetoActual.TextoInteraccion);
    }

    private void MostrarTexto(string texto)
    {
        if (textoInteraccion == null)
            return;

        textoInteraccion.text = "(E) " + texto;

        if (!textoInteraccion.gameObject.activeSelf)
            textoInteraccion.gameObject.SetActive(true);
    }

    private void OcultarTexto()
    {
        objetoActual = null;

        if (textoInteraccion != null &&
            textoInteraccion.gameObject.activeSelf)
        {
            textoInteraccion.gameObject.SetActive(false);
        }
    }

}