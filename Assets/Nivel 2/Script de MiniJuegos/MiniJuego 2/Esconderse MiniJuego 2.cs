using UnityEngine;

public class EsconderseMiniJuego2 : MonoBehaviour
{
    [SerializeField] MovimientojugadorMiniJuego2 movimiento;
    [SerializeField] private GameObject ModeloJugador;
    [SerializeField] private BoxCollider ColliderJugador;
    [SerializeField] private bool Escondido = false;
    [SerializeField] GameObject Canvas_Texto_Esconderse;
    [SerializeField] GameObject Canvas_Texto_Salir; // Nuevo texto para cuando ya está escondido

    private bool enZonaEscondite = false;

    private void Awake()
    {
        movimiento = GetComponent<MovimientojugadorMiniJuego2>();

        if (Canvas_Texto_Esconderse != null)
        {
            Canvas_Texto_Esconderse.SetActive(false);
        }

        if (Canvas_Texto_Salir != null)
        {
            Canvas_Texto_Salir.SetActive(false);
        }
    }

    private void Update()
    {
        if (enZonaEscondite && Input.GetKeyDown(KeyCode.E))
        {
            ToggleEsconder();
        }
    }

    private void OnTriggerEnter(Collider col)
    {
        if (col.CompareTag("Escondite"))
        {
            enZonaEscondite = true;
            ActualizarTextosUI();
            Debug.Log("Entraste a un area de escondite");
        }
    }

    private void OnTriggerExit(Collider col)
    {
        if (col.CompareTag("Escondite"))
        {
            // Solo ocultamos todo y sacamos de zona si NO está escondido actualmente
            if (!Escondido)
            {
                enZonaEscondite = false;
                ActualizarTextosUI();
                Debug.Log("Saliste del area de escondite");
            }
        }
    }

    private void ToggleEsconder()
    {
        Escondido = !Escondido;

        // Ocultamos/activamos solo el modelo del jugador
        if (ModeloJugador != null)
        {
            ModeloJugador.SetActive(!Escondido);
        }

        // Activamos o desactivamos el movimiento del personaje y la cámara
        if (movimiento != null)
        {
            movimiento.SetMovimientoHabilitado(!Escondido);
        }

        // Actualizamos cuál de los dos textos debe verse
        ActualizarTextosUI();

        Debug.Log(Escondido ? "El jugador se escondio" : "El jugador ha salido del escondite");
    }

    private void ActualizarTextosUI()
    {
        if (Canvas_Texto_Esconderse != null)
        {
            // Se muestra solo si está en la zona y NO está escondido
            Canvas_Texto_Esconderse.SetActive(enZonaEscondite && !Escondido);
        }

        if (Canvas_Texto_Salir != null)
        {
            // Se muestra únicamente mientras esté escondido
            Canvas_Texto_Salir.SetActive(Escondido);
        }
    }
}