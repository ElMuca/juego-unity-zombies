
using UnityEngine;

public class DisparoRifle : MonoBehaviour
{
    public Transform firePoint;
    public Camera camara;
    public float cooldown = 0.5f;

    public Municion municion;
    public PoolPalomitas poolPalomitas;

    public AudioSource audioSource;
    public AudioClip sonidoDisparo;

    public Recoil recoil;

    private float siguienteDisparo = 0f;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.R))
        {
            municion.Recargar();
        }

        if (Input.GetMouseButton(0) &&
            Time.time >= siguienteDisparo)
        {
            Disparar();
            siguienteDisparo = Time.time + cooldown;
        }
    }

    void Disparar()
    {
        if (!municion.ConsumirBala())
        {
            return;
        }

        poolPalomitas.DispararPalomita(
            firePoint.position,
            camara.transform.forward
        );

        if (audioSource != null && sonidoDisparo != null)
        {
            audioSource.PlayOneShot(sonidoDisparo);
        }

        if (recoil != null)
        {
            recoil.AplicarRecoil();
        }
    }
}
