
using UnityEngine;
using UnityEngine.SceneManagement;

public class Menu_pause_controller : MonoBehaviour
{
    [Header("Panel del menu de pausa")]
    [SerializeField] private GameObject panelPausa;

    [Header("Escena del menu principal")]
    [SerializeField] private string nombreEscenaMenu = "MenuPrincipal";

    public static bool JuegoPausado { get; private set; }

    private void Start()
    {
        Time.timeScale = 1f;
        AudioListener.pause = false;

        JuegoPausado = false;

        if (panelPausa != null)
            panelPausa.SetActive(false);

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (JuegoPausado)
                ContinuarJuego();
            else
                PausarJuego();
        }
    }

    public void PausarJuego()
    {
        if (JuegoPausado)
            return;

        JuegoPausado = true;

        Time.timeScale = 0f;
        AudioListener.pause = true;

        if (panelPausa != null)
            panelPausa.SetActive(true);

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void ContinuarJuego()
    {
        Debug.Log("CONTINUAR: FUNCION EJECUTADA");

        if (!JuegoPausado)
            return;

        JuegoPausado = false;

        Time.timeScale = 1f;
        AudioListener.pause = false;

        if (panelPausa != null)
            panelPausa.SetActive(false);

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    public void SalirAlMenu()
    {
        Debug.Log("SALIR: FUNCION EJECUTADA");

        JuegoPausado = false;

        Time.timeScale = 1f;
        AudioListener.pause = false;

        SceneManager.LoadScene(nombreEscenaMenu);
    }
    public void ProbarBoton()
    {
        Debug.Log("EL BOTON FUNCIONA CORRECTAMENTE");
    }
}
