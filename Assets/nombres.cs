using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class MenuNombres : MonoBehaviour
{
    // Arrastra aquí los 4 InputFields desde el Inspector
    public TMP_InputField[] camposNombre;
    public static string[] nombresJugadores = new string[4];

    public void EmpezarPartida()
    {
        for (int i = 0; i < 4; i++)
        {
            string textoIngresado = camposNombre[i].text.Trim();

            // Si está vacío, asigna "Jugador 1", "Jugador 2", etc.
            if (string.IsNullOrEmpty(textoIngresado))
            {
                nombresJugadores[i] = "Jugador " + (i + 1);
            }
            else
            {
               nombresJugadores[i] = textoIngresado;
            }
        }

        SceneManager.LoadScene("LazyPoly");
    }
}
