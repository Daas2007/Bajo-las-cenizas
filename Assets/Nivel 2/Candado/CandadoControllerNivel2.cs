using UnityEngine;
using UnityEngine.Events;

public class CandadoControllerNivel2 : MonoBehaviour
{
    [Header("Configuración")]
    [Min(1)] public int cantidadDigitos = 3;
    public int[] codigoCorrecto;

    [Header("Referencias")]
    public CandadoDigito[] digitos;

    [Header("UI")]
    [Tooltip("Panel UI del puzzle. Se activará y desactivará directamente desde aquí.")]
    public GameObject panelPuzzle;

    [Header("Eventos")]
    public UnityEvent AlDesbloquear;
    public UnityEvent AlIntentoFallido;

    [Header("Integración con puzzle de caja")]
    [SerializeField] private CandadoPuzzleNivel2 puzzle;

    [Header("Bloqueo de jugador/cámara")]
    [SerializeField] private MonoBehaviour scriptMovimientoJugador;
    [SerializeField] private NewCamara camaraScript;

    private bool puzzleActivo = false;
    private PuzzleUI puzzleUI;

    private void Awake()
    {
        if (digitos == null || digitos.Length != cantidadDigitos)
            Debug.LogWarning("[CandadoControllerNivel2] La cantidad de dígitos no coincide con 'cantidadDigitos'.");

        if (codigoCorrecto == null || codigoCorrecto.Length != cantidadDigitos)
            codigoCorrecto = new int[cantidadDigitos];

        // Aseguramos que el panel inicie apagado
        if (panelPuzzle != null)
        {
            panelPuzzle.SetActive(false);
            puzzleUI = panelPuzzle.GetComponentInChildren<PuzzleUI>();
        }

        if (camaraScript == null)
        {
            camaraScript = FindFirstObjectByType<NewCamara>();
        }

        if (puzzle != null)
        {
            AlDesbloquear.RemoveListener(puzzle.Desbloquear);
            AlDesbloquear.AddListener(puzzle.Desbloquear);
            Debug.Log("[CandadoControllerNivel2] Listener agregado: AlDesbloquear -> puzzle.Desbloquear");
        }

        AlIntentoFallido.RemoveAllListeners();
        AlIntentoFallido.AddListener(() =>
        {
            if (puzzleUI != null) puzzleUI.MostrarFeedback("Código incorrecto", 2f);
            else Debug.Log("[CandadoControllerNivel2] Intento fallido: Código incorrecto.");
        });
    }

    public void ActivarPuzzle()
    {
        if (puzzleActivo) return;

        puzzleActivo = true;

        // Bloquear movimiento y poner cámara en modo UI (igual que en los televisores)
        if (scriptMovimientoJugador != null) scriptMovimientoJugador.enabled = false;

        if (camaraScript != null)
        {
            camaraScript.EntrarModoUI();
        }
        else
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }

        // Activar el panel directamente sin depender de CanvasController
        if (panelPuzzle != null)
        {
            panelPuzzle.SetActive(true);
        }
        else
        {
            Debug.LogWarning("[CandadoControllerNivel2] No hay ningún panelPuzzle asignado en el Inspector.");
        }

        Debug.Log("[CandadoControllerNivel2] Panel activado directamente.");
    }

    public void DesactivarPuzzle()
    {
        puzzleActivo = false;

        // Apagar el panel directamente
        if (panelPuzzle != null)
        {
            panelPuzzle.SetActive(false);
        }

        // Restaurar movimiento y cámara del Nivel 2
        if (scriptMovimientoJugador != null) scriptMovimientoJugador.enabled = true;

        if (camaraScript != null)
        {
            camaraScript.SalirModoUI();
        }
        else
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }

        Time.timeScale = 1f;
        Debug.Log("[CandadoControllerNivel2] Panel desactivado y control restaurado.");
    }

    public void VerificarCodigo()
    {
        if (digitos == null || codigoCorrecto == null)
        {
            Debug.LogWarning("[CandadoControllerNivel2] Digitos o codigoCorrecto no asignados.");
            return;
        }
        if (digitos.Length != codigoCorrecto.Length)
        {
            Debug.LogWarning("[CandadoControllerNivel2] digitos.Length != codigoCorrecto.Length");
            return;
        }

        for (int i = 0; i < digitos.Length; i++)
        {
            if (codigoCorrecto[i] == -1 || digitos[i].valor != codigoCorrecto[i])
            {
                Debug.Log("[CandadoControllerNivel2] Código incorrecto. Disparando AlIntentoFallido.");
                AlIntentoFallido?.Invoke();
                return;
            }
        }

        Debug.Log("[CandadoControllerNivel2] Código correcto. Disparando AlDesbloquear.");
        AlDesbloquear?.Invoke();

        if (puzzle != null)
        {
            puzzle.Desbloquear();
        }

        DesactivarPuzzle();
    }

    public void EstablecerCodigo(int[] nuevoCodigo)
    {
        if (nuevoCodigo == null || nuevoCodigo.Length != cantidadDigitos)
        {
            Debug.LogWarning("[CandadoControllerNivel2] El nuevo código no coincide con 'cantidadDigitos'.");
            return;
        }
        codigoCorrecto = nuevoCodigo;
    }

    public int[] ObtenerCodigoActual()
    {
        int[] actual = new int[cantidadDigitos];
        for (int i = 0; i < cantidadDigitos; i++)
            actual[i] = digitos[i].valor;
        return actual;
    }
}