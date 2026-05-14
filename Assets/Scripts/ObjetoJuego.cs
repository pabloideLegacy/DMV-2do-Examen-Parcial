using UnityEngine;
using UnityEngine.EventSystems;

public class ObjetoJuego : MonoBehaviour, IPointerClickHandler
{
    private GamePlayManager gamePlayManager;
    private bool esPositivo;
    private bool fueClikueado = false;
    private float limiteInferior = -7f; // Un poco más abajo del límite de instancia

    void Start()
    {
        // Asegurar que el objeto tiene Collider
        if (GetComponent<Collider>() == null)
        {
            MeshCollider collider = gameObject.AddComponent<MeshCollider>();
            collider.convex = true; // Necesario para objetos dinámicos
        }
    }

    void Update()
    {
        // Detectar si un objeto positivo se cayó sin ser clickeado
        if (esPositivo && !fueClikueado && transform.position.y < limiteInferior)
        {
            gamePlayManager.OnObjetoPositivoCayo();
            Destroy(gameObject);
        }

        // Destruir objetos que salen de pantalla (negativos que caen)
        if (!esPositivo && transform.position.y < limiteInferior)
        {
            Destroy(gameObject);
        }
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        // Detectar click en este objeto (compatible con PhysicsRaycaster)
        if (!fueClikueado)
        {
            fueClikueado = true;
            gamePlayManager.OnObjetoClickeado(esPositivo);
            Destroy(gameObject);
        }
    }

    public void SetGamePlayManager(GamePlayManager manager)
    {
        gamePlayManager = manager;
    }

    public void SetEsPositivo(bool positivo)
    {
        esPositivo = positivo;
    }
}
