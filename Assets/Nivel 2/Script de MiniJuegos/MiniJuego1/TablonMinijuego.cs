using UnityEngine;

public class TablonMinijuego : MonoBehaviour
{
    [Header("Tornillos que sostienen este tablón")]
    [SerializeField] private TornillosMinijuego tornillo1;
    [SerializeField] private TornillosMinijuego tornillo2;

    public void VerificarEstadoTablon()
    {
        // Si ambos tornillos asignados ya están desactivados (o nulos), ocultamos el tablón
        bool tornillo1Quitado = (tornillo1 == null || !tornillo1.gameObject.activeSelf);
        bool tornillo2Quitado = (tornillo2 == null || !tornillo2.gameObject.activeSelf);

        if (tornillo1Quitado && tornillo2Quitado)
        {
            gameObject.SetActive(false);
            Debug.Log($"🪵 Tablón '{gameObject.name}' retirado al quitar sus 2 tornillos.");
        }
    }

    public void ReiniciarTablon()
    {
        gameObject.SetActive(true);
    }
}
