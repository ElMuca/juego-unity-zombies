using UnityEngine;
using System.Collections.Generic;

public class EnemigoSpawner : MonoBehaviour
{
    [Header("Prefab y cantidad")]
    public GameObject prefabEnemigo;
    public int maximoEnemigosVivos = 10;
    public float intervaloSpawn = 3f;

    [Header("Zona de aparición")]
    public float radioSpawn = 30f;
    public float distanciaMinimaJugador = 15f;
    public float radioComprobacion = 0.6f;

    [Header("Limpieza de enemigos atascados")]
    public float tiempoMaximoVida = 40f;   // Segundos antes de quitar un enemigo que no ha muerto
    public float alturaMinima = -5f;       // Si cae por debajo de esto, se elimina

    [Header("Capas")]
    public LayerMask capaSuelo;
    public LayerMask capaOcupada;

    private Dictionary<GameObject, float> enemigos = new Dictionary<GameObject, float>();
    private float tiempoSiguienteSpawn = 0f;

    void Update()
    {
        LimpiarEnemigos();

        if (ContarVivos() < maximoEnemigosVivos && Time.time >= tiempoSiguienteSpawn)
        {
            Spawnear();
            tiempoSiguienteSpawn = Time.time + intervaloSpawn;
        }
    }

    private int ContarVivos()
    {
        int vivos = 0;
        foreach (var par in enemigos)
        {
            if (par.Key == null) continue;
            EnemigoVida vida = par.Key.GetComponent<EnemigoVida>();
            if (vida != null && !vida.EstaMuerto()) vivos++;
        }
        return vivos;
    }

    private void LimpiarEnemigos()
    {
        List<GameObject> claves = new List<GameObject>(enemigos.Keys);

        foreach (GameObject e in claves)
        {
            if (e == null)
            {
                enemigos.Remove(e);
                continue;
            }

            bool caido = e.transform.position.y < alturaMinima;
            bool viejo = Time.time - enemigos[e] > tiempoMaximoVida;

            if (caido || viejo)
            {
                enemigos.Remove(e);
                Destroy(e);
            }
        }
    }

    private void Spawnear()
    {
        if (prefabEnemigo == null) return;

        GameObject jugador = GameObject.FindGameObjectWithTag("Player");
        Vector3 puntoElegido = Vector3.zero;
        bool encontrado = false;

        for (int intento = 0; intento < 15 && !encontrado; intento++)
        {
            Vector2 circulo = Random.insideUnitCircle * radioSpawn;
            Vector3 posicion = transform.position + new Vector3(circulo.x, 0f, circulo.y);

            if (!Physics.Raycast(posicion + Vector3.up * 5f, Vector3.down, out RaycastHit hit, 20f, capaSuelo))
                continue;

            Vector3 punto = hit.point + Vector3.up * 0.3f;

            if (jugador != null && Vector3.Distance(punto, jugador.transform.position) < distanciaMinimaJugador)
                continue;

            if (Physics.CheckSphere(punto + Vector3.up, radioComprobacion, capaOcupada))
                continue;

            puntoElegido = punto;
            encontrado = true;
        }

        if (!encontrado)
        {
            puntoElegido = transform.position + Vector3.up * 0.3f;
        }

        GameObject nuevo = Instantiate(prefabEnemigo, puntoElegido, Quaternion.identity);
        enemigos.Add(nuevo, Time.time);
    }
}