
using UnityEngine;
using UnityEngine.Rendering;

public class Iluminacion_controller : MonoBehaviour
{
    [System.Serializable]
    public class ConfiguracionHora
    {
        [Header("Luz principal")]
        public Color colorLuz = Color.white;
        [Range(0f, 5f)]
        public float intensidadLuz = 1f;

        [Header("Luz ambiental")]
        public Color colorCielo = Color.white;
        public Color colorHorizonte = Color.gray;
        public Color colorSuelo = Color.gray;
        [Range(0f, 3f)]
        public float intensidadAmbiente = 1f;

        [Header("Skybox")]
        public Color tinteCielo = Color.white;
        [Range(0f, 8f)]
        public float exposicionCielo = 1f;
    }

    [Header("Luz principal")]
    [SerializeField] private Light luzPrincipal;

    [Header("Configuraciones de horario")]
    [SerializeField] private ConfiguracionHora manana;
    [SerializeField] private ConfiguracionHora tarde;
    [SerializeField] private ConfiguracionHora noche;

    private Material skyboxOriginal;
    private Material skyboxInstancia;

    private void Awake()
    {
        if (luzPrincipal == null)
        {
            Debug.LogError("No se ha asignado la luz principal.");
        }

        if (RenderSettings.skybox != null)
        {
            skyboxOriginal = RenderSettings.skybox;
            skyboxInstancia = new Material(skyboxOriginal);
            RenderSettings.skybox = skyboxInstancia;
        }
    }

    private void Start()
    {
        AplicarManana();
    }

    public void AplicarManana()
    {
        AplicarConfiguracion(manana);
        Debug.Log("Iluminacion de manana aplicada.");
    }

    public void AplicarTarde()
    {
        AplicarConfiguracion(tarde);
        Debug.Log("Iluminacion de tarde aplicada.");
    }

    public void AplicarNoche()
    {
        AplicarConfiguracion(noche);
        Debug.Log("Iluminacion de noche aplicada.");
    }

    private void AplicarConfiguracion(ConfiguracionHora configuracion)
    {
        if (luzPrincipal != null)
        {
            luzPrincipal.color = configuracion.colorLuz;
            luzPrincipal.intensity = configuracion.intensidadLuz;
        }

        RenderSettings.ambientMode = AmbientMode.Trilight;
        RenderSettings.ambientSkyColor = configuracion.colorCielo;
        RenderSettings.ambientEquatorColor = configuracion.colorHorizonte;
        RenderSettings.ambientGroundColor = configuracion.colorSuelo;
        RenderSettings.ambientIntensity = configuracion.intensidadAmbiente;

        if (skyboxInstancia != null)
        {
            if (skyboxInstancia.HasProperty("_Tint"))
                skyboxInstancia.SetColor("_Tint", configuracion.tinteCielo);

            if (skyboxInstancia.HasProperty("_SkyTint"))
                skyboxInstancia.SetColor("_SkyTint", configuracion.tinteCielo);

            if (skyboxInstancia.HasProperty("_Exposure"))
                skyboxInstancia.SetFloat("_Exposure", configuracion.exposicionCielo);
        }

        DynamicGI.UpdateEnvironment();
    }

    private void OnDestroy()
    {
        if (skyboxInstancia != null)
        {
            RenderSettings.skybox = skyboxOriginal;
            Destroy(skyboxInstancia);
        }
    }
}
