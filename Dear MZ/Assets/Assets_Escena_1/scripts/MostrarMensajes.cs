using System;
using System.Collections;
using TMPro;
using UnityEngine;

public class MostrarMensajes : MonoBehaviour
{
    [SerializeField] private TMP_Text texto;

    private Coroutine avisoActual;
    private Vector2 posicionBase;

    private void Awake()
    {
        posicionBase = texto.rectTransform.anchoredPosition;
        texto.alpha = 0f;
    }

    public void Mostrar(string aviso, string indicacion = null,
        Func<bool> indicacionCompletada = null)
    {
        if (avisoActual != null)
        {
            StopCoroutine(avisoActual);
        }

        texto.alpha = 0f;
        avisoActual = StartCoroutine(
            Reproducir(aviso, indicacion, indicacionCompletada));
    }

    private IEnumerator Reproducir(string aviso, string indicacion,
        Func<bool> indicacionCompletada)
    {
        texto.text = aviso;
        yield return Fundir(1f);
        yield return new WaitForSeconds(1.5f);
        yield return Fundir(0f);

        if (!string.IsNullOrEmpty(indicacion) &&
            indicacionCompletada?.Invoke() != true)
        {
            texto.text = indicacion;
            yield return Fundir(1f);

            float fin = Time.time + 4f;
            while (Time.time < fin && indicacionCompletada?.Invoke() != true)
            {
                yield return null;
            }

            yield return Fundir(0f);
        }

        avisoActual = null;
    }

    private IEnumerator Fundir(float destino)
    {
        const float duracion = 0.25f;
        float alphaInicial = texto.alpha;
        bool apareciendo = destino > alphaInicial;

        Vector2 posicionInicial = apareciendo
            ? posicionBase + Vector2.down * 10f
            : posicionBase;

        for (float tiempo = 0f; tiempo < duracion; tiempo += Time.deltaTime)
        {
            float avance = Mathf.SmoothStep(0f, 1f, tiempo / duracion);
            texto.alpha = Mathf.Lerp(alphaInicial, destino, avance);
            texto.rectTransform.anchoredPosition =
                Vector2.Lerp(posicionInicial, posicionBase, avance);

            yield return null;
        }

        texto.alpha = destino;
        texto.rectTransform.anchoredPosition = posicionBase;
    }
}