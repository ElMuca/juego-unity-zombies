using UnityEngine;
using System.Collections;

public class Municion : MonoBehaviour
{
    public int capacidadCargador = 30;
    public int balasActuales = 30;
    public int municionReserva = 90;

    public float tiempoRecarga = 1.5f;

    public bool recargando = false;
    private float tiempoRestanteRecarga = 0f;

    [Header("Animación de recarga")]
    public float anguloInclinacion = 30f;
    public float velocidadAnimacion = 6f;

    [Header("Sonidos de recarga (en orden)")]
    public AudioClip[] sonidosRecarga;   // Rifle: 5 clips. Pistola: 4 clips.
    private AudioSource audioSource;
    private Coroutine corrutinaSonido;

    private Quaternion rotacionOriginal;
    private bool rotacionGuardada = false;

    void Awake()
    {
        rotacionOriginal = transform.localRotation;
        rotacionGuardada = true;

        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
        }
        audioSource.playOnAwake = false;
    }

    void Update()
    {
        AnimarRecarga();

        if (!recargando) return;

        tiempoRestanteRecarga -= Time.deltaTime;

        if (tiempoRestanteRecarga <= 0f)
        {
            FinalizarRecarga();
        }
    }

    private void AnimarRecarga()
    {
        if (!rotacionGuardada) return;

        Quaternion objetivo = recargando
            ? rotacionOriginal * Quaternion.Euler(0f, 0f, anguloInclinacion)
            : rotacionOriginal;

        transform.localRotation = Quaternion.Slerp(
            transform.localRotation,
            objetivo,
            Time.deltaTime * velocidadAnimacion
        );
    }

    public bool ConsumirBala()
    {
        if (recargando || balasActuales <= 0)
        {
            return false;
        }

        balasActuales--;
        return true;
    }

    public void Recargar()
    {
        if (recargando) return;
        if (balasActuales >= capacidadCargador) return;
        if (municionReserva <= 0) return;

        recargando = true;
        tiempoRestanteRecarga = tiempoRecarga;

        if (corrutinaSonido != null) StopCoroutine(corrutinaSonido);
        corrutinaSonido = StartCoroutine(ReproducirSonidosRecarga());
    }

    private IEnumerator ReproducirSonidosRecarga()
    {
        if (sonidosRecarga == null || sonidosRecarga.Length == 0) yield break;

        foreach (AudioClip clip in sonidosRecarga)
        {
            if (clip == null) continue;

            audioSource.PlayOneShot(clip);
            yield return new WaitForSeconds(clip.length);
        }
    }

    private void FinalizarRecarga()
    {
        int balasNecesarias = capacidadCargador - balasActuales;

        int balasRecargar = Mathf.Min(
            balasNecesarias,
            municionReserva
        );

        balasActuales += balasRecargar;
        municionReserva -= balasRecargar;

        recargando = false;
    }

    private float DuracionSonidos()
    {
        float total = 0f;
        if (sonidosRecarga == null) return total;
        foreach (AudioClip clip in sonidosRecarga)
        {
            if (clip != null) total += clip.length;
        }
        return total;
    }
}