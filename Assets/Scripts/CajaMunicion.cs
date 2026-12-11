using UnityEngine;

public class CajaMunicion : MonoBehaviour
{
    public int cantidadMunicion = 30;

    void OnTriggerEnter(Collider other)
    {
        Debug.Log("Caja tocó: " + other.name + " (tag: " + other.tag + ")");

        // Buscar el jugador subiendo por la jerarquía del objeto que tocó
        Transform raiz = other.transform.root;
        if (!raiz.CompareTag("Player")) return;

        // Buscar todas las armas con el script Municion dentro del jugador
        Municion[] armas = raiz.GetComponentsInChildren<Municion>(true);
        Debug.Log("Armas encontradas: " + armas.Length);

        foreach (Municion arma in armas)
        {
            arma.municionReserva += cantidadMunicion;
        }

        Destroy(gameObject);
    }
}