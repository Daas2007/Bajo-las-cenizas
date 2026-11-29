using UnityEngine;

public class CandadoCombinacion : MonoBehaviour, IInteractuable
{
    [Header("Controlador del Candado")]
    [Tooltip("Arrastra aquí el CandadoControllerNivel2 de este mismo objeto.")]
    [SerializeField] private CandadoControllerNivel2 candadoController;

    [Header("Referencias de Minijuegos")]
    [Tooltip("Arrastra los televisores en el orden exacto de los dígitos (Izquierda a Derecha).")]
    [SerializeField] private ActivadorDeMinijuegos[] televisores;

    private bool candadoAbierto = false;

    private void Awake()
    {
        if (candadoController == null)
        {
            candadoController = GetComponent<CandadoControllerNivel2>();
        }
    }

    private void Start()
    {
        if (televisores == null || televisores.Length == 0)
        {
            televisores = FindObjectsByType<ActivadorDeMinijuegos>(FindObjectsSortMode.None);
        }

        // Suscribimos el estado de abierto al evento del controlador
        if (candadoController != null)
        {
            candadoController.AlDesbloquear.AddListener(() => candadoAbierto = true);
        }

        SincronizarCodigoConTelevisores();
    }

    /// <summary>
    /// Extrae los números de los televisores como un arreglo de enteros y se los envía al controlador.
    /// </summary>
    public void SincronizarCodigoConTelevisores()
    {
        if (candadoController == null || televisores == null) return;

        int cantidad = candadoController.cantidadDigitos;
        int[] nuevoCodigo = new int[cantidad];
        string debugCodigo = "";

        for (int i = 0; i < cantidad; i++)
        {
            if (i < televisores.Length && televisores[i] != null)
            {
                int numero = televisores[i].GetNumeroAsignado();
                nuevoCodigo[i] = numero;
                debugCodigo += (numero != -1) ? numero.ToString() : "?";
            }
            else
            {
                nuevoCodigo[i] = -1;
                debugCodigo += "?";
            }
        }

        // Le inyectamos el código dinámico al controlador
        candadoController.EstablecerCodigo(nuevoCodigo);
        Debug.Log($"🔐 [CandadoCombinacion] Código sincronizado con el controlador: {debugCodigo}");
    }

    /// <summary>
    /// Método de IInteractuable. Actualiza el código por si se completó un minijuego y abre el puzzle.
    /// </summary>
    public void Interactuar()
    {
        if (candadoAbierto)
        {
            Debug.Log("El candado ya está abierto.");
            return;
        }

        // Actualizamos el código justo antes de abrir el Canvas
        SincronizarCodigoConTelevisores();

        if (candadoController != null)
        {
            candadoController.ActivarPuzzle();
        }
        else
        {
            Debug.LogWarning("⚠ No se encontró CandadoControllerNivel2 asignado en CandadoCombinacion.");
        }
    }
}