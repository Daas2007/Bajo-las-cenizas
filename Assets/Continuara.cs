using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class Continuara : MonoBehaviour
{
    [Header("Referencias UI")]
    [Tooltip("Arrastra aquí el TextMeshPro (UI) que dice 'Continuará...'")]
    [SerializeField] private TMP_Text textoContinuara;

    [Header("Configuración de Tiempo y Escena")]
    [Tooltip("Segundos que tarda el texto en aparecer por completo")]
    [SerializeField] private float duracionFadeIn = 5f;

    [Tooltip("Segundos de espera antes de volver al menú de inicio")]
    [SerializeField] private float tiempoEsperaAntesDeMenu = 10f;

    [Tooltip("Nombre exacto de la escena del menú principal")]
    [SerializeField] private string nombreEscenaMenu = "MainMenu";

    private void Start()
    {
        // Asegurarnos de que el tiempo esté corriendo normal por si venía pausado
        Time.timeScale = 1f;

        if (textoContinuara == null)
        {
            textoContinuara = GetComponent<TMP_Text>();
        }

        if (textoContinuara != null)
        {
            // Iniciamos el texto completamente transparente (alfa = 0)
            Color colorInicial = textoContinuara.color;
            colorInicial.a = 0f;
            textoContinuara.color = colorInicial;
        }
        else
        {
            Debug.LogWarning("[Continuara] No se asignó ningún TMP_Text en el Inspector.");
        }

        StartCoroutine(SecuenciaContinuara());
    }

    private IEnumerator SecuenciaContinuara()
    {
        // 1. Aumentar opacidad del TextMeshPro gradualmente durante 5 segundos hasta que sea 100% visible
        if (textoContinuara != null && duracionFadeIn > 0f)
        {
            float tiempoTranscurrido = 0f;
            Color c = textoContinuara.color;

            while (tiempoTranscurrido < duracionFadeIn)
            {
                tiempoTranscurrido += Time.deltaTime;
                float alfa = Mathf.Lerp(0f, 1f, tiempoTranscurrido / duracionFadeIn);
                textoContinuara.color = new Color(c.r, c.g, c.b, alfa);
                yield return null;
            }

            // Garantizar que quede exactamente en opacidad máxima (1)
            textoContinuara.color = new Color(c.r, c.g, c.b, 1f);
        }

        // 2. Esperar 10 segundos antes de ir al menú de inicio
        yield return new WaitForSeconds(tiempoEsperaAntesDeMenu);

        // 3. Liberar el cursor para que el jugador pueda usar los botones del menú
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        // 4. Cargar la escena del menú principal
        SceneManager.LoadScene(nombreEscenaMenu);
    }
}