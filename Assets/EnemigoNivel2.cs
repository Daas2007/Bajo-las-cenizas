using System.Collections;
using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
[RequireComponent(typeof(Animator))]
public class EnemigoNivel2 : MonoBehaviour
{
    [Header("Configuración de Persecución")]
    [SerializeField] private Transform Jugador;
    [SerializeField] private float distanciaAtaque = 2f;
    [SerializeField] private float tiempoEntreAtaques = 2.5f;

    [Header("Nombres de Parámetros del Animator")]
    [SerializeField] private string parametroCaminar = "estaCaminando";
    [SerializeField] private string parametroAtaque = "atacar";

    [Header("Detección / Área de matar")]
    [SerializeField] private BoxCollider areaDeteccion;
    [SerializeField] private PantallaDeMuerte pantallaDeMuerte;

    [Header("Audio (Opcional)")]
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip sonidoMuerte;

    private NavMeshAgent agent;
    private Animator anim;
    private Vector3 posicionInicial;
    private Quaternion rotacionInicial;

    private float cronometroAtaque = 0f;
    private bool jugadorMuerto = false;

    private void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        anim = GetComponent<Animator>();

        posicionInicial = transform.position;
        rotacionInicial = transform.rotation;

        // Incluye objetos inactivos por si PanelMuerte empieza desactivado
        if (pantallaDeMuerte == null)
        {
            pantallaDeMuerte = FindFirstObjectByType<PantallaDeMuerte>(FindObjectsInactive.Include);
        }

        if (audioSource == null)
        {
            audioSource = GetComponent<AudioSource>();
        }

        if (areaDeteccion != null)
        {
            areaDeteccion.isTrigger = true;
        }
    }

    private void OnEnable()
    {
        jugadorMuerto = false;

        if (Jugador == null)
        {
            GameObject objJugador = GameObject.FindWithTag("Player");
            if (objJugador != null)
            {
                Jugador = objJugador.transform;
            }
            else
            {
                Debug.LogError("[EnemigoNivel2] No se asignó 'Jugador' en el Inspector ni se encontró un objeto con el Tag 'Player'.");
            }
        }

        if (agent != null)
        {
            agent.enabled = true;
            agent.isStopped = false;
        }

        Debug.Log("👹 EnemigoNivel2 activado y persiguiendo al jugador.");
    }

    private void Update()
    {
        if (jugadorMuerto || Jugador == null || agent == null || !agent.enabled) return;

        float distanciaAlJugador = Vector3.Distance(transform.position, Jugador.position);

        if (distanciaAlJugador <= distanciaAtaque)
        {
            agent.isStopped = true;
            anim.SetBool(parametroCaminar, false);

            cronometroAtaque += Time.deltaTime;
            if (cronometroAtaque >= tiempoEntreAtaques)
            {
                cronometroAtaque = 0f;
                EjecutarAtaque();
            }
        }
        else
        {
            agent.isStopped = false;
            agent.SetDestination(Jugador.position);

            bool moviendose = agent.velocity.sqrMagnitude > 0.1f;
            anim.SetBool(parametroCaminar, moviendose);
        }
    }

    private void EjecutarAtaque()
    {
        Vector3 direccion = (Jugador.position - transform.position).normalized;
        direccion.y = 0;
        if (direccion != Vector3.zero)
        {
            transform.rotation = Quaternion.LookRotation(direccion);
        }

        anim.SetTrigger(parametroAtaque);
        Debug.Log("⚔️ EnemigoNivel2 atacó al jugador.");
    }

    private void OnTriggerEnter(Collider other)
    {
        if (jugadorMuerto) return;
        if (areaDeteccion != null && other == areaDeteccion) return;

        if (other.CompareTag("Player"))
        {
            MatarJugador();
        }
    }

    public void MatarJugador()
    {
        if (jugadorMuerto) return;
        jugadorMuerto = true;

        anim.SetBool(parametroCaminar, false);
        anim.SetTrigger(parametroAtaque);

        if (agent != null && agent.enabled)
        {
            agent.isStopped = true;
        }

        StartCoroutine(SecuenciaMuerte());
    }

    private IEnumerator SecuenciaMuerte()
    {
        // 1. Girar al jugador hacia el enemigo y bloquear movimiento
        GameObject jugadorObj = GameObject.FindGameObjectWithTag("Player");
        if (jugadorObj != null)
        {
            Vector3 direccion = (transform.position - jugadorObj.transform.position).normalized;
            direccion.y = 0f;
            if (direccion != Vector3.zero)
            {
                jugadorObj.transform.rotation = Quaternion.LookRotation(direccion);
            }

            MovimientoPersonaje mov = jugadorObj.GetComponent<MovimientoPersonaje>();
            if (mov != null) mov.enabled = false;
        }

        // 2. Sonido de muerte
        if (sonidoMuerte != null && audioSource != null)
        {
            audioSource.ignoreListenerPause = true;
            audioSource.PlayOneShot(sonidoMuerte);
        }

        // 3. Fade rápido igual que en el Nivel 1
        yield return new WaitForSeconds(0.5f);
        CanvasController cv = FindFirstObjectByType<CanvasController>();
        if (cv != null)
        {
            yield return cv.CanvasFadeInRapido();
        }

        // 4. Registrar muerte y activar pantalla de muerte directamente
        GameManager.Instancia?.RegistrarMuerte();

        if (pantallaDeMuerte != null)
        {
            pantallaDeMuerte.ActivarPantallaMuerte();
        }
        else
        {
            Debug.LogError("[EnemigoNivel2] No se encontró PantallaDeMuerte. Arrástrala en el Inspector.");
        }

        // 5. Regresar enemigo a su posición inicial
        ResetEnemigo();

        Debug.Log("HAS MUERTO (Nivel 2)");
    }

    public void ResetEnemigo()
    {
        if (agent != null && agent.isOnNavMesh)
            agent.Warp(posicionInicial);
        else
            transform.position = posicionInicial;

        transform.rotation = rotacionInicial;
        if (agent != null && agent.enabled)
        {
            agent.isStopped = true;
            agent.ResetPath();
            agent.velocity = Vector3.zero;
        }
        anim.SetBool(parametroCaminar, false);
    }
}