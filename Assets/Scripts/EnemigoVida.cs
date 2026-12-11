using UnityEngine;

public class EnemigoVida : MonoBehaviour
{
    public int vidaMaxima = 100;
    public float tiempoDesaparecer = 4f; // Segundos antes de destruir el cuerpo

    private int vidaActual;
    private bool muerto = false;
    private Animator animator;

    void Awake()
    {
        vidaActual = vidaMaxima;
        animator = GetComponent<Animator>();
    }

    public bool EstaMuerto()
    {
        return muerto;
    }

    // Llámalo desde el script de tu bala cuando impacte
    public void RecibirDanio(int cantidad)
    {
        if (muerto) return;

        vidaActual -= cantidad;

        if (vidaActual <= 0)
        {
            Morir();
        }
    }

    private void Morir()
    {
        muerto = true;
        vidaActual = 0;

        if (animator != null)
        {
            animator.SetTrigger("Die");
        }

        EnemigoIA ia = GetComponent<EnemigoIA>();
        if (ia != null) ia.enabled = false;

        // Sacar el cadáver de la capa Enemigo para que no bloquee puntos de aparición
        int capaIgnorar = LayerMask.NameToLayer("Ignore Raycast");
        foreach (Transform hijo in GetComponentsInChildren<Transform>(true))
        {
            hijo.gameObject.layer = capaIgnorar;
        }

        Rigidbody rb = GetComponent<Rigidbody>();
        if (rb != null)
        {
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
            rb.isKinematic = true;
        }

        Destroy(gameObject, tiempoDesaparecer);
    }
}