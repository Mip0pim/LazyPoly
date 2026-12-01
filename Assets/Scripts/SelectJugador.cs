using UnityEngine;
using UnityEngine.UI;

// Panel de seleccion de un jugador (Jug1..Jug4).
// Botones normales: jug11 Switch, jug21 Teclado, jug31 PS3, jug41 Wii.
// Botones resaltados: jug12, jug22, jug32, jug42 (mismo mando, elegido).
// Los sprites salen del CatalogoMandos segun el tablero elegido en la Tienda.
// El elegido se ve mas grande, los demas oscurecidos, y los mandos que ya
// tiene otro jugador quedan bloqueados.
public class SelectJugador : MonoBehaviour
{
    public Button jug11;
    public Button jug21;
    public Button jug31;
    public Button jug41;

    public Button jug12;
    public Button jug22;
    public Button jug32;
    public Button jug42;

    [Header("Mandos por tablero")]
    [Tooltip("Vacio = se carga solo de Assets/Resources/CatalogoMandos")]
    [SerializeField] private CatalogoMandos catalogo;
    [Tooltip("0 = Jugador 1 ... 3 = Jugador 4. Con -1 se saca del nombre del objeto (Jug1..Jug4)")]
    [SerializeField] private int numeroJugador = -1;

    [Header("Resaltado")]
    [SerializeField] private float escalaResaltado = 1.15f;
    [SerializeField] private Color colorApagado = new Color(0.4f, 0.4f, 0.4f, 1f);
    [SerializeField] private Color colorBloqueado = new Color(0.15f, 0.15f, 0.15f, 0.5f);

    public int select = -1;

    // que mando es cada boton (en el orden jug11, jug21, jug31, jug41)
    private static readonly int[] mandoDeBoton =
    {
        CatalogoMandos.SWITCH, CatalogoMandos.TECLADO, CatalogoMandos.PS3, CatalogoMandos.WII
    };

    private Button[] normales;
    private Button[] resaltados;

    private void Awake()
    {
        normales = new[] { jug11, jug21, jug31, jug41 };
        resaltados = new[] { jug12, jug22, jug32, jug42 };

        if (catalogo == null) catalogo = CatalogoMandos.Instancia;

        if (numeroJugador < 0)
        {
            // "Jug3" -> 2
            string digitos = System.Text.RegularExpressions.Regex.Match(gameObject.name, @"\d+").Value;
            numeroJugador = int.TryParse(digitos, out int n) ? n - 1 : 0;
        }

        foreach (Button b in resaltados)
        {
            if (b != null) b.transform.localScale *= escalaResaltado;
        }

        SeleccionMandos.Cambio += Refrescar;
    }

    private void OnDestroy()
    {
        SeleccionMandos.Cambio -= Refrescar;
    }

    private void Start()
    {
        PonerSpritesDelTablero();
        selectJug(1); // empieza sin nada elegido
    }

    private void PonerSpritesDelTablero()
    {
        if (catalogo == null) return;

        int tablero = CatalogoMandos.TableroActual;
        for (int i = 0; i < normales.Length; i++)
        {
            Sprite s = catalogo.GetMando(tablero, mandoDeBoton[i]);
            if (s == null) continue;
            PonerSprite(normales[i], s);
            PonerSprite(resaltados[i], s);
        }
    }

    private static void PonerSprite(Button b, Sprite s)
    {
        if (b == null) return;
        Image img = b.GetComponent<Image>();
        if (img != null) img.sprite = s;
    }

    // Llamado por los botones: 1-4 quitan la seleccion, 5-8 eligen
    // el mando de jug11, jug21, jug31 o jug41 respectivamente.
    public void selectJug(int n)
    {
        int boton = (n >= 5 && n <= 8) ? n - 5 : -1;
        int mando = boton >= 0 ? mandoDeBoton[boton] : -1;

        // otro jugador ya lo tiene: no se puede elegir
        if (SeleccionMandos.CogidoPorOtro(mando, numeroJugador)) return;

        select = n;
        SeleccionMandos.Elegir(numeroJugador, mando); // esto llama a Refrescar en los 4 paneles
    }

    private void Refrescar()
    {
        int miMando = SeleccionMandos.Get(numeroJugador);

        for (int i = 0; i < normales.Length; i++)
        {
            int mando = mandoDeBoton[i];
            bool esEste = mando == miMando;
            bool bloqueado = SeleccionMandos.CogidoPorOtro(mando, numeroJugador);

            if (normales[i] != null)
            {
                normales[i].gameObject.SetActive(!esEste);
                normales[i].interactable = !bloqueado;
                Image img = normales[i].GetComponent<Image>();
                if (img != null)
                {
                    if (bloqueado) img.color = colorBloqueado;
                    else img.color = miMando < 0 ? Color.white : colorApagado;
                }
            }
            if (resaltados[i] != null) resaltados[i].gameObject.SetActive(esEste);
        }
    }
}
