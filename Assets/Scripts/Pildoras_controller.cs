
using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.Events;

public class Pildoras_controller : MonoBehaviour
{
    [Header("Configuracion de las nubes")]
    [SerializeField] private Renderer renderizadorNubes;

    [SerializeField, Range(0f, 1f)]
    private float intensidadArcoirisObjetivo = 1f;

    [Header("Configuracion de la luz principal")]
    [SerializeField] private Light luzEscena;

    [SerializeField] private Color colorLuzObjetivo = Color.white;
    [SerializeField] private float intensidadLuzObjetivo = 0.2f;
    [SerializeField] private float rangoLuzObjetivo = 10f;

    [SerializeField, Range(1f, 179f)]
    private float anguloSpotObjetivo = 60f;

    [Header("Iluminacion ambiental")]
    [SerializeField]
    private Color colorAmbientalObjetivo =
        new Color(0.06f, 0.08f, 0.15f);

    [Header("Skybox")]
    [SerializeField] private bool modificarExposicionSkybox = false;
    [SerializeField] private float exposicionSkyboxObjetivo = 0.3f;

    [Header("Transicion de los efectos")]
    [SerializeField] private float duracionTransicion = 4f;

    [Header("Sistema de musica")]
    [SerializeField] private Musica_controller sistemaMusica;

    [Header("Evento de uso de la pildora")]
    [SerializeField] private UnityEvent eventoPildoraUtilizada;

    [Header("Sonidos aleatorios")]
    [SerializeField] private Transform jugador;
    [SerializeField] private GameObject[] sonidosAleatorios;
    [SerializeField] private float radioAlrededorJugador = 15f;

    [Header("Cantidad de sonidos simultaneos")]
    [SerializeField, Min(1)]
    private int maxSonidosSimultaneos = 3;

    [Header("Frecuencia de los sonidos")]
    [SerializeField] private float esperaPrimeraReproduccion = 25f;
    [SerializeField] private float intervaloInicial = 15f;
    [SerializeField] private float reduccionIntervalo = 2f;
    [SerializeField] private float intervaloMinimo = 4f;

    [Header("Audio espacial 3D")]
    [SerializeField] private float distanciaMinimaAudio = 1f;
    [SerializeField] private float distanciaMaximaAudio = 25f;
    [SerializeField] private float alturaSonido = 0f;

    private Material materialNubes;

    private float intensidadArcoirisInicial;
    private float intensidadArcoirisActual;

    private Color colorLuzInicial;
    private float intensidadLuzInicial;
    private float rangoLuzInicial;
    private float anguloSpotInicial;

    private Color colorAmbientalInicial;

    private Material skyboxMaterial;
    private float exposicionSkyboxInicial;

    private bool efectoActivado = false;
    private float tiempoInicio;

    private float tiempoRestanteSonido;
    private float intervaloActual;

    private bool advertenciaSonidosMostrada;

    private readonly List<GameObject> sonidosEnReproduccion =
        new List<GameObject>();

    private void Start()
    {
        if (jugador == null)
        {
            GameObject objetoJugador =
                GameObject.FindGameObjectWithTag("Player");

            if (objetoJugador != null)
                jugador = objetoJugador.transform;
        }

        if (renderizadorNubes != null)
        {
            materialNubes = renderizadorNubes.material;

            intensidadArcoirisActual =
                materialNubes.GetFloat("_Brillo_arcoiris");

            intensidadArcoirisInicial =
                intensidadArcoirisActual;
        }

        if (luzEscena != null)
        {
            colorLuzInicial = luzEscena.color;
            intensidadLuzInicial = luzEscena.intensity;
            rangoLuzInicial = luzEscena.range;
            anguloSpotInicial = luzEscena.spotAngle;
        }

        colorAmbientalInicial = RenderSettings.ambientLight;

        if (RenderSettings.skybox != null)
        {
            skyboxMaterial = new Material(RenderSettings.skybox);
            RenderSettings.skybox = skyboxMaterial;

            if (skyboxMaterial.HasProperty("_Exposure"))
            {
                exposicionSkyboxInicial =
                    skyboxMaterial.GetFloat("_Exposure");
            }
        }
    }

