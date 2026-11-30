using UnityEngine;

public class CandadoPuzzleNivel2 : MonoBehaviour
{
    [Header("Referencias")]
    [SerializeField] private GameObject candado;      // Objeto físico del candado (con CandadoCombinacion)
    [SerializeField] private GameObject fragmento;    // Fragmento que aparece al desbloquear
    [SerializeField] private TapaInteractuable tapa;  // Referencia a la tapa que debe habilitar interacción

    private bool desbloqueado = false;

    public void Desbloquear()
    {
        if (desbloqueado)
        {
            Debug.Log("[CandadoPuzzleNivel2] Ya desbloqueado, ignorando.");
            return;
        }

        desbloqueado = true;
        Debug.Log("[CandadoPuzzleNivel2] Desbloqueando puzzle del Nivel 2...");

        // 1) Desactivar el objeto candado (ya no debe ser interactuable)
        if (candado != null)
        {
            // Si aún conserva CandadoInteractuable por el prefab, lo marcamos resuelto
            var interactNivel1 = candado.GetComponent<CandadoInteractuable>();
            if (interactNivel1 != null)
            {
                interactNivel1.MarcarResuelto();
            }

            // Apagamos el candado físico de la escena
            candado.SetActive(false);
            Debug.Log("[CandadoPuzzleNivel2] Candado ocultado.");
        }
        else
        {
            Debug.LogWarning("[CandadoPuzzleNivel2] candado no asignado en el inspector.");
        }

        // 2) Activar el fragmento (recompensa)
        if (fragmento != null)
        {
            fragmento.SetActive(true);
            Debug.Log("[CandadoPuzzleNivel2] Fragmento activado.");
        }
        else
        {
            Debug.LogWarning("[CandadoPuzzleNivel2] fragmento no asignado en el inspector.");
        }

        // 3) Habilitar la tapa para que pase a layer Interaccion y pueda abrirse
        if (tapa != null)
        {
            tapa.HabilitarInteraccion();
            Debug.Log("[CandadoPuzzleNivel2] Tapa: HabilitarInteraccion() llamado.");
        }
        else
        {
            Debug.LogWarning("[CandadoPuzzleNivel2] tapa no asignada en el inspector.");
        }
    }

    public bool EstaDesbloqueado()
    {
        return desbloqueado;
    }
}