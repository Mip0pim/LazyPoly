using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class Botones : MonoBehaviour
{
    public GameObject panelPausa;


    public ManagerTurnos manager;

    [Header("Tienda: resaltado del tablero elegido")]
    [SerializeField] private float escalaTableroElegido = 1.15f;
    [SerializeField] private Color colorTableroNoElegido = new Color(0.5f, 0.5f, 0.5f, 1f);

    private static int tableroElegido = 0; // 0 = predefinido (ningun boton resaltado)
    private readonly Dictionary<Button, Vector3> escalaOriginal = new Dictionary<Button, Vector3>();

    private void Start()
    {
        ResaltarTableroElegido();
    }

    public void Update()
    {
        //si pulsa ESC se pausa el juego
        if (panelPausa != null && Input.GetKeyDown(KeyCode.Escape))
        {
            if (manager.parado)
            {
                cerrarPanel();
            }
            else
            {
                panelPausa.SetActive(true);
                manager.parado = true;
                Time.timeScale = 0f;
            }
        }
    }

    public void cerrarPanel()
    {
        panelPausa.SetActive(false);
        manager.parado = false;
        Time.timeScale = 1f;
    }

    public void cambiarEscena(int i)
    {
        if(manager != null) cerrarPanel();
        SceneManager.LoadScene(i);
    }

    // Botones de la Tienda. Pulsar el tablero ya elegido lo quita y vuelve al predefinido.
    public void ElegirTablero(int indice)
    {
        tableroElegido = (tableroElegido == indice) ? 0 : indice;
        TableroManager.Elegir(tableroElegido);
        Debug.Log("Tablero elegido: " + tableroElegido);

        // quita el foco para que el boton no se quede con el color de "seleccionado"
        if (EventSystem.current != null) EventSystem.current.SetSelectedGameObject(null);

        ResaltarTableroElegido();
    }

    private void ResaltarTableroElegido()
    {
        tableroElegido = TableroManager.IndiceActual;

        foreach (Button b in FindObjectsByType<Button>(FindObjectsSortMode.None))
        {
            int indiceBoton = IndiceTableroDelBoton(b);
            if (indiceBoton < 0) continue;

            if (!escalaOriginal.ContainsKey(b)) escalaOriginal[b] = b.transform.localScale;

            bool hayElegido = tableroElegido > 0;
            bool esEste = indiceBoton == tableroElegido;

            b.transform.localScale = escalaOriginal[b] * (esEste ? escalaTableroElegido : 1f);

            Image img = b.GetComponent<Image>();
            if (img != null) img.color = (!hayElegido || esEste) ? Color.white : colorTableroNoElegido;
        }
    }

    // Devuelve el indice de tablero que elige el boton (por su nombre), o -1 si no es un boton de tablero
    private static int IndiceTableroDelBoton(Button b)
    {
        bool llamaElegir = false;
        for (int i = 0; i < b.onClick.GetPersistentEventCount(); i++)
        {
            if (b.onClick.GetPersistentMethodName(i) == nameof(ElegirTablero)) llamaElegir = true;
        }
        if (!llamaElegir) return -1;

        switch (b.name)
        {
            case "Minecraft": return 1;
            case "The Last Of Us": return 2;
            case "Tetris": return 3;
            default: return -1;
        }
    }
}
