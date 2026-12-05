
using UnityEngine;

public class Dia_controller : MonoBehaviour
{
    [SerializeField] private int diaActual = 1;

    public int DiaActual
    {
        get { return diaActual; }
    }

    public void CambiarDia(int nuevoDia)
    {
        diaActual = nuevoDia;
        Debug.Log("Ahora estamos en el dia " + diaActual);
    }
}
