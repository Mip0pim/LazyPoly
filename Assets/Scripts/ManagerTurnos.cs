using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using static UnityEngine.Rendering.DebugUI;

public class ManagerTurnos : MonoBehaviour
{
    [Header("Players")]
    public APlayer[] players;
    public Animator[] animators;
    [SerializeField] private int turno;
    [Header("UI")]
    public TextMeshProUGUI nombreJugador;
    public TextMeshProUGUI nivel;
    public TextMeshProUGUI infoXP;
    public Image barraXP;


    private APlayer player;
    public int bote = 0;
    private Coroutine turnoCoroutine;
    public bool parado;
    private Casilla[] tablero;
    private SpriteRenderer[] spriteRenderers;   

    private void Awake()
    {
        turno = 0;// por defecto creo que es 0 pero para estar seguros
        player = players[0];
        parado = false;
        tablero = GameObject.FindWithTag("Tablero").GetComponent<Tablero>().GetTablero();
        spriteRenderers = GameObject.FindWithTag("Tablero").GetComponent<Tablero>().GetIconos();
    }


    private void Update()
    {
        if (!parado)
        {
            if (players.Length < 1) return;// no hay players
            if (turnoCoroutine == null) turnoCoroutine = StartCoroutine(TurnoJugador(turno));
        }
        
    }


    IEnumerator TurnoJugador(int id)
    {

            //setup
        player = players[id];
        UpdateUIPlayer();

        player.OnStartTurn();//comienza el turno

        if (!parado) yield return StartCoroutine(player.TirarDado());//tira el dado
        int dado = player.numeroDado;
        yield return new WaitForSeconds(0.2f);//espera un poco
        yield return StartCoroutine(player.Mover(dado));//muevete
        player.OnFinishTurn();//ternima el turno
        if (player.xp == 0 && player.level == 1)// nivel minimo y 0 de xp, pierde
        {
            QuitarPropiedades(players[turno].playerId);
            players[turno].gameObject.SetActive(false);//ocultales
            players[turno] = null;//null equivale a sacarle de la partida
        }

        // siguiente jugador
        NextPlayer();

    }
    private void QuitarPropiedades(int id)
    {
        for (int i=0;i<tablero.Length;i++)
        {
            if (tablero[i].jugadorQuePertenece == id)
            {
                tablero[i].jugadorQuePertenece = -1;
                spriteRenderers[i].sprite = null;
            }
        }
        animators[id].SetTrigger("Derrota");

    }
    private void NextPlayer() 
    {
        int turnoActual = turno;
        do
        {
            turno++;
            turno %= players.Length;
        }while (players[turno] == null);
        if (turno == turnoActual) animators[players[turno].playerId].SetTrigger("Victoria"); ;
        turnoCoroutine = null;
    }

    private void UpdateUIPlayer()
    {
        if (nombreJugador != null) nombreJugador.text = player.playerName;

    }

    private void OnGUI()
    {
        if (nivel != null) nivel.text = "Nivel: " + player.level;
        if (infoXP != null) infoXP.text = "XP: " + player.xp + " / " + player.xpToLevelUp;
        float ratio = (float)player.xp / player.xpToLevelUp;
        if (ratio == 0) ratio = 0.01f;//poner un 1% si esta a 0 para mostrar algo
        if (barraXP != null) barraXP.fillAmount = ratio;
    }
}
