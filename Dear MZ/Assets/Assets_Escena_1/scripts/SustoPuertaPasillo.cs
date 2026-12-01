using UnityEngine;

public class SustoPuertaPasillo : MonoBehaviour
{
    [SerializeField] private Transform jugador;
    [SerializeField] private PuertaConBisagra hojaIzquierda;
    [SerializeField] private PuertaConBisagra hojaDerecha;

    private bool activado;

    private void OnTriggerEnter(Collider otro)
    {
        if (activado || jugador == null || !otro.transform.IsChildOf(jugador))
        {
            return;
        }

        activado = true;
        hojaIzquierda?.AbrirPorIntro();
        hojaDerecha?.AbrirPorIntro();
    }
}
