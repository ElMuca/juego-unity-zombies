using UnityEngine;
using UnityEngine.SceneManagement;

public class PantallaMuerte : MonoBehaviour
{
    [SerializeField] private VidaJugador jugador;
    private static bool visible = false;
    private static Texture2D fondo;
    public static bool Visible => visible;

    public static void Mostrar()
    {
        visible = true;
    }

    void Awake()
    {
        // Reiniciar al empezar la escena (evita que quede visible al volver a dar Play)
        visible = false;

        fondo = new Texture2D(1, 1);
        fondo.SetPixel(0, 0, new Color(0f, 0f, 0f, 0.75f));
        fondo.Apply();
    }

    void OnDestroy()
    {
        visible = false;
        if (fondo != null) Destroy(fondo);
    }

    void OnGUI()
    {
        if (!visible) return;

        GUI.DrawTexture(new Rect(0, 0, Screen.width, Screen.height), fondo);

        GUIStyle estiloTitulo = new GUIStyle(GUI.skin.label)
        {
            fontSize = 60,
            alignment = TextAnchor.MiddleCenter,
            fontStyle = FontStyle.Bold
        };
        estiloTitulo.normal.textColor = Color.red;
        GUI.Label(new Rect(0, Screen.height / 2 - 120, Screen.width, 100), "HAS MUERTO", estiloTitulo);

        GUIStyle estiloResumen = new GUIStyle(GUI.skin.label)
        {
            fontSize = 24,
            alignment = TextAnchor.MiddleCenter
        };
        estiloResumen.normal.textColor = Color.white;
        GUI.Label(new Rect(0, Screen.height / 2 - 40, Screen.width, 35),
            "Tiempo de supervivencia: " + jugador.TiempoSupervivencia, estiloResumen);

        Rect botonRect = new Rect(Screen.width / 2 - 100, Screen.height / 2, 200, 50);
        if (GUI.Button(botonRect, "Reintentar"))
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }
    }
}
