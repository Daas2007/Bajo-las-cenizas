using UnityEngine;
using System.Collections;

public class PuertaCandadoNivel2 : MonoBehaviour, IInteractuable
{
    [Header("Candado")]
    [SerializeField] private CandadoPuertaNivel2 candado;

    [Header("Configuración de apertura (Engranaje)")]
    [SerializeField] private Transform engranaje;
    [SerializeField] private Vector3 rotacionInicialEuler;
    [SerializeField] private Vector3 rotacionFinalEuler;
    [SerializeField] private float duracion = 1f;

    [Header("Audio")]
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip sonidoAbrir;
    [SerializeField] private AudioClip sonidoCerrar;

    private bool abierta = false;
    private bool bloqueada = true;
    private bool enMovimiento = false;
    private Quaternion rotacionInicial;
    private Quaternion rotacionFinal;

    private void Awake()
    {
        if (engranaje == null)
        {
            Debug.LogError($"⚠️ [PuertaCandadoNivel2] El objeto '{gameObject.name}' no tiene engranaje asignado.");
            return;
        }

        rotacionInicial = Quaternion.Euler(rotacionInicialEuler);
        rotacionFinal = Quaternion.Euler(rotacionFinalEuler);

        if (audioSource == null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
            audioSource.playOnAwake = false;
        }
    }

    public void Interactuar()
    {
        if (bloqueada)
        {
            Debug.Log("🚪 La puerta está bloqueada por el candado.");
            return;
        }

        if (engranaje == null || enMovimiento) return;

        StopAllCoroutines();

        if (!abierta)
        {
            ReproducirSonido(sonidoAbrir);
            StartCoroutine(RotarPuerta(rotacionFinal, true, duracion));
            Debug.Log("🚪 Puerta abierta.");
        }
        else
        {
            StartCoroutine(RotarPuerta(rotacionInicial, false, duracion));
            Debug.Log("🚪 Puerta cerrada.");
        }
    }

    private IEnumerator RotarPuerta(Quaternion destino, bool abrir, float tiempoAnim)
    {
        enMovimiento = true;
        float tiempo = 0f;
        Quaternion inicio = engranaje.localRotation;
        bool sonidoCerrarReproducido = false;

        while (tiempo < tiempoAnim)
        {
            float t = tiempo / tiempoAnim;
            engranaje.localRotation = Quaternion.Lerp(inicio, destino, t);

            if (!abrir && !sonidoCerrarReproducido)
            {
                float anguloRestante = Quaternion.Angle(engranaje.localRotation, destino);
                if (anguloRestante <= 10f)
                {
                    ReproducirSonido(sonidoCerrar);
                    sonidoCerrarReproducido = true;
                }
            }

            tiempo += Time.deltaTime;
            yield return null;
        }

        engranaje.localRotation = destino;
        abierta = abrir;
        enMovimiento = false;
    }

    public void NotificarCandadoDestruido(CandadoPuertaNivel2 candadoDestruido)
    {
        if (candadoDestruido == candado)
        {
            candado = null;
        }

        RevisarCandado();
    }

    public void RevisarCandado()
    {
        if (candado == null)
        {
            bloqueada = false;
            Debug.Log("🔓 Candado destruido, la puerta puede abrirse.");
        }
    }

    private void ReproducirSonido(AudioClip clip)
    {
        if (clip != null && audioSource != null)
        {
            audioSource.PlayOneShot(clip);
        }
    }
}