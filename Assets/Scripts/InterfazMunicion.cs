using UnityEngine;
using TMPro;

public class InterfazMunicion : MonoBehaviour
{
    [SerializeField] private Municion[] armas;
    [SerializeField] private TextMeshProUGUI texto;

    void Update()
    {
        Municion armaEquipada = ObtenerArmaEquipada();

        if (armaEquipada == null)
        {
            texto.text = "--";
        }
        else if (armaEquipada.recargando)
        {
            texto.text = "Recargando...";
        }
        else
        {
            texto.text = armaEquipada.balasActuales + " / " + armaEquipada.municionReserva;
        }
    }

    private Municion ObtenerArmaEquipada()
    {
        foreach (Municion arma in armas)
        {
            if (arma != null && arma.gameObject.activeInHierarchy)
            {
                return arma;
            }
        }
        return null;
    }
}