using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class MiniJuego1 : MonoBehaviour, IMiniJuego
{
    [Header("UI")]
    [SerializeField] GameObject canvasMinijuego;
    [SerializeField] GameObject botonTerminarMinijuego;

    [Header("Coleccion De Tornillos")]
    [SerializeField] TornillosMinijuego[] listaTornillos;
    [SerializeField] TornillosMinijuego tornillos;
    [SerializeField] TablonMinijuego[] listaTablones;

    [Header("Conteo de tornillos")]
    [SerializeField] int TornillosSacados = 0;
    int tornillosRestantes;

    [Header("Utilidades Cambio Escenario")]
    [SerializeField] GameObject FondoNormal;
    [SerializeField] GameObject FondoSinEnemigo;
    [SerializeField] GameObject FondoConEnemigo;

    [Header("Screamer Assets")]
    [SerializeField] GameObject fondoScreamer;
    [SerializeField] AudioSource audioSourceScreamer;
    [SerializeField] AudioClip sonidoScreamer;

    [Header("Estado del jugador")]
    [SerializeField] bool estaEnCama = false;
    [SerializeField] bool alertaActiva = false;

    private Coroutine rutinaAtaque;
    private bool progresoIniciado = false;

    private void Awake()
    {
        if (botonTerminarMinijuego != null)
        {
            botonTerminarMinijuego.SetActive(false);
        }

        // Enlazamos los tornillos desde el inicio para evitar referencias nulas en la Build
        if (listaTornillos != null)
        {
            foreach (TornillosMinijuego tornillo in listaTornillos)
            {
                if (tornillo != null)
                {
                    tornillo.EstadoTornillo(this);
                }
            }
        }

        ResetearFondos();
    }

    public void IniciarMiniJuego()
    {
        if (canvasMinijuego != null)
        {
            canvasMinijuego.SetActive(true);
        }

        Camara cam = Camera.main != null ? Camera.main.GetComponent<Camara>() : FindFirstObjectByType<Camara>();
        if (cam != null)
        {
            cam.SetModoUI(true);
        }

        // Solo reiniciamos los tornillos y tablones si es la primera vez que entra o si murió por un Screamer
        if (!progresoIniciado)
        {
            progresoIniciado = true;
            TornillosSacados = 0;
            tornillosRestantes = listaTornillos.Length;

            foreach (TornillosMinijuego tornillo in listaTornillos)
            {
                if (tornillo != null)
                {
                    tornillo.EstadoTornillo(this);
                }
            }

            if (listaTablones != null)
            {
                foreach (TablonMinijuego tablon in listaTablones)
                {
                    if (tablon != null)
                    {
                        tablon.ReiniciarTablon();
                    }
                }
            }
        }

        // Restablecemos la vista normal (fuera de la cama y sin alerta activa) al reanudar
        estaEnCama = false;
        alertaActiva = false;

        ResetearFondos();
        if (FondoNormal != null)
        {
            FondoNormal.SetActive(true);
        }

        // Si ya había sacado todos los tornillos antes de salir, mantenemos visible el botón de terminar
        if (botonTerminarMinijuego != null)
        {
            botonTerminarMinijuego.SetActive(TornillosSacados >= listaTornillos.Length);
        }
    }

    public void PausarMiniJuego()
    {
        Camara cam = Camera.main != null ? Camera.main.GetComponent<Camara>() : FindFirstObjectByType<Camara>();
        if (cam != null)
        {
            cam.SetModoUI(false);
        }

        if (rutinaAtaque != null) StopCoroutine(rutinaAtaque);
        alertaActiva = false;

        if (canvasMinijuego != null)
        {
            canvasMinijuego.SetActive(false);
        }

        Debug.Log($"⏸️ MiniJuego 1 Pausado. Tornillos conservados: {TornillosSacados} / {listaTornillos.Length}");
    }

    public void CambioDeFondo()
    {
        estaEnCama = !estaEnCama;

        if (estaEnCama)
        {
            if (FondoNormal != null) FondoNormal.SetActive(false);
            if (FondoConEnemigo != null) FondoConEnemigo.SetActive(false);
            if (FondoSinEnemigo != null) FondoSinEnemigo.SetActive(true);
        }
        else
        {
            if (FondoSinEnemigo != null) FondoSinEnemigo.SetActive(false);
            if (FondoConEnemigo != null) FondoConEnemigo.SetActive(false);
            if (FondoNormal != null) FondoNormal.SetActive(true);
        }
    }

    public void ActivarAlertaEnemigo()
    {
        if (alertaActiva) return;

        alertaActiva = true;
        if (rutinaAtaque != null) StopCoroutine(rutinaAtaque);
        rutinaAtaque = StartCoroutine(AtaqueEnemigo());
    }

    private IEnumerator AtaqueEnemigo()
    {
        yield return new WaitForSeconds(4f);

        if (estaEnCama)
        {
            if (FondoSinEnemigo != null) FondoSinEnemigo.SetActive(false);
            if (FondoConEnemigo != null) FondoConEnemigo.SetActive(true);

            yield return new WaitForSeconds(4f);

            if (FondoConEnemigo != null) FondoConEnemigo.SetActive(false);
            if (FondoSinEnemigo != null) FondoSinEnemigo.SetActive(true);

            yield return new WaitForSeconds(4f);
            alertaActiva = false;
        }
        else
        {
            StartCoroutine(EjecutarScreamer());
        }
    }

    private IEnumerator EjecutarScreamer()
    {
        ResetearFondos();

        if (fondoScreamer != null)
        {
            fondoScreamer.SetActive(true);
        }

        if (audioSourceScreamer != null && sonidoScreamer != null)
        {
            audioSourceScreamer.PlayOneShot(sonidoScreamer);
        }

        yield return new WaitForSeconds(2.3f);

        if (fondoScreamer != null)
        {
            fondoScreamer.SetActive(false);
        }

        ReiniciarMinijuegoCompleto();
    }

    public void ReiniciarMinijuegoCompleto()
    {
        if (rutinaAtaque != null) StopCoroutine(rutinaAtaque);

        progresoIniciado = false; // Al morir, el progreso se borra para empezar de cero
        TornillosSacados = 0;
        tornillosRestantes = listaTornillos.Length;
        estaEnCama = false;
        alertaActiva = false;

        ResetearFondos();

        if (FondoNormal != null)
        {
            FondoNormal.SetActive(true);
        }

        if (botonTerminarMinijuego != null)
        {
            botonTerminarMinijuego.SetActive(false);
        }

        foreach (TornillosMinijuego tornillo in listaTornillos)
        {
            if (tornillo != null)
            {
                tornillo.ReiniciarTornillo(this);
            }
        }

        if (listaTablones != null)
        {
            foreach (TablonMinijuego tablon in listaTablones)
            {
                if (tablon != null)
                {
                    tablon.ReiniciarTablon();
                }
            }
        }

        Debug.Log("🔄 Minijuego reiniciado por Screamer.");
    }

    private void ResetearFondos()
    {
        if (FondoNormal != null) FondoNormal.SetActive(false);
        if (FondoSinEnemigo != null) FondoSinEnemigo.SetActive(false);
        if (FondoConEnemigo != null) FondoConEnemigo.SetActive(false);
        if (fondoScreamer != null) fondoScreamer.SetActive(false);
    }

    public void NotificarTornilloRemovido()
    {
        tornillosRestantes--;

        if (TornillosSacados >= listaTornillos.Length)
        {
            ActivarBotonFinal();
        }
    }

    public void ActivarBotonFinal()
    {
        if (botonTerminarMinijuego != null)
        {
            botonTerminarMinijuego.SetActive(true);
            Debug.Log("✅ Botón de finalizar activado con éxito.");
        }
    }

    public void FinalizarMiniJuego()
    {
        Camara cam = Camera.main != null ? Camera.main.GetComponent<Camara>() : FindFirstObjectByType<Camara>();
        if (cam != null)
        {
            cam.SetModoUI(false);
        }

        if (rutinaAtaque != null) StopCoroutine(rutinaAtaque);
        progresoIniciado = false;
        canvasMinijuego.SetActive(false);
    }

    public void ConteoTornillosSacados()
    {
        TornillosSacados++;
        if (TornillosSacados >= listaTornillos.Length)
        {
            ActivarBotonFinal();
        }
        Debug.Log($"🔩 Tornillos Sacados: {TornillosSacados} / {listaTornillos.Length}");
    }

    public bool PuedeAlertar()
    {
        return !alertaActiva;
    }
}