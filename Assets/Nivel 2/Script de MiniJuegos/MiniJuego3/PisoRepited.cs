using UnityEngine;

[RequireComponent(typeof(BoxCollider2D))]
public class PisoRepited : MonoBehaviour
{
    [Tooltip("Opcional: Arrastra aquí el punto de origen (ej. el Piso 1 o un Empty donde empieza el piso). Si se deja vacío, tomará el piso que esté más a la izquierda.")]
    [SerializeField] private Transform puntoOrigen;

    private float spriteAncho;
    private float limiteIzquierdoX;

    private void Start()
    {
        BoxCollider2D pisoCollider = GetComponent<BoxCollider2D>();
        spriteAncho = pisoCollider.bounds.size.x;

        if (puntoOrigen != null)
        {
            // Ambos pisos usan exactamente el mismo punto de referencia
            limiteIzquierdoX = puntoOrigen.position.x - spriteAncho;
        }
        else
        {
            // Busca automáticamente el piso más a la izquierda de la escena para que ambos compartan el mismo límite
            PisoRepited[] todosLosPisos = FindObjectsByType<PisoRepited>(FindObjectsSortMode.None);
            float minX = transform.position.x;

            foreach (PisoRepited piso in todosLosPisos)
            {
                if (piso.transform.position.x < minX)
                {
                    minX = piso.transform.position.x;
                }
            }

            limiteIzquierdoX = minX - spriteAncho;
        }
    }

    private void Update()
    {
        // Solo cuando ESTE piso individual cruza el límite izquierdo, salta detrás del otro
        if (transform.position.x <= limiteIzquierdoX)
        {
            transform.Translate(Vector3.right * (2f * spriteAncho), Space.World);
        }
    }
}