using UnityEngine;

public class Uso_obligatorio_controller : MonoBehaviour
{
    private bool usoPendiente;

    public bool UsoPendiente
    {
        get { return usoPendiente; }
    }

    public void ExigirUsoPildora()
    {
        usoPendiente = true;
        Debug.Log("Debes utilizar la pildora para continuar.");
    }

    public void RegistrarUsoPildora()
    {
        if (!usoPendiente) return;

        usoPendiente = false;
        Debug.Log("Uso obligatorio de la pildora completado.");
    }
}
