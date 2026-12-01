using System.Collections;
using UnityEngine;

public class NewMonoBehaviourScript : MonoBehaviour
{
    [SerializeField] private Transform jugador;
    [SerializeField] private GameObject lucesPasillo;
    [SerializeField] private MostrarMensajes avisos;
    [SerializeField] private LinternaJugador linterna;

    private bool apagado;

    private void OnTriggerEnter(Collider otro)
    {
        if (apagado || jugador == null || lucesPasillo == null)
        {
            return;
        }

        if (otro.transform != jugador && !otro.transform.IsChildOf(jugador))
        {
            return;
        }

        apagado = true;
        lucesPasillo.SetActive(false);

        if (avisos == null || linterna == null)
        {
            return;
        }

        if (!linterna.TieneLinterna)
        {
            StartCoroutine(MostrarDialogoTrasApagon());
        }
        else if (!linterna.EstaEncendida)
        {
            avisos.Mostrar("[F] Enciende la linterna");
        }
    }

    private IEnumerator MostrarDialogoTrasApagon()
    {
        yield return new WaitForSeconds(3f);

        if (avisos != null && linterna != null && !linterna.TieneLinterna)
        {
            avisos.Mostrar("Creo que dejé una linterna en la mesa.");
        }
    }
}