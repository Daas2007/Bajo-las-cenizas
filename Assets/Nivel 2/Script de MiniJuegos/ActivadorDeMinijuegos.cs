using UnityEngine;
using TMPro; // Necesario para controlar el TextMeshPro del World Space Canvas

public class ActivadorDeMinijuegos : MonoBehaviour, IInteractuable
{
    [Header("Referencias UI y Minijuego")]
    [SerializeField] private GameObject canvasDeMinijuego;

    [Tooltip("Arrastra aquí el GameObject que contiene el script del minijuego (debe implementar IMiniJuego)")]
    [SerializeField] private GameObject scriptMinijuegoObject;

    [Header("Referencia a la Cámara Principal")]
    [SerializeField] private NewCamara camaraScript;

    [Header("Configuración de Pista en Pantalla (World Space)")]
    [Tooltip("Arrastra aquí el componente TextMeshProUGUI del Canvas World Space de esta consola/televisor.")]
    [SerializeField] private TMP_Text textoNumeroPantalla;

    [Tooltip("Carácter que se muestra en la pantalla antes de completar el minijuego (ej. '#' o vacío).")]
    [SerializeField] private string textoPorDefecto = "#";

    [Header("Conexión con el Candado")]
    [Tooltip("Opcional: Arrastra el CandadoCombinacion para notificarle al instante. Si se deja vacío, lo buscará automáticamente.")]
    [SerializeField] private CandadoCombinacion candadoCombinacion;

    private IMiniJuego miniJuegoInterface;

    // Control para evitar que se repita el minijuego
    private bool minijuegoCompletado = false;

    // Almacena el número (0-9) que salió asignado en este televisor para el candado
    private int numeroAsignado = -1;

    private void Awake()
    {
        if (canvasDeMinijuego != null)
        {
            canvasDeMinijuego.SetActive(false);
        }

        if (scriptMinijuegoObject != null)
        {
            miniJuegoInterface = scriptMinijuegoObject.GetComponent<IMiniJuego>();
        }
        else
        {
            miniJuegoInterface = GetComponent<IMiniJuego>();
        }

        if (camaraScript == null)
        {
            camaraScript = FindFirstObjectByType<NewCamara>();
        }

        if (candadoCombinacion == null)
        {
            candadoCombinacion = FindFirstObjectByType<CandadoCombinacion>();
        }

        // Inicializamos el texto de la pantalla por defecto (# o vacío)
        if (textoNumeroPantalla != null)
        {
            textoNumeroPantalla.text = textoPorDefecto;
        }
    }

    public void Interactuar()
    {
        if (minijuegoCompletado)
        {
            Debug.Log("Este minijuego ya fue completado y el televisor ya mostró su pista.");
            return;
        }

        if (canvasDeMinijuego != null)
        {
            canvasDeMinijuego.SetActive(true);
        }

        if (camaraScript != null)
        {
            camaraScript.EntrarModoUI();
        }
        else
        {
            Debug.LogWarning("⚠ No se encontró la referencia a NewCamara en ActivadorDeMinijuegos.");
        }

        if (miniJuegoInterface != null)
        {
            miniJuegoInterface.IniciarMiniJuego();
        }
    }

    public void CerrarMinijuego()
    {
        if (miniJuegoInterface != null)
        {
            miniJuegoInterface.FinalizarMiniJuego();
        }

        if (canvasDeMinijuego != null)
        {
            canvasDeMinijuego.SetActive(false);
        }

        if (camaraScript != null)
        {
            camaraScript.SalirModoUI();
        }

        if (!minijuegoCompletado)
        {
            minijuegoCompletado = true;
            AsignarNumeroAleatorioAPantalla();
        }

        // Guardar partida al regresar al nivel normal
        if (GameManager.Instancia != null)
        {
            GameManager.Instancia.GuardarPartida();
            Debug.Log("Se Guardo Partida A Travez Del Minijuego");
        }
    }

    private void AsignarNumeroAleatorioAPantalla()
    {
        numeroAsignado = Random.Range(0, 10);

        // Actualizamos el TextMeshPro del World Space Canvas
        if (textoNumeroPantalla != null)
        {
            textoNumeroPantalla.text = numeroAsignado.ToString();
        }
        else
        {
            Debug.LogWarning($"⚠ No se asignó 'textoNumeroPantalla' en {gameObject.name}, pero el número generado es: {numeroAsignado}");
        }

        // Enviamos la actualización inmediata a CandadoCombinacion (quien a su vez se lo pasa a CandadoControllerNivel2)
        if (candadoCombinacion != null)
        {
            candadoCombinacion.SincronizarCodigoConTelevisores();
        }

        Debug.Log($"Minijuego completado. Número asignado en pantalla y enviado al candado: {numeroAsignado}");
    }

    public int GetNumeroAsignado()
    {
        return numeroAsignado;
    }
}