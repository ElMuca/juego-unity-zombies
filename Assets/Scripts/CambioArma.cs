using UnityEngine;

public class CambioArma : MonoBehaviour
{
    public GameObject rifle;
    public GameObject pistola;
    public GameObject cuchillo;

    void Start()
    {
        rifle.SetActive(true);
        pistola.SetActive(false);
        cuchillo.SetActive(false);
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Alpha1))
        {
            rifle.SetActive(true);
            pistola.SetActive(false);
            cuchillo.SetActive(false);
        }

        if (Input.GetKeyDown(KeyCode.Alpha2))
        {
            rifle.SetActive(false);
            pistola.SetActive(true);
            cuchillo.SetActive(false);
        }

        if (Input.GetKeyDown(KeyCode.Alpha3))
        {
            rifle.SetActive(false);
            pistola.SetActive(false);
            cuchillo.SetActive(true);
        }
    }
}