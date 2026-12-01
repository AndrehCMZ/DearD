using TMPro;
using UnityEngine;

#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

public class InteraccionJugador : MonoBehaviour
{
    [SerializeField] private TMP_Text mensajeInteraccion;
    [SerializeField] private GameObject linternaMesa;
    [SerializeField] private LinternaJugador linternaJugador;
    [SerializeField] private float alcance = 2.5f;

    private void Update()
    {
        bool mirandoLinterna = EstaMirandoLinterna();

        mensajeInteraccion.text = mirandoLinterna
            ? "[E] Recoger linterna"
            : "";

        if (mirandoLinterna && PulsoE())
        {
            linternaJugador.Recoger();
            linternaMesa.SetActive(false);
            mensajeInteraccion.text = "";
        }
    }

    private bool EstaMirandoLinterna()
    {
        if (!linternaMesa.activeInHierarchy ||
            !Physics.Raycast(transform.position, transform.forward,
                out RaycastHit impacto, alcance))
        {
            return false;
        }

        Transform objetoMirado = impacto.collider.transform;
        return objetoMirado == linternaMesa.transform ||
            objetoMirado.IsChildOf(linternaMesa.transform);
    }

    private bool PulsoE()
    {
#if ENABLE_INPUT_SYSTEM
        return Keyboard.current?.eKey.wasPressedThisFrame == true;
#else
        return Input.GetKeyDown(KeyCode.E);
#endif
    }
}