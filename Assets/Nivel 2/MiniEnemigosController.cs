using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
public class MiniEnemigoController : MonoBehaviour, IInteractuable
{
    [Header("Referencias del Objetivo")]
    [Tooltip("Arrastra aquí la TV Principal o asignará una con el Tag 'TVPrincipal'")]
    [SerializeField] private Transform televisorPrincipal;

    [Header("Ajustes de Ataque")]
    [SerializeField] private float distanciaParaAtacar = 1.5f;
    [SerializeField] private float tiempoEntreGolpes = 2f;
    [SerializeField] private int dañoPorGolpe = 1;

    [Header("Ajustes de Desvanecimiento al Interactuar")]
    [SerializeField] private float duracionDesvanecimiento = 1.2f;

    [Header("Referencias de Spawn")]
    [Tooltip("Opcional: Si se deja vacío, usará automáticamente la posición donde inició en la escena")]
    public Transform tvDeOrigen;

    [Header("Audio")]
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip sonidoAparicion;

    private NavMeshAgent agent;
    private Collider col;
    private Animator animator;
    private Renderer[] renderers;
    private List<Material> materialesInstanciados = new List<Material>();

    // Hashes de los parámetros del Animator para mayor rendimiento
    private static readonly int HashIsWalking = Animator.StringToHash("IsWalking");
    private static readonly int HashIsAttack = Animator.StringToHash("IsAttack");

    // Almacenan el punto exacto donde apareció por primera vez
    private Vector3 posicionInicial;
    private Quaternion rotacionInicial;

    private bool estaEnMano = false;
    private bool siendoEliminado = false;
    private float cronometroAtaque = 0f;
    [SerializeField] private Transform manoJugador;

    private void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        col = GetComponent<Collider>();
        // Busca el Animator en este objeto o en el modelo hijo
        animator = GetComponentInChildren<Animator>();

        // Configuración automática de AudioSource si no está asignado
        if (audioSource == null)
        {
            audioSource = GetComponent<AudioSource>();
            if (audioSource == null)
            {
                audioSource = gameObject.AddComponent<AudioSource>();
            }
        }
        audioSource.playOnAwake = false;

        // 1. Guardamos su punto de origen exacto al iniciar el juego
        posicionInicial = transform.position;
        rotacionInicial = transform.rotation;

