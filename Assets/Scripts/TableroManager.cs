using UnityEngine;

public class TableroManager : MonoBehaviour
{
    public static TableroManager Instance { get; private set; }
    public int Indice { get; private set;  }
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    private void Awake()
    {
        if (Instance != null && Instance != this) return;
        Instance = this;
        Indice = 1;
    }
    public void CambiarIndice(int indice)
    {
        this.Indice = indice;
    }


}
