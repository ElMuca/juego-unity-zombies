using UnityEngine;
using System.Collections;

public class EnemigoIA : MonoBehaviour
{
    [Header("Detección y movimiento")]
    public float rangoDeteccion = 20f;
    public float velocidadCaminar = 1.5f;
    public float velocidadGiro = 8f;

    [Header("Ataque")]
    public float rangoAtaque = 1.8f;
    public int danio = 10;
    public float cooldownAtaque = 2f;
    public float retardoDanio = 0.6f; // Momento del golpe dentro de la animación

    private Transform jugador;
    private Animator animator;
    private EnemigoVida vida;
    private Rigidbody rb;
    private float tiempoSiguienteAtaque = 0f;
    private bool atacando = false;

    void Awake()
    {
        animator = GetComponent<Animator>();
        vida = GetComponent<EnemigoVida>();
        rb = GetComponent<Rigidbody>();
        animator.applyRootMotion = false;
    }

    public void Restablecer()
    {
        StopAllCoroutines();
        atacando = false;
        tiempoSiguienteAtaque = 0f;
        GameObject obj = GameObject.FindGameObjectWithTag("Player");
        jugador = obj != null ? obj.transform : null;
        SetVelocidad(0f);
    }

    void OnEnable()
    {
        Restablecer();
    }

    void OnDisable()
    {
        StopAllCoroutines();
        atacando = false;
    }

    void Update()
    {
        if (jugador == null || vida.EstaMuerto())
        {
            Quedarse();
            return;
        }

        Vector3 direccion = jugador.position - transform.position;
        direccion.y = 0f;
        float distancia = direccion.magnitude;

        if (distancia > rangoDeteccion)
        {
            Quedarse();
            return;
        }

        // Girar hacia el jugador
        if (direccion.sqrMagnitude > 0.001f)
        {
            Quaternion rotObjetivo = Quaternion.LookRotation(direccion);
            transform.rotation = Quaternion.Slerp(transform.rotation, rotObjetivo, Time.deltaTime * velocidadGiro);
        }

        if (distancia > rangoAtaque)
        {
            // Perseguir caminando
            Vector3 velocidad = direccion.normalized * velocidadCaminar;
            rb.linearVelocity = new Vector3(velocidad.x, rb.linearVelocity.y, velocidad.z);
            SetVelocidad(velocidadCaminar);
        }
        else
        {
            // Cerca: atacar
            Quedarse();
            IntentarAtacar();
        }
    }

    private void Quedarse()
    {
        // Conserva la velocidad vertical para que la gravedad siga actuando
        if (rb != null)
        {
            rb.linearVelocity = new Vector3(0f, rb.linearVelocity.y, 0f);
        }
        SetVelocidad(0f);
    }

    private void SetVelocidad(float velocidad)
    {
        if (animator != null)
        {
            animator.SetFloat("Speed", velocidad);
        }
    }

    private void IntentarAtacar()
    {
        if (atacando || Time.time < tiempoSiguienteAtaque) return;

        atacando = true;
        tiempoSiguienteAtaque = Time.time + cooldownAtaque;

        if (animator != null)
        {
            animator.SetTrigger("Attack");
        }

        StartCoroutine(DanioConRetardo());
    }

    private IEnumerator DanioConRetardo()
    {
        yield return new WaitForSeconds(retardoDanio);

        // Comprobar que el jugador sigue cerca al momento del golpe
        if (jugador != null && !vida.EstaMuerto())
        {
            float distancia = Vector3.Distance(transform.position, jugador.position);
            if (distancia <= rangoAtaque + 0.5f)
            {
                jugador.SendMessage("RecibirDanio", danio, SendMessageOptions.DontRequireReceiver);
            }
        }

        yield return new WaitForSeconds(cooldownAtaque);
        atacando = false;
    }
}
