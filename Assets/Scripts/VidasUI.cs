using UnityEngine;
using System.Collections.Generic;

public class VidasUI : MonoBehaviour
{
    [SerializeField] private GameObject prefabVida; // Prefab del objeto 3D de vida
    [SerializeField] private Vector3 posicionInicial = new Vector3(-7f, 5f, 0f); // Posición del primer corazón
    [SerializeField] private Vector3 offset = new Vector3(1.5f, 0, 0); // Espaciado entre corazones
    
    private List<GameObject> vidasVisuales = new List<GameObject>();
    private int vidasActuales = 3;

    void Start()
    {
        if (prefabVida == null)
        {
            Debug.LogError("VidasUI: Debes asignar el prefab de vida en el Inspector");
            return;
        }

        // Crear los 3 corazones iniciales
        for (int i = 0; i < 3; i++)
        {
            Vector3 posicion = posicionInicial + (offset * i);
            GameObject vida = Instantiate(prefabVida, posicion, Quaternion.identity);
            vida.name = $"Vida_{i + 1}";
            vidasVisuales.Add(vida);
        }
    }

    /// <summary>
    /// Reduce una vida y destruye el objeto correspondiente
    /// </summary>
    public void PerderVida()
    {
        if (vidasActuales > 0)
        {
            vidasActuales--;
            
            // Destruir el último corazón visible
            if (vidasVisuales.Count > vidasActuales)
            {
                Destroy(vidasVisuales[vidasActuales]);
                vidasVisuales.RemoveAt(vidasActuales);
            }
            
            Debug.Log($"Vidas restantes: {vidasActuales}/3");
        }
    }

    public int GetVidasActuales()
    {
        return vidasActuales;
    }

    public bool EstaVivo()
    {
        return vidasActuales > 0;
    }

    public void ReiniciarVidas()
    {
        // Destruir todos los corazones
        foreach (GameObject vida in vidasVisuales)
        {
            Destroy(vida);
        }
        vidasVisuales.Clear();
        vidasActuales = 3;

        // Recrear los 3 corazones
        for (int i = 0; i < 3; i++)
        {
            Vector3 posicion = posicionInicial + (offset * i);
            GameObject vida = Instantiate(prefabVida, posicion, Quaternion.identity);
            vida.name = $"Vida_{i + 1}";
            vidasVisuales.Add(vida);
        }
    }
}
