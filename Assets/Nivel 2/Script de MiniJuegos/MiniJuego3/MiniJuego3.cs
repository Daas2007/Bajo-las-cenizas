using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MiniJuego3 : MonoBehaviour, IMiniJuego
{
    public static MiniJuego3 Instance { get; private set; }

    [Header("Configuración de Escenas")]
    [SerializeField] private string nombreEscenaMinijuego = "MiniJuego3 Escena"; // Ajusta el nombre en el Inspector si es necesario

    [Header("Estado del Minijuego")]
    [SerializeField] private bool estaActivo = false;
    private bool escenaYaCargada = false; // Controla si la escena aditiva sigue cargada en memoria

    [Header("Elementos a Ocultar en la Escena Principal")]
    [Tooltip("Arrastra aquí el GameObject del Jugador o elementos que deban apagarse durante el minijuego.")]
    [SerializeField] private List<GameObject> objetosParaDesactivar = new List<GameObject>();

    private Coroutine rutinaCarga;
    private Coroutine rutinaDescarga;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void IniciarMiniJuego()
    {
        if (estaActivo) return;

        // Ocultamos el jugador y apagamos la cámara principal
        AlternarEscenaPrincipal(false);

        // Si el jugador ya había entrado antes y salió a espantar mini enemigos, reanudamos sin recargar
        if (escenaYaCargada)
        {
            AlternarObjetosEscenaMinijuego(true);
            estaActivo = true;
            Debug.Log($"▶️ Minijuego 3 Reanudado: {nombreEscenaMinijuego}");
            return;
        }

        if (rutinaCarga != null) StopCoroutine(rutinaCarga);
        rutinaCarga = StartCoroutine(CargarMinijuegoRutina());
    }

    // Pausa el minijuego ocultando su escena para poder salir a defender la sala sin perder progreso
    public void PausarMiniJuego()
    {
        if (!estaActivo) return;

        AlternarObjetosEscenaMinijuego(false);
        AlternarEscenaPrincipal(true);
        estaActivo = false;

        Debug.Log($"⏸️ Minijuego 3 Pausado: {nombreEscenaMinijuego}");
    }

    // Se ejecuta únicamente cuando el jugador gana/termina el minijuego por completo
    public void FinalizarMiniJuego()
    {
        if (!estaActivo && !escenaYaCargada) return;

        if (rutinaDescarga != null) StopCoroutine(rutinaDescarga);
        rutinaDescarga = StartCoroutine(DescargarMinijuegoRutina());
    }

    private void AlternarEscenaPrincipal(bool activar)
    {
        // 1. Reactivar o desactivar la cámara principal del mundo
        Camara cam = FindFirstObjectByType<Camara>(FindObjectsInactive.Include);
        if (cam != null)
        {
            cam.gameObject.SetActive(activar);
            cam.SetModoUI(!activar);
        }

        // 2. Encender o apagar los objetos de la escena principal (Jugador, UI de juego, etc.)
        foreach (GameObject obj in objetosParaDesactivar)
        {
            if (obj != null)
            {
                obj.SetActive(activar);
            }
        }
    }

    private void AlternarObjetosEscenaMinijuego(bool activar)
    {
        Scene escenaMinijuego = SceneManager.GetSceneByName(nombreEscenaMinijuego);
        if (escenaMinijuego.IsValid())
        {
            if (activar)
            {
                SceneManager.SetActiveScene(escenaMinijuego);
            }

            // Enciende o apaga todos los objetos raíz de la escena del minijuego (cámaras, canvas, lógica)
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

        while (!carga.isDone)
        {
            yield return null;
        }

        escenaYaCargada = true;

        Scene escenaMinijuego = SceneManager.GetSceneByName(nombreEscenaMinijuego);
        if (escenaMinijuego.IsValid())
        {
            SceneManager.SetActiveScene(escenaMinijuego);
        }

        // Nos aseguramos de que cualquier otra cámara ajena a la escena del minijuego quede apagada
        Camera[] todasLasCamaras = FindObjectsByType<Camera>(FindObjectsSortMode.None);
        foreach (Camera c in todasLasCamaras)
        {
            if (c.gameObject.scene != escenaMinijuego)
            {
                c.gameObject.SetActive(false);
            }
        }

        Debug.Log($"🎮 Minijuego 3 Cargado: {nombreEscenaMinijuego}");
    }

    private IEnumerator DescargarMinijuegoRutina()
    {
        // Devolvemos el control y la cámara a la escena principal
        AlternarEscenaPrincipal(true);

        if (escenaYaCargada)
        {
            AsyncOperation descarga = SceneManager.UnloadSceneAsync(nombreEscenaMinijuego);

            while (!descarga.isDone)
            {
                yield return null;
            }

            escenaYaCargada = false;
        }

        estaActivo = false;
        Debug.Log($"✅ Minijuego 3 Finalizado y Escena Descargada: {nombreEscenaMinijuego}");
    }
}