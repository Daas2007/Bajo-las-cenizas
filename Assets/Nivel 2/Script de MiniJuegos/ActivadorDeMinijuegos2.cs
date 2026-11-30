using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ActivadorDeMinijuegos2 : MonoBehaviour, IInteractuable, IProveedorDigito
{
    [Header("Referencias UI y Minijuego")]
    [SerializeField] private GameObject canvasDeMinijuego;
    [SerializeField] private GameObject scriptMinijuegoObject;

    [Tooltip("Opcional: Arrastra aquí el botón de 'Finalizar' de este Canvas para conectarlo automáticamente.")]
    [SerializeField] private Button botonFinalizarMinijuego;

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

        if (botonFinalizarMinijuego != null)
        {
            botonFinalizarMinijuego.onClick.RemoveListener(CompletarMinijuegoDesdeBoton);
            botonFinalizarMinijuego.onClick.AddListener(CompletarMinijuegoDesdeBoton);
        }
    }

    private void Update()
    {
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

    public void CompletarMinijuegoDesdeBoton()
    {
        CerrarMinijuego(true);
    }

    public void AbandonarMinijuegoTemporalmente()
    {
        CerrarMinijuego(false);
    }

    /// <summary>
    /// Cierra el minijuego al perder/fallar: devuelve el control al jugador y descarga la escena
    /// para que al volver a interactuar se cargue desde 0, sin dar número ni marcarlo como completado.
    /// </summary>
    public void CerrarYReiniciarPorDerrota()
    {
        minijuegoAbierto = false;
        minijuegoCompletado = false;

        if (miniJuegoInterface != null)
        {
            // Descarga/limpia la escena del minijuego para que la próxima vez inicie desde 0
            miniJuegoInterface.FinalizarMiniJuego();
        }

        if (canvasDeMinijuego != null) canvasDeMinijuego.SetActive(false);
        if (camaraScript != null) camaraScript.SalirModoUI();

        Debug.Log("💀 Minijuego 2 cerrado por derrota. Se reiniciará desde 0 al volver a entrar.");
    }

    public void CerrarMinijuego(bool fueCompletado = true)
    {
        minijuegoAbierto = false;

        if (miniJuegoInterface != null)
        {
            if (fueCompletado)
                miniJuegoInterface.FinalizarMiniJuego();
            else
                miniJuegoInterface.PausarMiniJuego();
        }

        if (canvasDeMinijuego != null) canvasDeMinijuego.SetActive(false);
        if (camaraScript != null) camaraScript.SalirModoUI();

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