    private void Update()
    {
        if (!efectoActivado)
            return;

        ActualizarEfectos();
        ActualizarSonidosAleatorios();
    }

    private void ActualizarEfectos()
    {
        float progreso = ObtenerProgreso();

        if (materialNubes != null)
        {
            intensidadArcoirisActual = Mathf.Lerp(
                intensidadArcoirisInicial,
                intensidadArcoirisObjetivo,
                progreso
            );

            materialNubes.SetFloat(
                "_Brillo_arcoiris",
                intensidadArcoirisActual
            );
        }

        if (luzEscena != null)
        {
            luzEscena.color = Color.Lerp(
                colorLuzInicial,
                colorLuzObjetivo,
                progreso
            );

            luzEscena.intensity = Mathf.Lerp(
                intensidadLuzInicial,
                intensidadLuzObjetivo,
                progreso
            );

            if (luzEscena.type == LightType.Point ||
                luzEscena.type == LightType.Spot)
            {
                luzEscena.range = Mathf.Lerp(
                    rangoLuzInicial,
                    rangoLuzObjetivo,
                    progreso
                );
            }

            if (luzEscena.type == LightType.Spot)
            {
                luzEscena.spotAngle = Mathf.Lerp(
                    anguloSpotInicial,
                    anguloSpotObjetivo,
                    progreso
                );
            }
        }

        RenderSettings.ambientLight = Color.Lerp(
            colorAmbientalInicial,
            colorAmbientalObjetivo,
            progreso
        );

        if (modificarExposicionSkybox &&
            skyboxMaterial != null &&
            skyboxMaterial.HasProperty("_Exposure"))
        {
            skyboxMaterial.SetFloat(
                "_Exposure",
                Mathf.Lerp(
                    exposicionSkyboxInicial,
                    exposicionSkyboxObjetivo,
                    progreso
                )
            );
        }

        DynamicGI.UpdateEnvironment();
    }

    private float ObtenerProgreso()
    {
        if (duracionTransicion <= 0f)
            return 1f;

        return Mathf.Clamp01(
            (Time.time - tiempoInicio) / duracionTransicion
        );
    }

    public void UsarPildora()
    {
        eventoPildoraUtilizada?.Invoke();

        ActivarEfecto();
    }

    public void ActivarEfecto()
    {
        if (efectoActivado)
            return;

        efectoActivado = true;
        tiempoInicio = Time.time;

        intervaloActual = intervaloInicial;
        tiempoRestanteSonido = esperaPrimeraReproduccion;

        if (sistemaMusica != null)
        {
            sistemaMusica.ReproducirMusicaPildora();
        }
    }

    public void RestaurarEfecto()
    {
        efectoActivado = false;

        if (materialNubes != null)
        {
            materialNubes.SetFloat(
                "_Brillo_arcoiris",
                intensidadArcoirisInicial
            );

            intensidadArcoirisActual = intensidadArcoirisInicial;
        }

        if (luzEscena != null)
        {
            luzEscena.color = colorLuzInicial;
            luzEscena.intensity = intensidadLuzInicial;
            luzEscena.range = rangoLuzInicial;
            luzEscena.spotAngle = anguloSpotInicial;
        }

        RenderSettings.ambientLight = colorAmbientalInicial;

        if (skyboxMaterial != null &&
            skyboxMaterial.HasProperty("_Exposure"))
        {
            skyboxMaterial.SetFloat(
                "_Exposure",
                exposicionSkyboxInicial
            );
        }

        foreach (GameObject sonido in sonidosEnReproduccion)
        {
            if (sonido == null)
                continue;

            AudioSource[] fuentes =
                sonido.GetComponentsInChildren<AudioSource>(true);

            foreach (AudioSource fuente in fuentes)
            {
                if (fuente != null)
                    fuente.Stop();
            }

            Destroy(sonido);
        }

        sonidosEnReproduccion.Clear();

        intervaloActual = intervaloInicial;
        tiempoRestanteSonido = esperaPrimeraReproduccion;

        if (sistemaMusica != null)
        {
            sistemaMusica.RestaurarMusicaInicial();
        }

        DynamicGI.UpdateEnvironment();

        Debug.Log("Efecto de la pildora restaurado completamente.");
    }
    private void ActualizarSonidosAleatorios()
    {
        if (jugador == null)
            return;

        sonidosEnReproduccion.RemoveAll(
            sonido => sonido == null
        );

        if (sonidosAleatorios == null ||
            sonidosAleatorios.Length == 0)
        {
            if (!advertenciaSonidosMostrada)
            {
                Debug.LogWarning(
                    "No hay objetos de sonido asignados."
                );

                advertenciaSonidosMostrada = true;
            }

            return;
        }

        tiempoRestanteSonido -= Time.deltaTime;

        if (tiempoRestanteSonido > 0f)
            return;

        int espaciosDisponibles =
            maxSonidosSimultaneos - sonidosEnReproduccion.Count;

        if (espaciosDisponibles > 0)
        {
            // Decide aleatoriamente cuantos sonidos crear.
            int cantidadSonidos = Random.Range(
                1,
                espaciosDisponibles + 1
            );

            for (int i = 0; i < cantidadSonidos; i++)
            {
                ReproducirSonidoAleatorio();
            }
        }

        intervaloActual = Mathf.Max(
            intervaloMinimo,
            intervaloActual - reduccionIntervalo
        );

        tiempoRestanteSonido = intervaloActual;
    }

