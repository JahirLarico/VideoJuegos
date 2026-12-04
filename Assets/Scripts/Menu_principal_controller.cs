using UnityEngine;
using UnityEngine.SceneManagement;

public class Menu_principal_controller : MonoBehaviour
{
    [Header("Nombre de la escena del juego")]
    [SerializeField] private string nombreEscenaJuego = "EscenaPrincipal";

    [Header("Paneles")]
    [SerializeField] private GameObject panelControles;
    [SerializeField] private GameObject panelCreditos;

    [Header("Botones principales")]
    [SerializeField] private GameObject[] botonesPrincipales;

    private void Start()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        MostrarMenuPrincipal();
    }

    public void MostrarMenuPrincipal()
    {
        if (panelControles != null)
            panelControles.SetActive(false);

        if (panelCreditos != null)
            panelCreditos.SetActive(false);

        foreach (GameObject boton in botonesPrincipales)
        {
            if (boton != null)
                boton.SetActive(true);
        }
    }

    public void Jugar()
    {
        SceneManager.LoadScene(nombreEscenaJuego);
    }

    public void MostrarControles()
    {
        foreach (GameObject boton in botonesPrincipales)
        {
            if (boton != null)
                boton.SetActive(false);
        }

        if (panelCreditos != null)
            panelCreditos.SetActive(false);

        if (panelControles != null)
            panelControles.SetActive(true);
    }

    public void MostrarCreditos()
    {
        foreach (GameObject boton in botonesPrincipales)
        {
            if (boton != null)
                boton.SetActive(false);
        }

        if (panelControles != null)
            panelControles.SetActive(false);

        if (panelCreditos != null)
            panelCreditos.SetActive(true);
    }

    public void VolverAlMenu()
    {
        MostrarMenuPrincipal();
    }

    public void Salir()
    {
        Application.Quit();
    }
}
