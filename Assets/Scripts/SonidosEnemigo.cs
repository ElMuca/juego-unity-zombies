using UnityEngine;

public class SonidosEnemigo : MonoBehaviour
{
    [Header("Clips de sonido")]
    public AudioClip sonidoPaso;
    public AudioClip sonidoAtaque;
    public AudioClip sonidoMuerte;
    public AudioClip sonidoGrito;

    [Header("Volumen")]
    [Range(0f, 1f)] public float volumen = 1f;

    private AudioSource audioSource;

    void Awake()
    {
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
        }
        audioSource.playOnAwake = false;
        audioSource.spatialBlend = 1f; // Sonido 3D: se oye más cerca del enemigo
    }

    void OnDisable()
    {
        if (audioSource != null) audioSource.Stop();
    }

    // Estas funciones se llaman desde los Animation Events
    public void SonarPaso()    { Reproducir(sonidoPaso); }
    public void SonarAtaque()  { Reproducir(sonidoAtaque); }
    public void SonarMuerte()  { Reproducir(sonidoMuerte); }
    public void SonarGrito()   { Reproducir(sonidoGrito); }

    private void Reproducir(AudioClip clip)
    {
        if (clip != null) audioSource.PlayOneShot(clip, volumen);
    }
}
