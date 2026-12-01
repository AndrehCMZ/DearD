using UnityEngine;

#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

public class LinternaJugador : MonoBehaviour
{
    [SerializeField] private GameObject linternaMesa;
    [SerializeField] private Light whiteLight;
    [SerializeField] private MostrarMensajes avisos;
    [SerializeField] private float alcance = 2.5f;
    

    private bool tieneLinterna;
    private bool yaLaEncendio;
    public bool TieneLinterna => tieneLinterna;
    public bool EstaEncendida => whiteLight != null && whiteLight.isActiveAndEnabled;

    private void Awake()
    {
        whiteLight.enabled = false;
    }

    private void Update()
    {
#if ENABLE_INPUT_SYSTEM
        var teclado = Keyboard.current;
        bool pulsoE = teclado?.eKey.wasPressedThisFrame == true;
        bool pulsoF = teclado?.fKey.wasPressedThisFrame == true;
#else
        bool pulsoE = Input.GetKeyDown(KeyCode.E);
        bool pulsoF = Input.GetKeyDown(KeyCode.F);
#endif
        if (pulsoF && tieneLinterna)
        {
            whiteLight.enabled = !whiteLight.enabled;
            yaLaEncendio = true;
        }
    }

    public void Recoger()
{
    tieneLinterna = true;

    avisos.Mostrar("> Linterna Obtenida", "F para activar la linterna",
        () => yaLaEncendio);
}
}