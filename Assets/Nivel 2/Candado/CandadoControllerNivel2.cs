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
    [Tooltip("Panel UI del puzzle. Se activará/desactivará desde aquí (fallback).")]
    public GameObject panelPuzzle;

    [Header("Eventos")]
    public UnityEvent AlDesbloquear;
    public UnityEvent AlIntentoFallido;

    [Header("Integración con puzzle de caja")]
    [SerializeField] private CandadoPuzzle puzzle;

    [Header("Bloqueo de jugador/cámara")]
    [SerializeField] private MonoBehaviour scriptMovimientoJugador;
    [SerializeField] private MonoBehaviour scriptCamara;

    private bool puzzleActivo = false;
    private PuzzleUI puzzleUI;

    private void Awake()
    {
        if (digitos == null || digitos.Length != cantidadDigitos)
            Debug.LogWarning("[CandadoControllerNivel2] La cantidad de dígitos no coincide con 'cantidadDigitos'.");

        if (codigoCorrecto == null || codigoCorrecto.Length != cantidadDigitos)
            codigoCorrecto = new int[cantidadDigitos];

        if (puzzle != null)
        {
            AlDesbloquear.RemoveListener(puzzle.Desbloquear);
            AlDesbloquear.AddListener(puzzle.Desbloquear);
            Debug.Log("[CandadoControllerNivel2] Listener agregado: AlDesbloquear -> puzzle.Desbloquear");
        }

        if (panelPuzzle != null)
        {
            puzzleUI = panelPuzzle.GetComponentInChildren<PuzzleUI>();
            if (puzzleUI == null)
            {
                Debug.Log("[CandadoControllerNivel2] No se encontró PuzzleUI en panelPuzzle (opcional).");
            }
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
        if (puzzleActivo)
        {
            Debug.Log("[CandadoControllerNivel2] ActivarPuzzle llamado pero el puzzle ya está activo.");
            return;
        }

        puzzleActivo = true;

        if (scriptMovimientoJugador != null) scriptMovimientoJugador.enabled = false;
        if (scriptCamara != null) scriptCamara.enabled = false;

        CanvasController canvas = FindFirstObjectByType<CanvasController>();
        if (canvas != null)
        {
            canvas.MostrarPanelCandado();
        }
        else if (panelPuzzle != null)
        {
            panelPuzzle.SetActive(true);
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            Time.timeScale = 0f;
        }
        else
        {
            Debug.LogWarning("[CandadoControllerNivel2] No se encontró CanvasController ni panelPuzzle asignado.");
        }

        Debug.Log("[CandadoControllerNivel2] Puzzle activado: jugador y cámara bloqueados.");
    }

    public void DesactivarPuzzle()
    {
        if (!puzzleActivo)
        {
            Debug.Log("[CandadoControllerNivel2] DesactivarPuzzle llamado pero el puzzle no estaba activo.");
        }

        puzzleActivo = false;

        if (scriptMovimientoJugador != null) scriptMovimientoJugador.enabled = true;
        if (scriptCamara != null) scriptCamara.enabled = true;

        Camara camara = FindFirstObjectByType<Camara>();

        if (camara != null)
        {
            camara.SetModoUI(false);
        }
        else
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }

        if (panelPuzzle != null) panelPuzzle.SetActive(false);

        Time.timeScale = 1f;
        CanvasController cc = FindAnyObjectByType<CanvasController>();
        if (cc != null) cc.panelUIActivo();
        Debug.Log("[CandadoControllerNivel2] Puzzle desactivado: jugador y cámara restaurados.");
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
            // Si algún televisor aún no da número (-1) o el dígito no coincide, falla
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