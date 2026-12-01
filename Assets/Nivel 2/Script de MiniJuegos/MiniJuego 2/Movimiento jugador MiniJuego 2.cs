using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UIElements;

public class MovimientojugadorMiniJuego2 : MonoBehaviour
{
    [Header("Movement Settings")]
    [SerializeField] private float velocidadDeMovimiento = 8.0f;
    [SerializeField] private float velocidadDeCorrer = 13.0f;

    [SerializeField] bool MirandoDerecha = true;
    float anguloDerecha = 90f;
    float anguloIzquierda = 270f;
    [SerializeField] GameObject modeloPersonaje;

    [SerializeField] private GameObject Camara;

    // Nueva variable para controlar si el movimiento está permitido
    [SerializeField] private bool puedeMoverse = true;

    [Header("Animación")]
    [SerializeField] private Animator animator;

    private void Awake()
    {
        MirandoDerecha = true;
        puedeMoverse = true;

        if (animator == null)
            animator = GetComponent<Animator>();

        if (animator == null && modeloPersonaje != null)
            animator = modeloPersonaje.GetComponentInChildren<Animator>();

        if (animator == null)
            animator = GetComponentInChildren<Animator>();

        if (animator == null)
            Debug.LogError($"⚠️ [MovimientojugadorMiniJuego2] No se encontró ningún componente Animator en '{gameObject.name}' ni en sus hijos.");
    }

    private void Update()
    {
        // Si no puede moverse, salimos del Update para que no lea los inputs ni mueva la cámara
        if (!puedeMoverse)
        {
            ActualizarAnimaciones(0f, false);
            return;
        }

        float inputHorizontal = Input.GetAxisRaw("Horizontal");
        bool estaMoviendose = Mathf.Abs(inputHorizontal) > 0.01f;
        bool estaCorriendo = estaMoviendose && Input.GetKey(KeyCode.LeftShift);

        float velocidadActual = estaCorriendo ? velocidadDeCorrer : velocidadDeMovimiento;
        float VelocidadX = inputHorizontal * Time.deltaTime;

        Vector3 posicion = transform.position;
        transform.position = new Vector3(posicion.x + (VelocidadX * velocidadActual), posicion.y, posicion.z);

        Vector3 posicionCamare = Camara.transform.position;
        Camara.transform.position = new Vector3(posicionCamare.x + (VelocidadX * velocidadActual), posicionCamare.y, posicionCamare.z);

        ActualizarAnimaciones(estaMoviendose ? 1f : 0f, estaCorriendo);

        if (VelocidadX > 0 && !MirandoDerecha)
        {
            Voltear(true);
        }
        else if (VelocidadX < 0 && MirandoDerecha)
        {
            Voltear(false);
        }
    }

    private void ActualizarAnimaciones(float velocidad, bool corriendo)
    {
        if (animator == null) return;

        animator.SetFloat("Velocidad", velocidad);
        animator.SetBool("Corriendo", corriendo);
    }

    void Voltear(bool haciaDerecha)
    {
        MirandoDerecha = haciaDerecha;

        float anguloTarget = MirandoDerecha ? anguloDerecha : anguloIzquierda;
        transform.rotation = Quaternion.Euler(-90f, anguloTarget, 0f);
    }

    // Método para activar o desactivar el movimiento desde otro script
    public void SetMovimientoHabilitado(bool habilitado)
    {
        puedeMoverse = habilitado;

        if (!habilitado)
        {
            ActualizarAnimaciones(0f, false);
        }
    }
}
