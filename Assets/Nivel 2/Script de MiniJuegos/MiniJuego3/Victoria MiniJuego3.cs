using UnityEngine;

public class VictoriaMiniJuego3 : MonoBehaviour
{

    [Header("Configuración de Victoria")]
    [SerializeField] private bool cerrarAlEntrarEnTrigger = true;
    [SerializeField] private string tagJugador = "Player";

    [Header("Referencia al activador")]
    [Tooltip("Arrastra aquí el televisor (ActivadorDeMinijuegos) que abre este minijuego.")]
    [SerializeField] private ActivadorDeMinijuegos3 activador;

    private bool victoriaActivada = false;

    private void OnEnable()
    {
        // Reiniciamos la bandera cada vez que se vuelva a abrir el minijuego
        victoriaActivada = false;
    }

    public void GanarMinijuego()
    {
        if (victoriaActivada)
            return;

        victoriaActivada = true;
        Debug.Log("¡Victoria detectada!");

        // 1. Finalizamos primero la lógica interna del minijuego antes de apagar el Canvas
        if (MiniJuego2.Instance != null)
        {
            MiniJuego2.Instance.FinalizarMiniJuego();
        }

        // 2. Usamos el activador asignado en el Inspector; si está vacío, lo buscamos como respaldo
        if (activador == null)
        {
            activador = FindFirstObjectByType<ActivadorDeMinijuegos3>();
        }

        if (activador != null)
        {
            activador.CerrarMinijuego();
        }
        else
        {
            Debug.LogWarning("No se encontró ActivadorDeMinijuegos.");
        }
    }

    // Soporte para Física 2D (BoxCollider2D, CircleCollider2D, etc.)
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (cerrarAlEntrarEnTrigger && other.CompareTag(tagJugador))
        {
            GanarMinijuego();
        }
    }

    // Soporte para Física 3D (BoxCollider, CapsuleCollider, etc.)
    private void OnTriggerEnter(Collider other)
    {
        if (cerrarAlEntrarEnTrigger && other.CompareTag(tagJugador))
        {
            GanarMinijuego();
        }
    }
}

