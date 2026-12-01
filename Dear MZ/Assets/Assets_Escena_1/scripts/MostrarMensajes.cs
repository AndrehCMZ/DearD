using System;
using System.Collections;
using TMPro;
using UnityEngine;

public class MostrarMensajes : MonoBehaviour
{
    [SerializeField] private TMP_Text texto;

    private Coroutine avisoActual;

    private void Awake()
    {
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
        avisoActual = StartCoroutine(Reproducir(aviso, indicacion, indicacionCompletada));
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
        float inicio = texto.alpha;

        for (float tiempo = 0f; tiempo < duracion; tiempo += Time.deltaTime)
        {
            texto.alpha = Mathf.Lerp(inicio, destino, tiempo / duracion);
            yield return null;
        }

        texto.alpha = destino;
    }
}
