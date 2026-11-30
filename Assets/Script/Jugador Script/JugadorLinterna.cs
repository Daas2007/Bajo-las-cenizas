using UnityEngine;
using System.Collections;

public class JugadorLinterna : MonoBehaviour
{
    [Header("Configuración Inicial")]
    [Tooltip("Activa esta casilla si el jugador debe empezar esta escena ya con la linterna equipada.")]
    [SerializeField] private bool iniciarConLinterna = false;
    [SerializeField] private bool iniciarEncendida = false;

    [Header("Referencias")]
    [SerializeField] GameObject linternaObjeto;
    [SerializeField] GameObject luzLinterna;
    [SerializeField] AudioSource source;
    [SerializeField] AudioClip sonidoEncender;
    [SerializeField] Camera cam;

    [Header("Detección de enemigos")]
    [SerializeField] float distanciaMax = 10f;
    [SerializeField] LayerMask layerEnemigo;

    [Header("Bloqueo por diálogo")]
    [SerializeField] GameObject panelDialogo;

    [SerializeField] public bool tieneLinterna = false;
    [SerializeField] private EnemigoVentana enemigoDetectado;

    MovimientoPersonaje movimientoJugador;

    void Awake()
    {
        movimientoJugador = FindFirstObjectByType<MovimientoPersonaje>();
    }

    void Start()
    {
        if (iniciarConLinterna)
        {
            if (iniciarEncendida)
                DarLinternaEncendida();
            else
                DarLinterna();
        }
        else
        {
            if (linternaObjeto != null) linternaObjeto.SetActive(false);
            if (luzLinterna != null) luzLinterna.SetActive(false);
        }
    }

    void Update()
    {
        if (!tieneLinterna) return;
        if (panelDialogo != null && panelDialogo.activeSelf) return;

        if (Input.GetKeyDown(KeyCode.F))
        {
            ToggleLinterna();
        }

        if (luzLinterna != null && luzLinterna.activeSelf)
        {
            DetectarEnemigoConLuz();
        }
        else if (enemigoDetectado != null)
        {
            enemigoDetectado.SetIluminado(false);
            enemigoDetectado = null;
        }
    }

    public void DarLinterna()
    {
        tieneLinterna = true;
        if (linternaObjeto != null) linternaObjeto.SetActive(true);
        if (luzLinterna != null) luzLinterna.SetActive(false);

        GameManager gm = GameManager.Instancia;
        if (gm != null) gm.tieneLinterna = true;

        TutorialInteractivo tutorial = FindFirstObjectByType<TutorialInteractivo>();
        if (tutorial != null) tutorial.NotificarLinternaRecogida();

        if (movimientoJugador != null)
        {
            movimientoJugador.tieneLinterna = true;
            Animator anim = movimientoJugador.GetComponent<Animator>();
            if (anim != null)
            {
                anim.SetBool("TieneLinterna", true);
                anim.SetBool("AgarraLinterna", true);
                StartCoroutine(ResetBool(anim, "AgarraLinterna"));
            }
        }
    }

    public void DarLinternaEncendida()
    {
        tieneLinterna = true;
        if (linternaObjeto != null) linternaObjeto.SetActive(true);
        if (luzLinterna != null) luzLinterna.SetActive(true);

        GameManager gm = GameManager.Instancia;
        if (gm != null) gm.tieneLinterna = true;

        if (source != null && sonidoEncender != null)
            source.PlayOneShot(sonidoEncender);

        TutorialInteractivo tutorial = FindFirstObjectByType<TutorialInteractivo>();
        if (tutorial != null) tutorial.NotificarLinternaRecogida();

        if (movimientoJugador != null)
        {
            movimientoJugador.tieneLinterna = true;
            Animator anim = movimientoJugador.GetComponent<Animator>();
            if (anim != null)
            {
                anim.SetBool("TieneLinterna", true);
                anim.SetBool("AgarraLinterna", true);
                StartCoroutine(ResetBool(anim, "AgarraLinterna"));
            }
        }
    }

    private void ToggleLinterna()
    {
        bool nuevoEstado = !luzLinterna.activeSelf;
        luzLinterna.SetActive(nuevoEstado);

        if (source != null && sonidoEncender != null)
            source.PlayOneShot(sonidoEncender);

        TutorialInteractivo tutorial = FindFirstObjectByType<TutorialInteractivo>();
        if (tutorial != null && nuevoEstado) tutorial.SiguientePaso();
    }

    private void DetectarEnemigoConLuz()
    {
        Ray rayo = new Ray(cam.transform.position, cam.transform.forward);
        RaycastHit hit;

        if (Physics.Raycast(rayo, out hit, distanciaMax, layerEnemigo))
        {
            EnemigoVentana enemigo = hit.collider.GetComponent<EnemigoVentana>();
            if (enemigo != null)
            {
                enemigo.SetIluminado(true);
                enemigoDetectado = enemigo;
            }
        }
        else if (enemigoDetectado != null)
        {
            enemigoDetectado.SetIluminado(false);
            enemigoDetectado = null;
        }
    }

    public bool TieneLinterna()
    {
        return tieneLinterna;
    }

    public void ResetLinterna()
    {
        // Si esta escena está configurada para empezar con linterna, la conserva al reiniciar
        if (iniciarConLinterna)
        {
            if (iniciarEncendida)
                DarLinternaEncendida();
            else
                DarLinterna();
            return;
        }

        tieneLinterna = false;
        if (linternaObjeto != null) linternaObjeto.SetActive(false);
        if (luzLinterna != null) luzLinterna.SetActive(false);

        if (movimientoJugador != null)
        {
            movimientoJugador.tieneLinterna = false;
            Animator anim = movimientoJugador.GetComponent<Animator>();
            if (anim != null) anim.SetBool("TieneLinterna", false);
        }
    }

    private IEnumerator ResetBool(Animator anim, string parametro)
    {
        yield return null;
        anim.SetBool(parametro, false);
    }
}