using UnityEngine;

public class ReinicarMiniJuego2 : MonoBehaviour
{
    private bool derrotaActivada = false;

    private void OnTriggerEnter(Collider other)
    {
        if (derrotaActivada) return;

        if (other.CompareTag("Player"))
        {
            derrotaActivada = true;

            ActivadorDeMinijuegos2 activador = FindFirstObjectByType<ActivadorDeMinijuegos2>();
            if (activador != null)
            {
                activador.CerrarYReiniciarPorDerrota();
            }
            else
            {
                Debug.LogWarning("[ReinicarMiniJuego2] No se encontró ActivadorDeMinijuegos2 en la escena.");
            }
        }
    }
}