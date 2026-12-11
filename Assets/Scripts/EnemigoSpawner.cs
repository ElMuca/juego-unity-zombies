using UnityEngine;

public class EnemigoSpawner : MonoBehaviour
{
    public const int CantidadEnemigos = 30;

    [Header("Pool de 30 esqueletos")]
    public GameObject prefabEnemigo;
    public Transform jugador;
    public float intervaloReintento = 1f;

    [Header("Zona de aparición")]
    public float radioSpawn = 30f;
    public float distanciaMinimaJugador = 15f;
    public float radioComprobacion = 0.6f;
    public float alturaMinima = -5f;

    [Header("Capas")]
    public LayerMask capaSuelo;
    public LayerMask capaOcupada;

    private readonly EnemigoVida[] enemigos = new EnemigoVida[CantidadEnemigos];
    private float siguienteReintento;

    void Start()
    {
        if (jugador == null)
        {
            GameObject obj = GameObject.FindGameObjectWithTag("Player");
            if (obj != null) jugador = obj.transform;
        }

        // Esta es la única creación de esqueletos durante la partida.
        for (int i = 0; i < enemigos.Length; i++)
        {
            GameObject nuevo = Instantiate(prefabEnemigo, transform.position, Quaternion.identity);
            nuevo.SetActive(false);
            enemigos[i] = nuevo.GetComponent<EnemigoVida>();
        }
        ReaparecerDisponibles();
    }

    void Update()
    {
        if (Time.timeScale == 0f || PantallaMuerte.Visible) return;
        foreach (EnemigoVida enemigo in enemigos)
        {
            if (enemigo.gameObject.activeSelf && enemigo.transform.position.y < alturaMinima)
                enemigo.DevolverAlPool();
        }
        if (Time.time < siguienteReintento) return;
        ReaparecerDisponibles();
    }

    private void ReaparecerDisponibles()
    {
        siguienteReintento = Time.time + intervaloReintento;
        if (jugador == null) return;
        Physics.SyncTransforms();
        foreach (EnemigoVida enemigo in enemigos)
        {
            if (enemigo.gameObject.activeSelf) continue;
            if (!BuscarPuntoValido(out Vector3 punto)) continue;
            enemigo.transform.SetPositionAndRotation(punto, Quaternion.identity);
            enemigo.gameObject.SetActive(true);
            enemigo.Restablecer();
            Physics.SyncTransforms();
        }
    }

    private bool BuscarPuntoValido(out Vector3 punto)
    {
        for (int intento = 0; intento < 30; intento++)
        {
            Vector2 circulo = Random.insideUnitCircle * radioSpawn;
            Vector3 posicion = transform.position + new Vector3(circulo.x, 0f, circulo.y);
            if (!Physics.Raycast(posicion + Vector3.up * 5f, Vector3.down,
                out RaycastHit hit, 20f, capaSuelo, QueryTriggerInteraction.Ignore)) continue;
            if (hit.normal.y < 0.7f) continue;

            punto = hit.point + Vector3.up * 0.3f;
            Vector3 distancia = punto - jugador.position;
            distancia.y = 0f;
            if (distancia.sqrMagnitude < distanciaMinimaJugador * distanciaMinimaJugador) continue;

            // Comprueba el espacio del cuerpo sin tocar el suelo.
            if (Physics.CheckCapsule(punto + Vector3.up * 0.6f,
                punto + Vector3.up * 1.4f, radioComprobacion, capaOcupada,
                QueryTriggerInteraction.Ignore)) continue;
            return true;
        }
        // Sin posición segura, espera al siguiente intento dentro del pool.
        punto = Vector3.zero;
        return false;
    }
}
