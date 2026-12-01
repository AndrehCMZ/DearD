using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class ParpadeoIntro : MonoBehaviour
{
    [SerializeField] private Image pantallaNegra;

    private IEnumerator Start()
    {
        PonerOpacidad(1f);
        yield return new WaitForSeconds(0.25f);
        yield return Fundir(0f, 0.45f);

        yield return new WaitForSeconds(0.35f);
        yield return Fundir(1f, 0.08f);
        yield return Fundir(0f, 0.14f);

        yield return new WaitForSeconds(0.4f);
        yield return Fundir(1f, 0.08f);
        yield return Fundir(0f, 0.2f);
    }

    public IEnumerator Fundir(float destino, float duracion)
    {
        float inicio = pantallaNegra.color.a;

        for (float tiempo = 0f; tiempo < duracion; tiempo += Time.deltaTime)
        {
            PonerOpacidad(Mathf.Lerp(inicio, destino, tiempo / duracion));
            yield return null;
        }

        PonerOpacidad(destino);
    }

    private void PonerOpacidad(float opacidad)
    {
        Color color = pantallaNegra.color;
        color.a = opacidad;
        pantallaNegra.color = color;
    }

    private void OnDisable()
    {
        if (pantallaNegra != null)
        {
            PonerOpacidad(0f);
        }
    }
}