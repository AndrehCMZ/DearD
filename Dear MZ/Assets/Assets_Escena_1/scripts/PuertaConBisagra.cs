using UnityEngine;

[RequireComponent(typeof(Rigidbody), typeof(HingeJoint))]
public class PuertaConBisagra : MonoBehaviour
{
    [SerializeField] private Transform centroDelPaso;
    [SerializeField] private float anguloAbierta = 90f;
    [SerializeField] private float distanciaDeCruce = 0.8f;
    [SerializeField] private float segundosAperturaIntro = 2f;

    private Rigidbody cuerpo;
    private HingeJoint bisagra;
    private Transform jugador;
    private float ladoInicial;
    private float cerrarEn = -1f;
    private bool cerrando;
    private bool abiertaPorIntro;
    private float anguloObjetivoIntro;
    private Vector3 pivoteIntro;
    private Vector3 ejeIntro;
    private Vector3 posicionCerradaIntro;
    private Quaternion rotacionCerradaIntro;

    public bool PuedeAbrir => jugador == null && !abiertaPorIntro;

    private void Awake()
    {
        cuerpo = GetComponent<Rigidbody>();
        bisagra = GetComponent<HingeJoint>();
        cuerpo.isKinematic = true;
    }

    public void AbrirPorIntro()
{
    if (!PuedeAbrir)
    {
        return;
    }

    abiertaPorIntro = true;
    anguloObjetivoIntro = 0f;

    cuerpo.isKinematic = true;
    bisagra.useSpring = false;
    bisagra.useMotor = false;

    pivoteIntro = transform.TransformPoint(bisagra.anchor);
    ejeIntro = transform.TransformDirection(bisagra.axis).normalized;
    posicionCerradaIntro = cuerpo.position;
    rotacionCerradaIntro = cuerpo.rotation;
}

    public void Abrir(Transform quienAbre)
    {
        if (!PuedeAbrir || centroDelPaso == null || quienAbre == null)
        {
            return;
        }

        jugador = quienAbre;
        ladoInicial = DistanciaAlPaso() >= 0f ? 1f : -1f;
        IniciarApertura();
    }

    private void IniciarApertura()
    {
        ConfigurarResorte(anguloAbierta);
        cuerpo.isKinematic = false;
        cuerpo.WakeUp();
    }

   private void FixedUpdate()
{
    if (abiertaPorIntro)
{
    if (anguloObjetivoIntro == anguloAbierta)
    {
        return;
    }

    float velocidad = Mathf.Abs(anguloAbierta)
        / Mathf.Max(0.1f, segundosAperturaIntro);

    anguloObjetivoIntro = Mathf.MoveTowards(
        anguloObjetivoIntro,
        anguloAbierta,
        velocidad * Time.fixedDeltaTime);

    Quaternion giro = Quaternion.AngleAxis(anguloObjetivoIntro, ejeIntro);

    cuerpo.MovePosition(
        pivoteIntro + giro * (posicionCerradaIntro - pivoteIntro));

    cuerpo.MoveRotation(giro * rotacionCerradaIntro);
    return;
}

    if (jugador == null)
    {
        return;
    }

    if (DistanciaAlPaso() * ladoInicial > -distanciaDeCruce)
    {
        cerrarEn = -1f;

        if (cerrando)
        {
            cerrando = false;
            ConfigurarResorte(anguloAbierta);
        }

        return;
    }

    if (cerrarEn < 0f)
    {
        cerrarEn = Time.time + 4f;
    }

    if (!cerrando && Time.time >= cerrarEn)
    {
        cerrando = true;
        ConfigurarResorte(0f);
    }

    if (cerrando && LlegoAlAngulo(0f))
    {
        cuerpo.isKinematic = true;
        jugador = null;
        cerrarEn = -1f;
        cerrando = false;
    }
}

    private bool LlegoAlAngulo(float angulo)
    {
        return Mathf.Abs(Mathf.DeltaAngle(bisagra.angle, angulo)) < 0.5f
            && Mathf.Abs(bisagra.velocity) < 2f;
    }

    private void ConfigurarResorte(float angulo)
    {
        JointSpring resorte = bisagra.spring;
        resorte.spring = 100f;
        resorte.damper = 15f;
        resorte.targetPosition = angulo;

        bisagra.useMotor = false;
        bisagra.spring = resorte;
        bisagra.useSpring = true;
    }

    private float DistanciaAlPaso()
    {
        return Vector3.Dot(
            jugador.position - centroDelPaso.position,
            centroDelPaso.forward);
    }
}