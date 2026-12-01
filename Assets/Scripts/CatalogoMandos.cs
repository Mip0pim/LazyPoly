using UnityEngine;

// Lista de mandos de cada tablero. El asset esta en Assets/Resources/CatalogoMandos
// y se carga solo: no hace falta arrastrarlo en el Inspector.

[System.Serializable]
public class SetDeMandos
{
    public string nombre = "Predefinido";
    [Tooltip("Orden: 0 PS3, 1 Switch, 2 Wii, 3 Teclado")]
    public Sprite[] mandos = new Sprite[4];
}

[CreateAssetMenu(fileName = "CatalogoMandos", menuName = "LazyPoly/Catalogo de mandos")]
public class CatalogoMandos : ScriptableObject
{
    public const int PS3 = 0, SWITCH = 1, WII = 2, TECLADO = 3;

    [Tooltip("Mismo orden que 'diseños' de GestorTablero: 0 Predefinido, 1 Minecraft, 2 The Last of Us, 3 Tetris")]
    public SetDeMandos[] sets;

    private static CatalogoMandos cargado;

    public static CatalogoMandos Instancia
    {
        get
        {
            if (cargado == null) cargado = Resources.Load<CatalogoMandos>("CatalogoMandos");
            if (cargado == null) Debug.LogError("No se encuentra Assets/Resources/CatalogoMandos.asset");
            return cargado;
        }
    }

    public static int TableroActual => TableroManager.IndiceActual;

    public Sprite GetMando(int tablero, int mando)
    {
        if (sets == null || sets.Length == 0) return null;
        if (tablero < 0 || tablero >= sets.Length) tablero = 0;

        Sprite[] mandos = sets[tablero].mandos;
        if (mando < 0 || mando >= mandos.Length) return null;
        return mandos[mando];
    }
}

// Lo que ha elegido cada jugador en SeleccionJugador.
// Es estatico, asi que sobrevive al cambio de escena.
public static class SeleccionMandos
{
    private static readonly int[] elegido = { -1, -1, -1, -1 };

    // Avisa a los 4 paneles cuando alguien elige o suelta un mando
    public static event System.Action Cambio;

    public static void Elegir(int jugador, int mando)
    {
        if (jugador < 0 || jugador >= elegido.Length) return;
        elegido[jugador] = mando;
        Cambio?.Invoke();
    }

    // -1 si el jugador no ha elegido nada
    public static int Get(int jugador)
    {
        return jugador >= 0 && jugador < elegido.Length ? elegido[jugador] : -1;
    }

    // true si otro jugador (distinto de 'jugador') ya tiene ese mando
    public static bool CogidoPorOtro(int mando, int jugador)
    {
        if (mando < 0) return false;
        for (int i = 0; i < elegido.Length; i++)
        {
            if (i != jugador && elegido[i] == mando) return true;
        }
        return false;
    }
}
