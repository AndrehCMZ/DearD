using TMPro;
using UnityEngine;

public class TriggerObjetivo : MonoBehaviour
{
    [SerializeField] private CharacterController jugador;
    [SerializeField] private MostrarObjetivo textoObjetivo;
    [SerializeField, TextArea] private string mensaje;

    [Header("Mirada opcional")]
    [SerializeField] private Camera camaraJugador;
    [SerializeField] private Transform objetoQueDebeMirar;
    [SerializeField] private float distanciaMaxima = 10f;

    private bool mostrado;
    public bool YaMostrado => mostrado;

    private void OnTriggerStay(Collider otro)
    {
        if (mostrado || otro != jugador || textoObjetivo == null)
        {
            return;
        }

        if (objetoQueDebeMirar != null && !EstaMirandoElObjeto())
        {
            return;
        }

        textoObjetivo.Mostrar(mensaje, null, 4f);
        mostrado = true;
    }

    private bool EstaMirandoElObjeto()
    {
        if (camaraJugador == null)
        {
            return false;
        }

        Ray mirada = camaraJugador.ViewportPointToRay(
            new Vector3(0.5f, 0.5f, 0f));

        if (!Physics.Raycast(mirada, out RaycastHit impacto, distanciaMaxima,
                Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore))
        {
            return false;
        }

        Debug.Log($"La mira tocó: {impacto.collider.name} a {impacto.distance:F1} unidades");
        Transform objetoMirado = impacto.collider.transform;
        return objetoMirado == objetoQueDebeMirar ||
               objetoMirado.IsChildOf(objetoQueDebeMirar);
    }
}