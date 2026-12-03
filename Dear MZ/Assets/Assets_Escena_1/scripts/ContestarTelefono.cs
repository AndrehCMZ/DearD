using System.Collections;
using StarterAssets;
using TMPro;
using UnityEngine;
using UnityEngine.Events;

#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

public class ContestarTelefono : MonoBehaviour
{
    [Header("Interacción")]
    [SerializeField] private Camera camaraJugador;
    [SerializeField] private FirstPersonController movimientoJugador;
    [SerializeField] private TMP_Text mensajeTelefono;
    [SerializeField] private MostrarMensajes subtitulos;
    [SerializeField] private float alcance = 3f;

    [Header("Audio de la llamada")]
    [SerializeField] private AudioSource timbre;
    [SerializeField] private AudioClip vozTelefono; // Estática
    [SerializeField] private AudioClip vozGrabada;
    [SerializeField] private AudioSource soundtrackTension;

    [Header("Bon")]
    [SerializeField] private AudioSource fuenteRisaBon;
    [SerializeField] private AudioClip risaBon;
    [SerializeField] private UnityEvent alTerminarRisa;

    private bool contestado;

    private void Update()
    {
        bool puedeContestar = !contestado &&
            timbre != null && timbre.isPlaying &&
            camaraJugador != null && camaraJugador.isActiveAndEnabled &&
            movimientoJugador != null && movimientoJugador.isActiveAndEnabled &&
            EstaMirandoTelefono();

        if (mensajeTelefono != null)
        {
            mensajeTelefono.text = puedeContestar ? "[E] Contestar" : "";
        }

        if (puedeContestar && PulsoE())
        {
            contestado = true;

            if (mensajeTelefono != null)
            {
                mensajeTelefono.text = "";
            }

            StartCoroutine(ReproducirLlamada());
        }
    }

    private bool EstaMirandoTelefono()
    {
        Ray mira = camaraJugador.ViewportPointToRay(
            new Vector3(0.5f, 0.5f, 0f));

        if (!Physics.Raycast(mira, out RaycastHit impacto, alcance,
                Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore))
        {
            return false;
        }

        Transform objetoMirado = impacto.collider.transform;
        return objetoMirado == transform || objetoMirado.IsChildOf(transform);
    }

    private IEnumerator ReproducirLlamada()
    {
        timbre.Stop();
        timbre.loop = false;

        if (vozTelefono != null)
        {
            timbre.PlayOneShot(vozTelefono);
        }

        yield return new WaitForSeconds(2f);
        timbre.Stop();

        subtitulos?.Mostrar("...");
        yield return new WaitForSeconds(2f);

        if (vozGrabada != null)
        {
            timbre.PlayOneShot(vozGrabada);
        }

        if (soundtrackTension != null && soundtrackTension != timbre)
        {
            soundtrackTension.loop = true;
            soundtrackTension.Play();
        }

        subtitulos?.Mostrar("La muerte viene.");
        yield return new WaitForSeconds(2f);

        subtitulos?.Mostrar("¡La muerte viene!");
        yield return new WaitForSeconds(2f);

        subtitulos?.Mostrar("Él está aquí…");
        yield return new WaitForSeconds(2f);

        subtitulos?.Mostrar("¡Él está aquí!");
        yield return new WaitForSeconds(2f);

        yield return new WaitWhile(() => timbre.isPlaying);
        yield return new WaitForSeconds(2f);

        if (fuenteRisaBon != null && risaBon != null)
        {
            fuenteRisaBon.PlayOneShot(risaBon);
            yield return null;
            yield return new WaitWhile(() => fuenteRisaBon.isPlaying);
        }

        alTerminarRisa?.Invoke();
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