        // 2. Obtenemos todos los Renderers (incluidos los hijos) para poder controlar su transparencia
        renderers = GetComponentsInChildren<Renderer>(true);
        foreach (Renderer r in renderers)
        {
            foreach (Material mat in r.materials)
            {
                materialesInstanciados.Add(mat);
            }
        }
    }

    private void OnEnable()
    {
        // Reseteamos estados al activarse desde el spawner
        estaEnMano = false;
        siendoEliminado = false;
        cronometroAtaque = 0f;

        if (col != null) col.enabled = true;
        if (agent != null) agent.enabled = true;

        RestaurarTransparencia();
        ActualizarAnimaciones(false, false);

        // Reproducir sonido cada vez que aparezca
        ReproducirSonidoAparicion();

        if (televisorPrincipal == null)
        {
            GameObject tvObj = GameObject.FindWithTag("TVPrincipal");
            if (tvObj != null) televisorPrincipal = tvObj.transform;
        }

        MoverHaciaTV();
    }

    private void ReproducirSonidoAparicion()
    {
        if (sonidoAparicion != null && audioSource != null)
        {
            audioSource.PlayOneShot(sonidoAparicion);
        }
    }

    private void Update()
    {
        // Si está siendo eliminado (quieto y desvaneciéndose), vuelve a Idle
        if (siendoEliminado)
        {
            ActualizarAnimaciones(false, false);
            return;
        }

        // Si el jugador lo tiene cargado en la mano, sigue la posición de la mano y queda en Idle
        if (estaEnMano)
        {
            ActualizarAnimaciones(false, false);
            if (manoJugador != null)
            {
                transform.position = manoJugador.position;
                transform.rotation = manoJugador.rotation;
            }
            return;
        }

        // Si se está moviendo hacia la TV
        if (televisorPrincipal != null && agent.enabled && agent.isOnNavMesh)
        {
            float distancia = Vector3.Distance(transform.position, televisorPrincipal.position);

            if (distancia <= distanciaParaAtacar)
            {
                agent.isStopped = true;

                // En rango de ataque: deja de caminar y activa la animación de ataque
                ActualizarAnimaciones(false, true);

                cronometroAtaque += Time.deltaTime;
                if (cronometroAtaque >= tiempoEntreGolpes)
                {
                    cronometroAtaque = 0f;
                    AtacarTelevisor();
                }
            }
            else
            {
                agent.isStopped = false;
                agent.SetDestination(televisorPrincipal.position);

                // Caminando hacia el objetivo: activa caminar y desactiva ataque
                bool seEstaMoviendo = agent.velocity.sqrMagnitude > 0.05f;
                ActualizarAnimaciones(seEstaMoviendo, false);
            }
        }
        else
        {
            ActualizarAnimaciones(false, false);
        }
    }

    private void ActualizarAnimaciones(bool caminando, bool atacando)
    {
        if (animator == null || !animator.isActiveAndEnabled) return;

        animator.SetBool(HashIsWalking, caminando);
        animator.SetBool(HashIsAttack, atacando);
    }

    private void MoverHaciaTV()
    {
        if (televisorPrincipal != null && agent != null && agent.enabled && agent.isOnNavMesh)
        {
            agent.isStopped = false;
            agent.SetDestination(televisorPrincipal.position);
            ActualizarAnimaciones(true, false);
        }
    }

    private void AtacarTelevisor()
    {
        TelevisorPrincipal tv = televisorPrincipal.GetComponent<TelevisorPrincipal>();
        if (tv != null)
        {
            tv.RecibirDaño(dañoPorGolpe);
            Debug.Log($"👾 {gameObject.name} atacó al Televisor Principal.");
        }
    }

    public void ResetMiniEnemigo()
    {
        StopAllCoroutines();
        estaEnMano = false;
        siendoEliminado = false;
        cronometroAtaque = 0f;

        if (col != null) col.enabled = true;
        RestaurarTransparencia();
        ActualizarAnimaciones(false, false);

        Vector3 destinoPosicion = tvDeOrigen != null ? tvDeOrigen.position : posicionInicial;
        Quaternion destinoRotacion = tvDeOrigen != null ? tvDeOrigen.rotation : rotacionInicial;

        if (agent != null && agent.enabled && agent.isOnNavMesh)
        {
            agent.Warp(destinoPosicion);
        }
        else
        {
            transform.position = destinoPosicion;
        }
        transform.rotation = destinoRotacion;
    }

    // ------------------- IMPLEMENTACIÓN DE INTERACCIÓN -------------------

    public void Interactuar()
    {
        if (siendoEliminado) return;

        StartCoroutine(SecuenciaDesvanecerYReiniciar());
    }

    private IEnumerator SecuenciaDesvanecerYReiniciar()
    {
        siendoEliminado = true;

        // 1. Se queda quieto inmediatamente y pasa a Idle
        if (agent != null && agent.enabled && agent.isOnNavMesh)
        {
            agent.isStopped = true;
            agent.velocity = Vector3.zero;
        }
        ActualizarAnimaciones(false, false);

        if (col != null) col.enabled = false;
        ConfigurarModoTransparente();

        // 2. Se desvanece gradualmente
        float tiempoTranscurrido = 0f;
        while (tiempoTranscurrido < duracionDesvanecimiento)
        {
            tiempoTranscurrido += Time.deltaTime;
            float alfaActual = Mathf.Lerp(1f, 0f, tiempoTranscurrido / duracionDesvanecimiento);

            AplicarAlfaMateriales(alfaActual);
            yield return null;
        }

        AplicarAlfaMateriales(0f);

        // 3. Vuelve a su punto de origen y 4. Vuelve a su transparencia normal inmediatamente
        ResetMiniEnemigo();

        // 5. Se desactiva
        gameObject.SetActive(false);
    }

    private void AplicarAlfaMateriales(float alfa)
    {
        foreach (Material mat in materialesInstanciados)
        {
            if (mat.HasProperty("_BaseColor"))
            {
                Color c = mat.GetColor("_BaseColor");
                c.a = alfa;
                mat.SetColor("_BaseColor", c);
            }
            else if (mat.HasProperty("_Color"))
            {
                Color c = mat.color;
                c.a = alfa;
                mat.color = c;
            }
        }
    }

    private void ConfigurarModoTransparente()
    {
        foreach (Material mat in materialesInstanciados)
        {
            if (mat.HasProperty("_Mode"))
            {
                mat.SetFloat("_Mode", 2);
                mat.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.SrcAlpha);
                mat.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
                mat.SetInt("_ZWrite", 0);
                mat.DisableKeyword("_ALPHATEST_ON");
                mat.EnableKeyword("_ALPHABLEND_ON");
                mat.DisableKeyword("_ALPHAPREMULTIPLY_ON");
                mat.renderQueue = 3000;
            }
            else if (mat.HasProperty("_Surface"))
            {
                mat.SetFloat("_Surface", 1f);
                mat.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.SrcAlpha);
                mat.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
                mat.SetInt("_ZWrite", 0);
                mat.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
                mat.renderQueue = (int)UnityEngine.Rendering.RenderQueue.Transparent;
            }
        }
    }

    private void RestaurarTransparencia()
    {
        AplicarAlfaMateriales(1f);

        foreach (Material mat in materialesInstanciados)
        {
            if (mat.HasProperty("_Mode"))
            {
                mat.SetFloat("_Mode", 0);
                mat.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.One);
                mat.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.Zero);
                mat.SetInt("_ZWrite", 1);
                mat.DisableKeyword("_ALPHATEST_ON");
                mat.DisableKeyword("_ALPHABLEND_ON");
                mat.DisableKeyword("_ALPHAPREMULTIPLY_ON");
                mat.renderQueue = -1;
            }
            else if (mat.HasProperty("_Surface"))
            {
                mat.SetFloat("_Surface", 0f);
                mat.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.One);
                mat.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.Zero);
                mat.SetInt("_ZWrite", 1);
                mat.DisableKeyword("_SURFACE_TYPE_TRANSPARENT");
                mat.renderQueue = -1;
            }
        }
    }
}