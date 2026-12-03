using System.Collections;
using TMPro;
using UnityEngine;

[RequireComponent(typeof(TextMeshProUGUI))]
public class MostrarObjetivo : MonoBehaviour
{
    private TextMeshProUGUI texto;
    private TMP_FontAsset fuenteBase;
    private Coroutine animacion;

    private void Awake()
    {
        texto = GetComponent<TextMeshProUGUI>();
        fuenteBase = texto.font;
        texto.alpha = 0f;
    }

    public void Mostrar(string mensaje, TMP_FontAsset fuente, float duracion)
    {
        if (animacion != null)
        {
            StopCoroutine(animacion);
        }

        texto.font = fuente != null ? fuente : fuenteBase;
        texto.text = mensaje;
        texto.alpha = 0f;
        animacion = StartCoroutine(Animar(duracion));
    }

    private IEnumerator Animar(float duracion)
    {
        yield return Fundir(1f, 0.3f);
        yield return new WaitForSeconds(duracion);
        yield return Fundir(0f, 0.5f);

        texto.text = "";
        animacion = null;
    }

    private IEnumerator Fundir(float destino, float segundos)
    {
        float inicio = texto.alpha;

        for (float tiempo = 0f; tiempo < segundos; tiempo += Time.deltaTime)
        {
            texto.alpha = Mathf.Lerp(inicio, destino, tiempo / segundos);
            yield return null;
        }

        texto.alpha = destino;
    }
}