using UnityEngine;

public class VidaJugador : MonoBehaviour
{
    public int vidaMaxima = 100;

    private int vidaActual;
    private bool muerto = false;

    void Awake()
    {
        vidaActual = vidaMaxima;
    }

    void OnGUI()
    {
        // Barra de vida (se oculta al morir para que no tape la pantalla de muerte)
        if (muerto) return;
        GUI.Box(new Rect(20, 20, 200, 25), "Vida: " + vidaActual + " / " + vidaMaxima);
    }

    public void RecibirDanio(int cantidad)
    {
        if (muerto) return;

        vidaActual = Mathf.Max(vidaActual - cantidad, 0);

        if (vidaActual <= 0)
        {
            Morir();
        }
    }

    private void Morir()
    {
        muerto = true;

        // Apagar movimiento, cámara y disparo del controlador (solo hijos, no este script)
        foreach (MonoBehaviour script in GetComponentsInChildren<MonoBehaviour>())
        {
            if (script != this) script.enabled = false;
        }

        CharacterController cc = GetComponent<CharacterController>();
        if (cc != null) cc.enabled = false;

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        // Mostrar la pantalla de muerte
        PantallaMuerte.Mostrar();
    }
}