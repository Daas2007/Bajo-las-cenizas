using UnityEngine;

public class CandadoPuertaNivel2 : MonoBehaviour, IInteractuable
{
    [SerializeField] private PuertaCandadoNivel2 puerta;

    public void Interactuar()
    {
        LlaveInteractuableNivel2[] llaves = FindObjectsByType<LlaveInteractuableNivel2>(FindObjectsSortMode.None);

        foreach (LlaveInteractuableNivel2 llave in llaves)
        {
            if (llave.EstaEnMano() && llave.candado == this)
            {
                llave.UsarEnCandado();
                return;
            }
        }

        Debug.Log("🔒 Este candado está cerrado. Necesitas su llave correspondiente.");
    }

    public void DestruirCandado()
    {
        PuertaCandadoNivel2 puertaCandado = puerta;

        Destroy(gameObject);
        Debug.Log("✅ Candado del Nivel 2 destruido con la llave.");

        if (puertaCandado != null)
        {
            puertaCandado.NotificarCandadoDestruido(this);
        }
    }
}