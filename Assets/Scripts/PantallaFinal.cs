using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;
using System.Collections;

public class PantallaFinal : MonoBehaviour
{
    public TextMeshProUGUI textoPuntos;
    public AudioSource sonidoReintentar;
    public AudioSource sonidoMenu;
    public AudioSource musicaFondo;

    void Start()
    {
        // Obtener puntos guardados
        int puntosFinal = PlayerPrefs.GetInt("PuntosFinal", 0);
        
        // Mostrar puntos en la UI
        if (textoPuntos != null)
        {
            textoPuntos.text = $"Score Final: {puntosFinal}";
        }

        musicaFondo.Play();
        
        // Los botones se configuran directamente en el Inspector:
        // botonReintentar -> OnReintentarClick()
        // botonMenu -> OnMenuClick()
    }

    public void OnReintentarClick()
    {
        // Reproducir sonido de click
        sonidoReintentar.Play();
        // Esperar a que se reproduzca el sonido antes de cargar la escena
        StartCoroutine(CargarEscenaConDelay("Juego", musicaFondo));
    }

    public void OnMenuClick()
    {
        // Reproducir sonido de click        
        sonidoMenu.Play();
        // Esperar a que se reproduzca el sonido antes de cargar la escena
        StartCoroutine(CargarEscenaConDelay("Inicio", musicaFondo));
    }

    private IEnumerator CargarEscenaConDelay(string nombreEscena, AudioSource musica)
    {
        yield return new WaitForSeconds(1.5f);
        musica.Stop();
        SceneManager.LoadScene(nombreEscena);
    }
}
