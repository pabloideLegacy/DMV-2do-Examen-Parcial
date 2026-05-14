using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;


public class GameManager : MonoBehaviour
{
    public AudioSource sonidoClick;
    public AudioSource musicaFondo;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        musicaFondo.Play();
    }

    public void StartJuego()
    {
        //Iniciamos la corrutina para cargar el juego
        StartCoroutine(CargarJuego());
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public IEnumerator CargarJuego()
    {
        //Cargamos la escena del juego al presionar el boton de play
        yield return null;
        sonidoClick.Play();
        yield return new WaitForSeconds(1.5f);
        SceneManager.LoadScene("Juego");
        musicaFondo.Stop();
    }
}
