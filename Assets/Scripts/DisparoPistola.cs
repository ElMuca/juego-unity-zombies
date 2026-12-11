
using UnityEngine;

public class DisparoPistola : MonoBehaviour
{
    public Transform firePoint;
    public Camera camara;
    public float alcance = 100f;
    public float cooldown = 0.5f;

    public AudioSource audioSource;
    public AudioClip sonidoDisparo;

    public Recoil recoil;
    public Municion municion;
    public PoolMostaza poolMostaza;

    private float siguienteDisparo = 0f;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.R))
        {
            municion.Recargar();
        }

        if (Input.GetMouseButtonDown(0) &&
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

        Vector3 destino = camara.transform.position
            + camara.transform.forward * alcance;

        RaycastHit hit;

        if (Physics.Raycast(
            camara.transform.position,
            camara.transform.forward,
            out hit,
            alcance,
            ~0,
            QueryTriggerInteraction.Ignore))
        {
            destino = hit.point;
        }

        Vector3 direccion =
            (destino - firePoint.position).normalized;

        // Disparar bola de mostaza
        if (poolMostaza != null)
        {
            poolMostaza.DispararMostaza(
                firePoint.position,
                direccion
            );
        }

        // Sonido
        if (audioSource != null && sonidoDisparo != null)
        {
            audioSource.PlayOneShot(sonidoDisparo);
        }

        // Retroceso del arma
        if (recoil != null)
        {
            recoil.AplicarRecoil();
        }
    }
}
