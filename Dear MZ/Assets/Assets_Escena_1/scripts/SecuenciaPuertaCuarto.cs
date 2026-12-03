using System.Collections;
using TMPro;
using UnityEngine;

#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

public class SecuenciaPuertaCuarto : MonoBehaviour
{
    [SerializeField] private TriggerObjetivo objetivoAscensor;
    [SerializeField] private CharacterController jugador;
    [SerializeField] private StarterAssets.FirstPersonController movimientoJugador;
    [SerializeField] private Camera camaraJugador;
    [SerializeField] private Camera camaraPuerta;
    [SerializeField] private Transform puntoMiradaPuerta;
    [SerializeField] private Transform pivotePuerta;
    [SerializeField] private Collider zonaCierre;
    [SerializeField] private float anguloEntornada = 15f;
    [SerializeField] private float anguloAbierta = 85f;
    [SerializeField] private float alcance = 2.5f;
    [SerializeField] private TMP_Text mensajePuerta;

    private bool puertaEnMovimiento;
    private Quaternion rotacionCerrada;
    private bool escenaIniciada;
    private bool escenaTerminada;
    private bool puertaCerrada;
    private bool puertaAbierta;

private void Awake()
{
    var faltantes = new System.Collections.Generic.List<string>();

    if (objetivoAscensor == null) faltantes.Add("Objetivo Ascensor");
    if (jugador == null) faltantes.Add("Jugador");
    if (movimientoJugador == null) faltantes.Add("Movimiento Jugador");
    if (camaraJugador == null) faltantes.Add("Camara Jugador");
    if (camaraPuerta == null) faltantes.Add("Camara Puerta");
    if (puntoMiradaPuerta == null) faltantes.Add("Punto Mirada Puerta");
    if (pivotePuerta == null) faltantes.Add("Pivote Puerta");
    if (zonaCierre == null) faltantes.Add("Zona Cierre");

    if (camaraJugador != null && camaraJugador == camaraPuerta)
    {
        faltantes.Add("Camara Jugador y Camara Puerta apuntan a la misma cámara");
    }

    if (faltantes.Count > 0)
    {
        Debug.LogError(
            $"SecuenciaPuertaCuarto en '{gameObject.name}' → {string.Join(", ", faltantes)}",
            gameObject);
        enabled = false;
        return;
    }

    rotacionCerrada = pivotePuerta.localRotation;
    camaraPuerta.enabled = false;
}

    private void OnTriggerStay(Collider otro)
    {
        if (!isActiveAndEnabled || otro != jugador ||
            escenaIniciada || !objetivoAscensor.YaMostrado)
        {
            return;
        }

        escenaIniciada = true;
        StartCoroutine(MostrarPuerta());
    }

    private IEnumerator MostrarPuerta()
    {
        bool movimientoActivo = movimientoJugador.enabled;
        movimientoJugador.enabled = false;

        Transform vistaJugador = camaraJugador.transform;
        Transform vistaPuerta = camaraPuerta.transform;
        vistaPuerta.SetPositionAndRotation(vistaJugador.position, vistaJugador.rotation);
        camaraPuerta.fieldOfView = camaraJugador.fieldOfView;

        Quaternion miradaInicial = vistaPuerta.rotation;
        Vector3 haciaPuerta = puntoMiradaPuerta.position - vistaPuerta.position;
        Quaternion miradaPuerta = haciaPuerta.sqrMagnitude > 0.001f
            ? Quaternion.LookRotation(haciaPuerta)
            : miradaInicial;

        camaraJugador.enabled = false;
        camaraPuerta.enabled = true;

        yield return GirarCamara(miradaPuerta, 0.35f);
        yield return GirarPuerta(anguloEntornada, 0.5f);
        yield return new WaitForSeconds(3f);

        movimientoJugador.MirarEnDireccion(vistaPuerta.forward);

        camaraPuerta.enabled = false;
        camaraJugador.enabled = true;
        movimientoJugador.enabled = movimientoActivo;
        escenaTerminada = true;
    }

    private IEnumerator GirarCamara(Quaternion destino, float duracion)
    {
        Transform vista = camaraPuerta.transform;
        Quaternion inicio = vista.rotation;

        for (float tiempo = 0f; tiempo < duracion; tiempo += Time.deltaTime)
        {
            float avance = Mathf.SmoothStep(0f, 1f, tiempo / duracion);
            vista.rotation = Quaternion.Slerp(inicio, destino, avance);
            yield return null;
        }

        vista.rotation = destino;
    }

    private void Update()
{
    if (!escenaTerminada)
    {
        return;
    }

    if (!puertaCerrada && zonaCierre.bounds.Intersects(jugador.bounds))
    {
        puertaCerrada = true;
        pivotePuerta.localRotation = rotacionCerrada;
        return;
    }

    bool puedeInteractuar = false;

    if (puertaCerrada && !puertaEnMovimiento)
    {
        Ray mira = camaraJugador.ViewportPointToRay(
            new Vector3(0.5f, 0.5f, 0f));

        if (Physics.Raycast(mira, out RaycastHit impacto, alcance,
                Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore))
        {
            Transform objetoMirado = impacto.collider.transform;
            puedeInteractuar = objetoMirado == pivotePuerta ||
                objetoMirado.IsChildOf(pivotePuerta);
        }
    }

    if (mensajePuerta != null)
    {
        mensajePuerta.text = puedeInteractuar
            ? (puertaAbierta ? "[E] Cerrar puerta" : "[E] Abrir puerta")
            : "";
    }

    if (puedeInteractuar && PulsoE())
    {
        StartCoroutine(MoverPuerta(!puertaAbierta));
    }
}

private IEnumerator MoverPuerta(bool abrir)
{
    puertaEnMovimiento = true;

    if (mensajePuerta != null)
    {
        mensajePuerta.text = "";
    }

    yield return GirarPuerta(abrir ? anguloAbierta : 0f, 0.45f);

    puertaAbierta = abrir;
    puertaEnMovimiento = false;
}

    private IEnumerator GirarPuerta(float angulo, float duracion)
    {
        Quaternion inicio = pivotePuerta.localRotation;
        Quaternion destino = rotacionCerrada * Quaternion.Euler(0f, angulo, 0f);

        for (float tiempo = 0f; tiempo < duracion; tiempo += Time.deltaTime)
        {
            pivotePuerta.localRotation =
                Quaternion.Slerp(inicio, destino, tiempo / duracion);
            yield return null;
        }

        pivotePuerta.localRotation = destino;
    }

    private static bool PulsoE()
    {
#if ENABLE_INPUT_SYSTEM
        return Keyboard.current?.eKey.wasPressedThisFrame == true;
#else
        return Input.GetKeyDown(KeyCode.E);
#endif
    }
}