using UnityEngine;
using TMPro;


public class managerNombres : MonoBehaviour
{
    public TMP_Text[] textosJugadores;

    void Start()
    {
        for (int i = 0; i < 4; i++)
        {
            if (string.IsNullOrEmpty(MenuNombres.nombresJugadores[i]))
            {
                textosJugadores[i].text = "Jugador " + (i + 1);
            }
            else
            {
                textosJugadores[i].text = MenuNombres.nombresJugadores[i];
            }
        }
    }
}
