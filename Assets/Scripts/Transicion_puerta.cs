using System;
using System.Collections;
using UnityEngine;
public class Transicion_puerta : MonoBehaviour
{
    [Header("Panel de transicion")]
    [SerializeField] private GameObject panelTransicion;
    [SerializeField] private CanvasGroup grupoCanvas;

    [Header("Duracion del fundido")]
    [SerializeField] private float duracionOscurecer = 1.5f;
    [SerializeField] private float duracionAclarar = 1.5f;

    private bool transicionEnCurso;

    public bool TransicionEnCurso
    {
        get { return transicionEnCurso; }
    }

    private void Awake()
    {
        if (panelTransicion == null)
        {
            Debug.LogError("No se ha asignado PanelTransicionHora.");
            return;
        }

        if (grupoCanvas == null)
            grupoCanvas = panelTransicion.GetComponent<CanvasGroup>();

        if (grupoCanvas == null)
            grupoCanvas = panelTransicion.AddComponent<CanvasGroup>();

        grupoCanvas.alpha = 0f;
        grupoCanvas.interactable = false;
        grupoCanvas.blocksRaycasts = false;

        panelTransicion.SetActive(false);
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.T))
        {
            IniciarTransicion(() =>
            {
                Debug.Log("La pantalla esta completamente negra. Cambio ejecutado.");
            });
        }
    }
    public void IniciarTransicion(Action accionDuranteNegro)
    {
        if (transicionEnCurso)
            return;

        if (grupoCanvas == null)
        {
            Debug.LogError("No se ha configurado correctamente el panel de transicion.");
            return;
        }

        StartCoroutine(RealizarTransicion(accionDuranteNegro));
    }

    private IEnumerator RealizarTransicion(Action accionDuranteNegro)
    {
        transicionEnCurso = true;

        panelTransicion.SetActive(true);

        yield return StartCoroutine(
            CambiarTransparencia(0f, 1f, duracionOscurecer)
        );

        if (accionDuranteNegro != null)
            accionDuranteNegro.Invoke();

        yield return new WaitForSecondsRealtime(0.5f);

        yield return StartCoroutine(
            CambiarTransparencia(1f, 0f, duracionAclarar)
        );

        panelTransicion.SetActive(false);

        transicionEnCurso = false;
    }

    private IEnumerator CambiarTransparencia(
        float valorInicial,
        float valorFinal,
        float duracion)
    {
        if (duracion <= 0f)
        {
            grupoCanvas.alpha = valorFinal;
            yield break;
        }

        float tiempo = 0f;

        while (tiempo < duracion)
        {
            tiempo += Time.unscaledDeltaTime;

            float progreso = Mathf.Clamp01(tiempo / duracion);

            grupoCanvas.alpha = Mathf.Lerp(
                valorInicial,
                valorFinal,
                progreso
            );

            yield return null;
        }

        grupoCanvas.alpha = valorFinal;
    }

}