    private void ReproducirSonidoAleatorio()
    {
        if (sonidosAleatorios == null ||
            sonidosAleatorios.Length == 0)
            return;

        if (sonidosEnReproduccion.Count >=
            maxSonidosSimultaneos)
            return;

        int indiceInicial = Random.Range(
            0,
            sonidosAleatorios.Length
        );

        GameObject sonidoElegido = null;

        for (int i = 0; i < sonidosAleatorios.Length; i++)
        {
            int indice = (indiceInicial + i) %
                         sonidosAleatorios.Length;

            if (sonidosAleatorios[indice] != null)
            {
                sonidoElegido = sonidosAleatorios[indice];
                break;
            }
        }

        if (sonidoElegido == null)
            return;

        Vector2 posicionAleatoria =
            Random.insideUnitCircle * radioAlrededorJugador;

        Vector3 posicionSonido = jugador.position +
         new Vector3(
             posicionAleatoria.x,
             0f,
             posicionAleatoria.y
         );

        posicionSonido.y += alturaSonido;
        GameObject nuevoSonido = Instantiate(
            sonidoElegido,
            posicionSonido,
            sonidoElegido.transform.rotation
        );

        nuevoSonido.SetActive(true);

        AudioSource[] fuentesAudio =
            nuevoSonido.GetComponentsInChildren<AudioSource>(true);

        bool tieneAudioValido = false;

        foreach (AudioSource fuente in fuentesAudio)
        {
            if (fuente == null ||
                fuente.clip == null ||
                !fuente.gameObject.activeInHierarchy ||
                !fuente.enabled)
                continue;

            fuente.spatialBlend = 1f;
            fuente.minDistance = distanciaMinimaAudio;
            fuente.maxDistance = distanciaMaximaAudio;
            fuente.dopplerLevel = 0f;

            fuente.Play();

            if (fuente.isPlaying)
                tieneAudioValido = true;
        }

        if (!tieneAudioValido)
        {
            Debug.LogWarning(
                "El objeto " + sonidoElegido.name +
                " no tiene ningun AudioSource reproduciendose."
            );

            Destroy(nuevoSonido);
            return;
        }

        sonidosEnReproduccion.Add(nuevoSonido);

        StartCoroutine(
            EliminarCuandoTerminen(nuevoSonido, fuentesAudio)
        );
    }

    private IEnumerator EliminarCuandoTerminen(
        GameObject objetoSonido,
        AudioSource[] fuentes
    )
    {
        bool reproduciendo;

        do
        {
            reproduciendo = false;

            foreach (AudioSource fuente in fuentes)
            {
                if (fuente != null && fuente.isPlaying)
                {
                    reproduciendo = true;
                    break;
                }
            }

            yield return null;

        } while (reproduciendo);

        sonidosEnReproduccion.Remove(objetoSonido);

        if (objetoSonido != null)
            Destroy(objetoSonido);
    }
}
