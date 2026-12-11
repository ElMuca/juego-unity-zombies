using UnityEngine;

public class EnemigoVida : MonoBehaviour
{
    public int vidaMaxima = 100;
    public float tiempoDesaparecer = 4f;

    private int vidaActual;
    private bool muerto;
    private Animator animator;
    private EnemigoIA ia;
    private Rigidbody rb;
    private bool cinematicoInicial;
    private Transform[] partes;
    private int[] capasIniciales;

    void Awake()
    {
        vidaActual = vidaMaxima;
        animator = GetComponent<Animator>();
        ia = GetComponent<EnemigoIA>();
        rb = GetComponent<Rigidbody>();
        if (rb != null) cinematicoInicial = rb.isKinematic;
        partes = GetComponentsInChildren<Transform>(true);
        capasIniciales = new int[partes.Length];
        for (int i = 0; i < partes.Length; i++)
            capasIniciales[i] = partes[i].gameObject.layer;
    }

    public bool EstaMuerto() => muerto;

    public void Restablecer()
    {
        CancelInvoke();
        vidaActual = vidaMaxima;
        muerto = false;
        for (int i = 0; i < partes.Length; i++)
            partes[i].gameObject.layer = capasIniciales[i];
        if (animator != null)
        {
            animator.Rebind();
            animator.Update(0f);
        }
        if (rb != null)
        {
            rb.isKinematic = cinematicoInicial;
            rb.position = transform.position;
            rb.rotation = transform.rotation;
            if (!rb.isKinematic)
            {
                rb.linearVelocity = Vector3.zero;
                rb.angularVelocity = Vector3.zero;
            }
        }
        if (ia != null)
        {
            ia.Restablecer();
            ia.enabled = true;
        }
    }

    public void RecibirDanio(int cantidad)
    {
        if (muerto) return;
        vidaActual -= cantidad;
        if (vidaActual <= 0) Morir();
    }

    private void Morir()
    {
        muerto = true;
        vidaActual = 0;
        if (animator != null) animator.SetTrigger("Die");
        if (ia != null) ia.enabled = false;
        int capaIgnorar = LayerMask.NameToLayer("Ignore Raycast");
        foreach (Transform parte in partes) parte.gameObject.layer = capaIgnorar;
        if (rb != null)
        {
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
            rb.isKinematic = true;
        }
        // Conserva la animación y el sonido de muerte antes de liberar el objeto.
        Invoke(nameof(DevolverAlPool), tiempoDesaparecer);
    }

    public void DevolverAlPool()
    {
        CancelInvoke();
        gameObject.SetActive(false);
    }
}
