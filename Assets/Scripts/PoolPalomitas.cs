
using UnityEngine;

public class PoolPalomitas : MonoBehaviour
{
    public GameObject prefabPalomita;
    public int cantidadPalomitas = 30;

    private GameObject[] palomitas;
    private int indiceActual = 0;

    void Awake()
    {
        palomitas = new GameObject[cantidadPalomitas];

        for (int i = 0; i < cantidadPalomitas; i++)
        {
            palomitas[i] = Instantiate(prefabPalomita);
            palomitas[i].SetActive(false);
        }
    }

    public void DispararPalomita(Vector3 posicion, Vector3 direccion)
    {
        GameObject palomita = palomitas[indiceActual];

        palomita.transform.position = posicion;
        palomita.transform.rotation = Quaternion.LookRotation(direccion);

        palomita.SetActive(true);

        palomita.GetComponent<ProyectilPalomita>().Lanzar(direccion);

        indiceActual++;

        if (indiceActual >= cantidadPalomitas)
        {
            indiceActual = 0;
        }
    }
}
