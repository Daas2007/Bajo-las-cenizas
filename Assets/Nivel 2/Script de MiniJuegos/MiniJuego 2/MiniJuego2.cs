using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MiniJuego2 : MonoBehaviour, IMiniJuego
{
    public static MiniJuego2 Instance { get; private set; }

    [Header("Configuración de Escenas")]
    [SerializeField] private string nombreEscenaMinijuego = "MiniJuego2 Escena";

    [Header("Estado del Minijuego")]
    [SerializeField] private bool estaActivo = false;
    private bool escenaYaCargada = false; // Controla si la escena sigue en memoria

    [Header("Elementos a Ocultar en la Escena Principal")]
    [SerializeField] private List<GameObject> objetosParaDesactivar = new List<GameObject>();

    private Coroutine rutinaCarga;
    private Coroutine rutinaDescarga;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    public void IniciarMiniJuego()
    {
        if (estaActivo) return;

        AlternarEscenaPrincipal(false);

        // Si la escena ya estaba cargada de un intento anterior, solo la reactivamos
        if (escenaYaCargada)
        {
            AlternarObjetosEscenaMinijuego(true);
            estaActivo = true;
            Debug.Log($"▶️ Minijuego Reanudado: {nombreEscenaMinijuego}");
            return;
        }

        if (rutinaCarga != null) StopCoroutine(rutinaCarga);
        rutinaCarga = StartCoroutine(CargarMinijuegoRutina());
    }

    // NUEVO: Pausa el minijuego ocultando su escena y devolviendo al jugador al nivel principal
    public void PausarMiniJuego()
    {
        if (!estaActivo) return;

        AlternarObjetosEscenaMinijuego(false);
        AlternarEscenaPrincipal(true);
        estaActivo = false;

        Debug.Log($"⏸️ Minijuego Pausado para defender la sala: {nombreEscenaMinijuego}");
    }

    // Se llama SOLO cuando se completa el minijuego definitivamente
    public void FinalizarMiniJuego()
    {
        if (!estaActivo && !escenaYaCargada) return;

        if (rutinaDescarga != null) StopCoroutine(rutinaDescarga);
        rutinaDescarga = StartCoroutine(DescargarMinijuegoRutina());
    }

    private void AlternarEscenaPrincipal(bool activar)
    {
        Camara cam = FindFirstObjectByType<Camara>(FindObjectsInactive.Include);
        if (cam != null)
        {
            cam.gameObject.SetActive(activar);
            cam.SetModoUI(!activar);
        }

        foreach (GameObject obj in objetosParaDesactivar)
        {
            if (obj != null) obj.SetActive(activar);
        }
    }

    private void AlternarObjetosEscenaMinijuego(bool activar)
    {
        Scene escenaMinijuego = SceneManager.GetSceneByName(nombreEscenaMinijuego);
        if (escenaMinijuego.IsValid())
        {
            if (activar) SceneManager.SetActiveScene(escenaMinijuego);

            // Apaga o enciende todos los objetos raíz de la escena del minijuego (cámaras, managers, UI)
            foreach (GameObject rootObj in escenaMinijuego.GetRootGameObjects())
            {
                rootObj.SetActive(activar);
            }
        }
    }

    private IEnumerator CargarMinijuegoRutina()
    {
        estaActivo = true;
        AsyncOperation carga = SceneManager.LoadSceneAsync(nombreEscenaMinijuego, LoadSceneMode.Additive);

        while (!carga.isDone) yield return null;

        escenaYaCargada = true;
        Scene escenaMinijuego = SceneManager.GetSceneByName(nombreEscenaMinijuego);
        if (escenaMinijuego.IsValid())
        {
            SceneManager.SetActiveScene(escenaMinijuego);
        }

        Debug.Log($"🎮 Minijuego Cargado por primera vez: {nombreEscenaMinijuego}");
    }

    private IEnumerator DescargarMinijuegoRutina()
    {
        AlternarEscenaPrincipal(true);

        if (escenaYaCargada)
        {
            AsyncOperation descarga = SceneManager.UnloadSceneAsync(nombreEscenaMinijuego);
            while (!descarga.isDone) yield return null;
            escenaYaCargada = false;
        }

        estaActivo = false;
        Debug.Log($"✅ Minijuego Finalizado y Escena Descargada: {nombreEscenaMinijuego}");
    }
}