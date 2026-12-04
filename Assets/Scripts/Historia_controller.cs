using UnityEngine;

public class Historia_controller : MonoBehaviour
{
    [Header("Progreso de las puertas")]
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
}
