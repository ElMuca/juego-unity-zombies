
using UnityEngine;

public class Recoil : MonoBehaviour
{
    public float retroceso = 0.15f;
    public float elevacion = 5f;
    public float velocidadRecuperacion = 10f;

    private Vector3 posicionInicial;
    private Quaternion rotacionInicial;

    private Vector3 posicionObjetivo;
    private Quaternion rotacionObjetivo;

    void Awake()
    {
        posicionInicial = transform.localPosition;
        rotacionInicial = transform.localRotation;

        posicionObjetivo = posicionInicial;
        rotacionObjetivo = rotacionInicial;
    }

    void Update()
    {
        posicionObjetivo = Vector3.Lerp(
            posicionObjetivo,
            posicionInicial,
            velocidadRecuperacion * Time.deltaTime
        );

        rotacionObjetivo = Quaternion.Slerp(
            rotacionObjetivo,
            rotacionInicial,
            velocidadRecuperacion * Time.deltaTime
        );

        transform.localPosition = Vector3.Lerp(
            transform.localPosition,
            posicionObjetivo,
            velocidadRecuperacion * Time.deltaTime
        );

        transform.localRotation = Quaternion.Slerp(
            transform.localRotation,
            rotacionObjetivo,
            velocidadRecuperacion * Time.deltaTime
        );
    }

    public void AplicarRecoil()
    {
        posicionObjetivo = posicionInicial - Vector3.forward * retroceso;

        rotacionObjetivo = posicionInicial == Vector3.zero
            ? Quaternion.Euler(-elevacion, 0f, 0f) * rotacionInicial
            : Quaternion.Euler(-elevacion, 0f, 0f) * rotacionInicial;
    }
}
