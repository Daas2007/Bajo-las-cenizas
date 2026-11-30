using UnityEngine;

public class CandadoCombinacion : MonoBehaviour, IInteractuable
{
    [Header("Controlador del Candado")]
    [Tooltip("Arrastra aquí el CandadoControllerNivel2 de este mismo objeto.")]
    [SerializeField] private CandadoControllerNivel2 candadoController;

    [Header("Referencias de Minijuegos")]
    [Tooltip("Arrastra aquí los 3 objetos de los televisores (o sus componentes ActivadorDeMinijuegos 1, 2 y 3) en el orden exacto de los dígitos (Izquierda a Derecha).")]
    [SerializeField] private GameObject[] televisores;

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
        // Suscribimos el estado de abierto al evento del controlador
        if (candadoController != null)
        {
            candadoController.AlDesbloquear.AddListener(() => candadoAbierto = true);
        }

        SincronizarCodigoConTelevisores();
    }

    /// <summary>
    /// Extrae los números de cualquier televisor (Activador 1, 2 o 3) y se los envía al controlador.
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
                // Busca cualquier script en ese televisor que implemente IProveedorDigito (1, 2 o 3)
                IProveedorDigito proveedor = televisores[i].GetComponent<IProveedorDigito>();

                if (proveedor != null)
                {
                    int numero = proveedor.GetNumeroAsignado();
                    nuevoCodigo[i] = numero;
                    debugCodigo += (numero != -1) ? numero.ToString() : "?";
                }
                else
                {
                    Debug.LogWarning($"⚠ El objeto '{televisores[i].name}' no tiene un script con IProveedorDigito.");
                    nuevoCodigo[i] = -1;
                    debugCodigo += "?";
                }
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