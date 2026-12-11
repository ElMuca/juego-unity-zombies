using UnityEngine;

public class SpawnerCajas : MonoBehaviour
{
    public GameObject prefabCaja;
    public int cantidadCajas = 5;
    public float radio = 30f;

    void Start()
    {
        for (int i = 0; i < cantidadCajas; i++)
        {
            Vector2 circulo = Random.insideUnitCircle * radio;
            Vector3 posicion = transform.position + new Vector3(circulo.x, 0f, circulo.y);

            // Buscar el suelo bajo ese punto
            if (Physics.Raycast(posicion + Vector3.up * 5f, Vector3.down, out RaycastHit hit, 20f))
            {
                Instantiate(prefabCaja, hit.point + Vector3.up * 0.3f, Quaternion.identity);
            }
        }
    }
}