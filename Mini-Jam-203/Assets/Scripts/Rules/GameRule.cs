using System.Collections;
using TMPro;
using UnityEngine;
using System.Collections.Generic;
using UnityEngine.SceneManagement;

public class GameRule : MonoBehaviour
{
    [SerializeField] private float temperaturaInicial;
    [SerializeField] private float temperaturaDelta;
    [SerializeField] private float temperaturaFinal;
    private float temperaturaAtual;
    [SerializeField] private float velocidadeTemperatura;
    [SerializeField] private TMP_Text temperaturaText;
    [SerializeField] private List<Color> colors;
    private int _count = 0;

    [SerializeField] private GameObject endingCollider;
    [SerializeField] private GameObject endingText;

    void Start()
    {
        temperaturaAtual = temperaturaInicial;
        temperaturaText.color = colors[0];
        StartCoroutine(Cores());
        StartCoroutine(VariarTemperatura());
    }

    void Update()
    {
        temperaturaText.text = $"Server temperature: {temperaturaAtual.ToString("F1")}\u00b0C";
    }
    
    public void Progresso()
    {
        Debug.Log("Progreso");
        temperaturaInicial += temperaturaDelta;
        StartCoroutine(AumentarTemperatura(temperaturaInicial));
        _count++;
        if (_count == 3)
        {
            UltimaInteracao();
        }
    }

    public void UltimaInteracao()
    {
        endingCollider.SetActive(true);
        endingText.SetActive(true);
        StartCoroutine(AumentarTemperatura(temperaturaFinal + 1));
        StartCoroutine(TemperaturaDeDerrota());
    }

    private IEnumerator TemperaturaDeDerrota()
    {
        yield return new WaitUntil(() => temperaturaAtual >= temperaturaFinal);
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;
        SceneManager.LoadScene("Derrota");
    }
    
    private IEnumerator AumentarTemperatura(float newTemperatura)
    {
        while (temperaturaAtual < newTemperatura)
        {
            temperaturaAtual++;
            yield return new WaitForSeconds(velocidadeTemperatura);
        }
    }

    private IEnumerator PiscarTexto()
    {
        while (true)
        {
            temperaturaText.gameObject.SetActive(false);
            yield return new WaitForSeconds(0.1f);
            temperaturaText.gameObject.SetActive(true);
            yield return new WaitForSeconds(0.2f);
        }
    }

    private IEnumerator Cores()
    {
        yield return new WaitUntil(() => temperaturaAtual >= 74f);
        temperaturaText.color = colors[1];
        yield return new WaitUntil(() => temperaturaAtual >= 89f);
        temperaturaText.color = colors[2];
        yield return new WaitUntil(() => temperaturaAtual >= 104f);
        temperaturaText.color = colors[3];
        StartCoroutine(PiscarTexto());
    }
    
    private IEnumerator VariarTemperatura()
    {
        while (true)
        {
            yield return new WaitForSeconds(3f);
            temperaturaAtual += Random.Range(0, 4)/10f;
            yield return new WaitForSeconds(3f);
            temperaturaAtual -= Random.Range(0, 4)/10f;
        }
    }
}
