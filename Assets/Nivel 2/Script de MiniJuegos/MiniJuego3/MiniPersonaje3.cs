using UnityEngine;

public class MiniPersonaje3 : MonoBehaviour
{
    Rigidbody2D peronajeRB;
    [SerializeField] float fuerzaArriba;

    [SerializeField] Transform detector;
    [SerializeField] LayerMask piso;
    [SerializeField] float radioDetector;

    private bool derrotaActivada = false;

    private void Start()
    {
        peronajeRB = GetComponent<Rigidbody2D>();
    }

    private void Update()
    {
        if (derrotaActivada) return;

        bool enPiso = Physics2D.OverlapCircle(detector.position, radioDetector, piso);
        if (Input.GetKeyDown(KeyCode.Space))
        {
            if (enPiso)
            {
                peronajeRB.AddForce(Vector2.up * fuerzaArriba);
            }
        }
    }

    private void OnDrawGizmos()
    {
        if (detector != null)
            Gizmos.DrawWireSphere(detector.position, radioDetector);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (derrotaActivada) return;

        if (collision.gameObject.CompareTag("Obstaculo"))
        {
            derrotaActivada = true;

            ActivadorDeMinijuegos3 activador = FindFirstObjectByType<ActivadorDeMinijuegos3>();
            if (activador != null)
            {
                activador.CerrarYReiniciarPorDerrota();
            }
            else
            {
                Debug.LogWarning("[MiniPersonaje3] No se encontró ActivadorDeMinijuegos3 en la escena.");
            }
        }
    }
}