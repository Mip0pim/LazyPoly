using UnityEngine;

public class GestorTablero : MonoBehaviour
{
    [SerializeField] private SpriteRenderer tableroRenderer;
    [SerializeField] private Sprite[] diseños;
    private int indiceActual = 0;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        indiceActual = TableroManager.Instance.Indice;
        tableroRenderer.sprite = diseños[indiceActual]; //Por defecto es el tablero de muchos juegos
    }

    public void CambiarTablero(int indice)
    {
        indiceActual = indice;
        
    }

}
