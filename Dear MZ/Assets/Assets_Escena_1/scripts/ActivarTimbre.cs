using System.Collections;
using StarterAssets;
using UnityEngine;

public class ActivarTimbre : MonoBehaviour
{
    [SerializeField] private CharacterController jugador;
    [SerializeField] private FirstPersonController movimientoJugador;
    [SerializeField] private AudioSource timbre;
    [SerializeField] private Camera camaraJugador;
    [SerializeField] private Camera camaraEscena;
    [SerializeField] private Transform puntoMiradaTelefono;
    [SerializeField, Min(0f)] private float segundosMirando = 2f;

    private bool activado;

    private void OnTriggerEnter(Collider otro)
    {
        if (activado || otro != jugador)
        {
            return;
        }

        if (timbre == null || movimientoJugador == null ||
            camaraJugador == null || camaraEscena == null ||
            camaraEscena == camaraJugador || puntoMiradaTelefono == null)
        {
            Debug.LogError(
                "Completa los campos de ActivarTimbre y asigna dos cámaras distintas.",
                this);
            return;
        }

        activado = true;
        timbre.Play();
        StartCoroutine(MirarTelefono());
    }

    private IEnumerator MirarTelefono()
    {
        bool movimientoActivo = movimientoJugador.enabled;
        movimientoJugador.enabled = false;

        Transform vista = camaraEscena.transform;
        Transform vistaJugador = camaraJugador.transform;
        vista.SetPositionAndRotation(vistaJugador.position, vistaJugador.rotation);
        camaraEscena.fieldOfView = camaraJugador.fieldOfView;

        Quaternion inicio = vista.rotation;
        Vector3 direccion = puntoMiradaTelefono.position - vista.position;
        Quaternion destino = direccion.sqrMagnitude > 0.001f
            ? Quaternion.LookRotation(direccion)
            : inicio;

        camaraJugador.enabled = false;
        camaraEscena.enabled = true;

        const float duracionGiro = 0.45f;

        for (float tiempo = 0f; tiempo < duracionGiro; tiempo += Time.deltaTime)
        {
            float avance = Mathf.SmoothStep(0f, 1f, tiempo / duracionGiro);
            vista.rotation = Quaternion.Slerp(inicio, destino, avance);
            yield return null;
        }

        vista.rotation = destino;
        yield return new WaitForSeconds(segundosMirando);

        movimientoJugador.MirarEnDireccion(vista.forward);
        camaraEscena.enabled = false;
        camaraJugador.enabled = true;
        movimientoJugador.enabled = movimientoActivo;
    }
}