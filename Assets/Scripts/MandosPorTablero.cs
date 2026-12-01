using UnityEngine;
using UnityEngine.SceneManagement;

// Pone a cada jugador de la partida el mando que eligio en SeleccionJugador,
// con el estilo del tablero elegido en la Tienda.
// Funciona solo: cada vez que se carga una escena con jugadores (APlayer) se aplica.
// No hace falta poner este script en ningun objeto (si ya esta puesto, no molesta).
public class MandosPorTablero : MonoBehaviour
{
    // Mando de cada jugador si no eligio nada (por playerId).
    // Son los que tenian en la escena: J1 Switch, J2 Teclado, J3 Wii, J4 PS3.
    private static readonly int[] mandoPorDefecto =
    {
        CatalogoMandos.SWITCH,
        CatalogoMandos.TECLADO,
        CatalogoMandos.WII,
        CatalogoMandos.PS3
    };

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void Iniciar()
    {
        SceneManager.sceneLoaded += (escena, modo) => Aplicar();
        Aplicar(); // la escena con la que se dio a Play
    }

    public static void Aplicar()
    {
        APlayer[] jugadores = FindObjectsByType<APlayer>(FindObjectsSortMode.None);
        if (jugadores.Length == 0) return;

        CatalogoMandos catalogo = CatalogoMandos.Instancia;
        if (catalogo == null) return;

        int tablero = CatalogoMandos.TableroActual;

        foreach (APlayer p in jugadores)
        {
            int mando = SeleccionMandos.Get(p.playerId);
            if (mando < 0 && p.playerId >= 0 && p.playerId < mandoPorDefecto.Length)
                mando = mandoPorDefecto[p.playerId];

            Sprite s = catalogo.GetMando(tablero, mando);
            SpriteRenderer sr = p.GetComponent<SpriteRenderer>();
            if (s != null && sr != null) sr.sprite = s;
        }
    }
}
