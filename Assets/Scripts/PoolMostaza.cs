
using UnityEngine;

public class PoolMostaza : MonoBehaviour
{
    public GameObject prefabMostaza;
    public int cantidadMostaza = 30;

    private GameObject[] mostazas;
    private int indiceActual = 0;

    void Awake()
    {
        mostazas = new GameObject[cantidadMostaza];

        for (int i = 0; i < cantidadMostaza; i++)
        {
            mostazas[i] = Instantiate(prefabMostaza);
            mostazas[i].SetActive(false);
        }
    }

    public void DispararMostaza(Vector3 posicion, Vector3 direccion)
    {
        GameObject mostaza = mostazas[indiceActual];

        mostaza.transform.position = posicion;
        mostaza.transform.rotation = Quaternion.identity;

        mostaza.SetActive(true);

        mostaza.GetComponent<ProyectilMostaza>().Lanzar(direccion);

        indiceActual++;

        if (indiceActual >= cantidadMostaza)
        {
            indiceActual = 0;
        }
    }
}
