using UnityEngine;
using TMPro;
using System.Collections;

public class LevelTitle : MonoBehaviour
{
    public TextMeshProUGUI textoNivel;
    public float tiempoVisible = 2f;

    void Start()
    {
        StartCoroutine(MostrarTitulo());
    }

    IEnumerator MostrarTitulo()
    {
        textoNivel.gameObject.SetActive(true);

        yield return new WaitForSeconds(tiempoVisible);

        textoNivel.gameObject.SetActive(false);
    }
}