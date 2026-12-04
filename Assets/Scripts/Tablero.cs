using UnityEngine;

public class Tablero : MonoBehaviour
{
    [SerializeField] private Casilla[] casillas;
    [SerializeField] private SpriteRenderer[] iconos;
    public Casilla[] GetTablero()
    {
        return casillas;
    }
    public SpriteRenderer[] GetIconos()
    {
        return iconos;
    }
}
