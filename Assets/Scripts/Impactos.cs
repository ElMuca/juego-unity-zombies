
using UnityEngine;

public class Impactos : MonoBehaviour
{
    public GameObject agujeroPrefab;
    public int cantidad = 30;

    private GameObject[] agujeros;
    private int indiceActual = 0;

    void Awake()
    {
        agujeros = new GameObject[cantidad];

        for (int i = 0; i < cantidad; i++)
        {
            agujeros[i] = Instantiate(agujeroPrefab);
            agujeros[i].SetActive(false);
        }
    }

    public void CrearImpacto(Vector3 punto, Vector3 normal)
    {
        GameObject agujero = agujeros[indiceActual];

        agujero.transform.position = punto + normal * 0.002f;
        agujero.transform.rotation = Quaternion.LookRotation(normal);

        agujero.SetActive(true);

        indiceActual++;

        if (indiceActual >= cantidad)
        {
            indiceActual = 0;
        }
    }
}
