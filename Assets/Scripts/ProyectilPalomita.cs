
using UnityEngine;

public class ProyectilPalomita : MonoBehaviour
{
    public float velocidad = 30f;
    public float tiempoVida = 3f;
    public int danio = 25; // Daño que hace al enemigo

    public Vector3 velocidadRotacion = new Vector3(360f, 720f, 360f);

    public Impactos impactos;

    private Rigidbody rb;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    void Update()
    {
        transform.Rotate(
            velocidadRotacion * Time.deltaTime,
            Space.Self
        );
    }

    public void Lanzar(Vector3 direccion)
    {
        gameObject.SetActive(true);

        rb.linearVelocity = direccion.normalized * velocidad;
        rb.angularVelocity = Vector3.zero;

        CancelInvoke();
        Invoke(nameof(Desactivar), tiempoVida);
    }

    void OnCollisionEnter(Collision collision)
    {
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
        gameObject.SetActive(false);
    }
}
