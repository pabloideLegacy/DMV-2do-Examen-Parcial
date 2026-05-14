using UnityEngine;
using UnityEngine.UI;

public class VidasUI2D : MonoBehaviour
{
    [SerializeField] private Image[] vidasImages = new Image[3]; // Asigna los 3 Images en Inspector
    private int vidasActuales = 3;

    void Start()
    {
        if (vidasImages.Length != 3)
        {
            Debug.LogError("Debes asignar exactamente 3 Images");
            return;
        }
    }

    public void PerderVida()
    {
        if (vidasActuales > 0)
        {
            vidasActuales--;
            vidasImages[vidasActuales].gameObject.SetActive(false);
            Debug.Log($"Vidas restantes: {vidasActuales}/3");
        }
    }

    public int GetVidasActuales() => vidasActuales;
    public bool EstaVivo() => vidasActuales > 0;

    public void ReiniciarVidas()
    {
        vidasActuales = 3;
        foreach (Image vida in vidasImages)
        {
            vida.gameObject.SetActive(true);
        }
    }
}
