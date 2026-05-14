using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;
using TMPro;

//Este script tiene la logica del juego, vamos a instanciar objetos desde una posicion random en x, les aplicaremos 
//una fuerza hacía arriba y les daremos una rotacion random ligera, el jugador tendra que tocar los objetos positivos y evitar los negativos
//El juego se volvera mas dificil a medida que el score del jugador aumente, aumentando la velocidad de los objetos y la cantidad de objetos que aparecen en pantalla
//Cada objeto negativo resta un punto de vida, solo hay 3 puntos de vida, serán visibles en la UI 2D, si el jugador pierde los 3 puntos de vida, el juego termina y se muestra una pantalla de Game Over con la opción de volver a jugar
public class GamePlayManager : MonoBehaviour
{
    //Referencias a los prefabs de los objetos positivos y negativos
    public GameObject prefabNegativo;
    public GameObject prefabPositivo;
    public AudioSource musicaBackground;
    public AudioSource sonidoBueno;
    public AudioSource sonidoMalo;
    private VidasUI2D vidasUI;
    
    // UI
    [SerializeField] private TextMeshProUGUI textoPuntos;
    
    // Configuración de puntos
    private int puntos = 0;
    
    // Configuración de spawn
    private float tiempoSpawn = 2f;
    private float tiempoSpawnMinimo = 0.5f;
    private float fuerzaMinima = 10f;
    private float fuerzaMaxima = 14f;
    private float rotacionRandom = 2f; // Reducido para giros suaves
    
    // Límites de pantalla
    private float limiteIzquierdo = -8f;
    private float limiteDerecho = 8f;
    private float limiteInferior = -6f;
    
    // Dificultad
    private float multiplicadorDificultad = 1f;

    void Start()
    {
        // Obtener o crear el componente VidasUI2D
        vidasUI = GetComponent<VidasUI2D>();
        if (vidasUI == null)
        {
            vidasUI = gameObject.AddComponent<VidasUI2D>();
            Debug.LogWarning("VidasUI2D no encontrado, se creó automáticamente");
        }

        // Inicializar texto de puntos
        ActualizarUIScore();

        StartCoroutine(LanzamientoObjetos());
    }

    void Update()
    {
        // Verificar si se completó el juego (vidas llegaron a 0)
        if (!vidasUI.EstaVivo())
        {
            FinalizarJuego();
        }
        
        // Ajustar dificultad según score
        multiplicadorDificultad = 1f + (puntos / 100f) * 0.5f; // Aumenta 0.5x cada 100 puntos
    }

    IEnumerator LanzamientoObjetos()
    {
        while (vidasUI.EstaVivo())
        {
            // Calcular tiempo de spawn dinámico
            float tiempoActual = Mathf.Max(tiempoSpawnMinimo, tiempoSpawn / multiplicadorDificultad);
            yield return new WaitForSeconds(tiempoActual);
            
            // Decidir si es positivo o negativo (50% de probabilidad)
            bool esPositivo = Random.value > 0.5f;
            InstanciarObjeto(esPositivo);
        }
    }

    void InstanciarObjeto(bool esPositivo)
    {
        // Seleccionar prefab
        GameObject prefab = esPositivo ? prefabPositivo : prefabNegativo;
        
        // Posición random en X dentro de límites de pantalla, inicio en Y abajo
        float posX = Random.Range(limiteIzquierdo, limiteDerecho);
        float posY = limiteInferior;
        Vector3 posicion = new Vector3(posX, posY, 0);
        
        // Instanciar objeto
        GameObject objeto = Instantiate(prefab, posicion, Quaternion.identity);
        
        // Obtener componente Rigidbody
        Rigidbody rb = objeto.GetComponent<Rigidbody>();
        
        if (rb != null)
        {
            // Aplicar fuerza hacia arriba (random entre fuerzaMinima y fuerzaMaxima, multiplicada por dificultad)
            float fuerzaAplicada = Random.Range(fuerzaMinima, fuerzaMaxima) * multiplicadorDificultad;
            float fuerzaX = Random.Range(-1f, 1f) * 2f; // Pequeña fuerza lateral para variedad

            rb.linearVelocity = new Vector3(fuerzaX, fuerzaAplicada, 0);
            
            // Aplicar pequeña rotación random
            Vector3 rotacionAngular = new Vector3(
                Random.Range(-rotacionRandom, rotacionRandom),
                Random.Range(-rotacionRandom, rotacionRandom),
                Random.Range(-rotacionRandom, rotacionRandom)
            );
            rb.angularVelocity = rotacionAngular;
        }
        
        ObjetoJuego controlObjeto = objeto.GetComponent<ObjetoJuego>();
        controlObjeto.SetGamePlayManager(this);
        controlObjeto.SetEsPositivo(esPositivo);
    }

    public void OnObjetoClickeado(bool esPositivo)
    {
        if (esPositivo)
        {
            // Sumar puntos
            puntos += 10;
            sonidoBueno.Play();
            Debug.Log($"¡Objeto positivo! Puntos: {puntos}");
        }
        else
        {
            // Restar vida
            RestarVida();
            sonidoMalo.Play();
            Debug.Log($"¡Objeto negativo! Vidas: {vidasUI.GetVidasActuales()}");
        }
        
        // Actualizar UI
        ActualizarUIScore();
    }

    public void OnObjetoPositivoCayo()
    {
        // Si un objeto positivo cae sin ser destruido, resta una vida
        RestarVida();
        Debug.Log($"Objeto positivo se cayó. Vidas: {vidasUI.GetVidasActuales()}");
    }

    void RestarVida()
    {
        vidasUI.PerderVida();
    }

    void ActualizarUIScore()
    {
        if (textoPuntos != null)
        {
            textoPuntos.text = $"Score: {puntos}";
        }
    }

    public int GetVidas() => vidasUI.GetVidasActuales();
    public int GetPuntos() => puntos;

    void FinalizarJuego()
    {
        Debug.Log($"¡Juego Terminado! Puntos finales: {puntos}");
        // Guardar puntos en PlayerPrefs para acceder en la escena Final
        PlayerPrefs.SetInt("PuntosFinal", puntos);
        SceneManager.LoadScene("Final");
    }
}
