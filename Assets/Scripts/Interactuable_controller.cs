using UnityEngine;

public abstract class Interactuable_controller : MonoBehaviour
{
    [Header("Configuracion de interaccion")]
    [SerializeField] protected string textoInteraccion = "Interactuar";

    public virtual string TextoInteraccion
    {
        get { return textoInteraccion; }
    }

    public virtual bool PuedeMostrarInteraccion
    {
        get { return true; }
    }

    public virtual bool PuedeInteractuar
    {
        get { return true; }
    }

    public abstract void Interactuar();

}