using UnityEngine;

public class AvisoSalidadeCuarto : MonoBehaviour
{
    [SerializeField] private Transform jugador;
    [SerializeField] private MostrarMensajes avisos;
    [SerializeField] private LinternaJugador linterna;

    private bool avisoMostrado;

    private void OnTriggerEnter(Collider otro)
    {
        if (avisoMostrado || jugador == null || avisos == null ||
            linterna == null || linterna.TieneLinterna)
        {
            return;
        }

        if (otro.transform != jugador && !otro.transform.IsChildOf(jugador))
        {
            return;
        }

        avisoMostrado = true;
        avisos.Mostrar("Debería llevarme la linterna de la mesa.");
    }
}
