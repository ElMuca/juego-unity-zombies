
using UnityEngine;

public class ProyectilMostaza : MonoBehaviour
{
    public float velocidad = 30f;
    public float tiempoVida = 3f;
    public float velocidadRotacion = 720f;
    public int danio = 10; // Daño que hace al enemigo

    public Impactos impactos;

    private Rigidbody rb;
    private Vector3 direccion;
    private bool lanzado = false;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    void FixedUpdate()
    {
        if (!lanzado) return;

        // Mantener velocidad del proyectil
        rb.linearVelocity = direccion * velocidad;

        // Girar hacia adelante
        rb.MoveRotation(
            rb.rotation *
            Quaternion.Euler(velocidadRotacion * Time.fixedDeltaTime, 0f, 0f)
        );
    }

    public void Lanzar(Vector3 direccionDisparo)
    {
        gameObject.SetActive(true);

        direccion = direccionDisparo.normalized;
        lanzado = true;

        rb.linearVelocity = direccion * velocidad;
        rb.angularVelocity = Vector3.zero;

        CancelInvoke();
        Invoke(nameof(Desactivar), tiempoVida);
    }

    void OnCollisionEnter(Collision collision)
    {
        if (!lanzado) return;

        lanzado = false;

        ContactPoint contacto = collision.GetContact(0);

        if (impactos != null)
        {
            impactos.CrearImpacto(
                contacto.point,
                contacto.normal
            );
        }

        // Si el objeto golpeado es un enemigo, le quita vida
        EnemigoVida enemigo = collision.collider.GetComponentInParent<EnemigoVida>();
        if (enemigo != null)
        {
            enemigo.RecibirDanio(danio);
        }

        Desactivar();
    }

    void Desactivar()
    {
        CancelInvoke();
        lanzado = false;
        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;

        gameObject.SetActive(false);
    }
}
