using UnityEngine;

// Guarda que tablero se ha elegido en la Tienda.
// 0 Predefinido, 1 Minecraft, 2 The Last of Us, 3 Tetris (orden de 'diseños' en GestorTablero).
// El valor es estatico: no se pierde al cambiar de escena aunque este objeto no exista
// (por ejemplo si se da a Play directamente en la escena Tienda o LazyPoly).
public class TableroManager : MonoBehaviour
{
    public static TableroManager Instance { get; private set; }

    private static int indice = 0; // por defecto el tablero predefinido

    public static int IndiceActual => indice;
    public int Indice => indice;

    private void Awake()
    {
        if (Instance != null && Instance != this) return;
        Instance = this;
    }

    public static void Elegir(int nuevoIndice)
    {
        indice = nuevoIndice;
    }

    public void CambiarIndice(int nuevoIndice)
    {
        Elegir(nuevoIndice);
    }
}
