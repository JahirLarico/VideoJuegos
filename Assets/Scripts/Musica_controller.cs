
using UnityEngine;

public class Musica_controller : MonoBehaviour
{
    [Header("Reproductor de musica")]
    [SerializeField] private AudioSource reproductorMusica;

    [Header("Musicas")]
    [SerializeField] private AudioClip musicaInicial;
    [SerializeField] private AudioClip musicaPildora;

    private bool musicaPildoraActiva;

    private void Start()
    {
        if (reproductorMusica == null)
        {
            Debug.LogError("No hay un AudioSource asignado.");
            return;
        }

        ReproducirMusicaInicial();
    }

    public void ReproducirMusicaInicial()
    {
        if (reproductorMusica == null || musicaInicial == null)
            return;

        musicaPildoraActiva = false;

        reproductorMusica.Stop();

        reproductorMusica.clip = musicaInicial;
        reproductorMusica.loop = true;
        reproductorMusica.time = 0f;

        reproductorMusica.Play();
    }

    public void ReproducirMusicaPildora()
    {
        if (reproductorMusica == null || musicaPildora == null)
            return;

        musicaPildoraActiva = true;

        reproductorMusica.Stop();

        reproductorMusica.clip = musicaPildora;
        reproductorMusica.loop = true;
        reproductorMusica.time = 0f;

        reproductorMusica.Play();
    }

    public void RestaurarMusicaInicial()
    {
        if (!musicaPildoraActiva)
            return;

        ReproducirMusicaInicial();
    }

    public void DetenerMusica()
    {
        if (reproductorMusica == null)
            return;

        reproductorMusica.Stop();
        musicaPildoraActiva = false;
    }
}
