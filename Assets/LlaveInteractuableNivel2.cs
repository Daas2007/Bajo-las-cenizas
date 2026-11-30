using UnityEngine;

public class LlaveInteractuableNivel2 : MonoBehaviour, IInteractuable
{
    [SerializeField] public CandadoPuertaNivel2 candado;

    [Header("Referencia de Mano")]
    [Tooltip("Opcional: Arrastra aquí el Transform de la mano izquierda del jugador. Si se deja vacío, la buscará automáticamente.")]
    [SerializeField] private Transform manoIzquierda;
    [SerializeField] private string nombreObjetoMano = "ManoIzquierda"; // Ajusta al nombre exacto de tu objeto mano en la jerarquía

    private bool enMano = false;
    private Rigidbody rb;
    private Collider col;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        if (rb == null) rb = gameObject.AddComponent<Rigidbody>();

        col = GetComponent<Collider>();
        if (col == null) col = gameObject.AddComponent<BoxCollider>();

        rb.useGravity = true;
        rb.isKinematic = false;
        col.enabled = true;

        BuscarManoSiEsNull();
    }

    private void BuscarManoSiEsNull()
    {
        if (manoIzquierda != null) return;

        // 1. Intenta buscar por nombre en la escena
        GameObject objMano = GameObject.Find(nombreObjetoMano);
        if (objMano != null)
        {
            manoIzquierda = objMano.transform;
            return;
        }

        // 2. Respaldo: busca dentro del jugador (Tag "Player") un hijo que contenga "Mano" en su nombre
        GameObject jugador = GameObject.FindWithTag("Player");
        if (jugador != null)
        {
            foreach (Transform hijo in jugador.GetComponentsInChildren<Transform>(true))
            {
                if (hijo.name.ToLower().Contains("mano"))
                {
                    manoIzquierda = hijo;
                    break;
                }
            }
        }
    }

    public void SetMano(Transform mano)
    {
        manoIzquierda = mano;
    }

    public void Interactuar()
    {
        BuscarManoSiEsNull();

        if (manoIzquierda == null)
        {
            Debug.LogWarning("⚠ [LlaveInteractuableNivel2] No se encontró 'manoIzquierda'. Arrástrala en el Inspector o verifica el nombre del objeto.");
            return;
        }

        if (!enMano && manoIzquierda.childCount == 0)
        {
            enMano = true;
            transform.SetParent(manoIzquierda);
            transform.localPosition = Vector3.zero;
            transform.localRotation = Quaternion.identity;

            rb.isKinematic = true;
            rb.useGravity = false;
            col.enabled = false;
        }
    }

    public bool EstaEnMano() => enMano;

    public void UsarEnCandado()
    {
        if (candado != null)
        {
            candado.DestruirCandado();
            Destroy(gameObject);
        }
    }

    public void Soltar()
    {
        enMano = false;
        transform.SetParent(null);

        rb.isKinematic = false;
        rb.useGravity = true;
        col.enabled = true;
    }
}