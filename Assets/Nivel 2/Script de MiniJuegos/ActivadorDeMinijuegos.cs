using UnityEngine;
using TMPro;

public class ActivadorDeMinijuegos : MonoBehaviour, IInteractuable
{
    [Header("Referencias UI y Minijuego")]
    [SerializeField] private GameObject canvasDeMinijuego;
    [SerializeField] private GameObject scriptMinijuegoObject;

    [Header("Referencia a la Cámara Principal")]
    [SerializeField] private NewCamara camaraScript;

    [Header("Configuración de Pista en Pantalla (World Space)")]
    [SerializeField] private TMP_Text textoNumeroPantalla;
    [SerializeField] private string textoPorDefecto = "#";

    [Header("Conexión con el Candado")]
    [SerializeField] private CandadoCombinacion candadoCombinacion;

    private IMiniJuego miniJuegoInterface;
    private bool minijuegoCompletado = false;
    private int numeroAsignado = -1;

    // Saber si este televisor específico tiene el minijuego abierto ahora mismo
    private bool minijuegoAbierto = false;

    private void Awake()
    {
        if (canvasDeMinijuego != null) canvasDeMinijuego.SetActive(false);

        miniJuegoInterface = scriptMinijuegoObject != null
            ? scriptMinijuegoObject.GetComponent<IMiniJuego>()
            : GetComponent<IMiniJuego>();

        if (camaraScript == null) camaraScript = FindFirstObjectByType<NewCamara>();
        if (candadoCombinacion == null) candadoCombinacion = FindFirstObjectByType<CandadoCombinacion>();

        if (textoNumeroPantalla != null) textoNumeroPantalla.text = textoPorDefecto;
    }

    private void Update()
    {
        // Permitir salir rápidamente con ESC si el minijuego está abierto
        if (minijuegoAbierto && Input.GetKeyDown(KeyCode.Escape))
        {
            AbandonarMinijuegoTemporalmente();
        }
    }

    public void Interactuar()
    {
        if (minijuegoCompletado)
        {
            Debug.Log("Este minijuego ya fue completado y el televisor ya mostró su pista.");
            return;
        }

        minijuegoAbierto = true;

        if (canvasDeMinijuego != null) canvasDeMinijuego.SetActive(true);
        if (camaraScript != null) camaraScript.EntrarModoUI();
        if (miniJuegoInterface != null) miniJuegoInterface.IniciarMiniJuego();
    }

    // Llamar a este método desde un botón "Salir / Volver" o con ESC
    public void AbandonarMinijuegoTemporalmente()
    {
        CerrarMinijuego(false);
    }

    // Llamar a este método (o CerrarMinijuego() sin parámetros para compatibilidad) cuando se GANA
    public void CerrarMinijuego(bool fueCompletado = true)
    {
        minijuegoAbierto = false;

        if (miniJuegoInterface != null)
        {
            // Si fueCompletado es true, se limpia/descarga. Si es false, solo se pausa/oculta.
            if (fueCompletado)
                miniJuegoInterface.FinalizarMiniJuego();
            else
                // Asegúrate de agregar PausarMiniJuego() a tu interfaz IMiniJuego
                miniJuegoInterface.PausarMiniJuego();
        }

        if (canvasDeMinijuego != null) canvasDeMinijuego.SetActive(false);
        if (camaraScript != null) camaraScript.SalirModoUI();

        // Solo damos el código y guardamos si realmente terminó el minijuego
        if (fueCompletado && !minijuegoCompletado)
        {
            minijuegoCompletado = true;
            AsignarNumeroAleatorioAPantalla();

            if (GameManager.Instancia != null)
            {
                GameManager.Instancia.GuardarPartida();
                Debug.Log("Se Guardó Partida A Través Del Minijuego");
            }
        }
    }

    private void AsignarNumeroAleatorioAPantalla()
    {
        numeroAsignado = Random.Range(0, 10);

        if (textoNumeroPantalla != null)
            textoNumeroPantalla.text = numeroAsignado.ToString();

        if (candadoCombinacion != null)
            candadoCombinacion.SincronizarCodigoConTelevisores();
    }

    public int GetNumeroAsignado() => numeroAsignado;
}