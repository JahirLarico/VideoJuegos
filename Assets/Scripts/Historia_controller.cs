using UnityEngine;

public class Historia_controller : MonoBehaviour
{
    [Header("Progreso de las puertas")]

    public bool TrabajoDelDia2Completado { get; private set; }
    [SerializeField] private int siguientePuerta = 1;

    public bool PuedeUsarPuerta(int numeroPuerta)
    {
        return numeroPuerta == siguientePuerta;
    }

    public void RegistrarCambioPuerta(int numeroPuerta)
    {
        if (!PuedeUsarPuerta(numeroPuerta))
            return;

        Debug.Log("Se utilizo correctamente la puerta " + numeroPuerta);

        Dia_controller controladorDia = FindFirstObjectByType<Dia_controller>();

        if (numeroPuerta == 2 &&
            controladorDia != null &&
            controladorDia.DiaActual == 2)
        {
            TrabajoDelDia2Completado = true;
            Debug.Log("El trabajo del segundo dia ha comenzado.");
        }

        siguientePuerta++;

        if (siguientePuerta > 3)
        {
            Debug.Log("Se completaron los tres cambios de hora.");
        }
        else
        {
            Debug.Log("Ahora corresponde utilizar la puerta " + siguientePuerta);
        }
    }

    public void ReiniciarProgresoPuertas()
    {
        siguientePuerta = 1;

        Debug.Log("El progreso de las puertas se reinicio. Ahora corresponde la puerta 1.");
    }
}
