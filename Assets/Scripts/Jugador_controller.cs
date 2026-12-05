
using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class Jugador_controller : MonoBehaviour
{
    [Header("Movimiento")]
    public float velocidad = 5f;
    public float gravedad = -9.81f;
    public float fuerzaSalto = 2f;

    [Header("Correr")]
    public KeyCode teclaCorrer = KeyCode.LeftShift;
    public float multiplicadorCorrer = 2.0f;

    private CharacterController controlador;
    private Vector3 velocidadVertical;
    private Transform camara;

    [Header("Control de uso obligatorio de la pildora")]
    [SerializeField] private Uso_obligatorio_controller controladorUsoPildora;

    void Start()
    {
        controlador = GetComponent<CharacterController>();

        if (Camera.main != null)
        {
            camara = Camera.main.transform;
        }
    }

    void Update()
    {

        if (Menu_pause_controller.JuegoPausado ||
    Dialogo_controller.ControlesBloqueados ||
    (controladorUsoPildora != null && controladorUsoPildora.UsoPendiente))
        {
            return;
        }

        float horizontal = Input.GetAxisRaw("Horizontal");
        float vertical = Input.GetAxisRaw("Vertical");

        if (Dialogo_controller.ControlesBloqueados)
            return;

        Vector3 adelante = camara != null
            ? camara.forward
            : transform.forward;

        Vector3 derecha = camara != null
            ? camara.right
            : transform.right;

        adelante.y = 0f;
        derecha.y = 0f;

        adelante.Normalize();
        derecha.Normalize();

        Vector3 movimiento =
            derecha * horizontal + adelante * vertical;

        movimiento = Vector3.ClampMagnitude(movimiento, 1f);

        bool estaCorriendo = Input.GetKey(teclaCorrer);

        float velocidadActual = estaCorriendo
            ? velocidad * multiplicadorCorrer
            : velocidad;

        if (controlador.isGrounded && velocidadVertical.y < 0f)
        {
            velocidadVertical.y = -2f;
        }

        if (controlador.isGrounded &&
            Input.GetKeyDown(KeyCode.Space))
        {
            velocidadVertical.y =
                Mathf.Sqrt(fuerzaSalto * -2f * gravedad);
        }

        velocidadVertical.y += gravedad * Time.deltaTime;

        Vector3 movimientoFinal =
            movimiento * velocidadActual + velocidadVertical;

        controlador.Move(movimientoFinal * Time.deltaTime);
    }
}
