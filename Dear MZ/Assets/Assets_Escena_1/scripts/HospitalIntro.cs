using System.Collections;
using UnityEngine;

public class HospitalIntro : MonoBehaviour
{
    [SerializeField] private GameObject jugador;

    [SerializeField] private MostrarMensajes avisos;

    [SerializeField] private GameObject mira;

    [SerializeField] private PuertaConBisagra puertaIntro;

    public void MostrarSubtitulo(string frase)
    {
        avisos.Mostrar(frase);
    }

    public void AbrirPuertaIntro()
{
    if (puertaIntro != null)
    {
        puertaIntro.AbrirPorIntro();
    }
}

    private Animator animatorIntro;
    private bool cambiandoCamara;

    private void Awake()
    {
        animatorIntro = GetComponent<Animator>();
    }

    private void Update()
    {
        if (cambiandoCamara ||
            animatorIntro.GetCurrentAnimatorStateInfo(0).normalizedTime < 1f)
        {
            return;
        }

        cambiandoCamara = true;
        StartCoroutine(CambiarConParpadeo());
    }

    private IEnumerator CambiarConParpadeo()
    {
        ParpadeoIntro parpadeo = GetComponent<ParpadeoIntro>();

        yield return parpadeo.Fundir(1f, 0.12f);

        GetComponent<Camera>().enabled = false;

        if (TryGetComponent<AudioListener>(out var audioIntro))
        {
            audioIntro.enabled = false;
        }

        jugador.SetActive(true);
        yield return null;

        yield return parpadeo.Fundir(0f, 0.18f);

        mira.SetActive(true);
        avisos.Mostrar("[WASD] Moverte");

        gameObject.SetActive(false);
    }


}