using TMPro;
using UnityEngine;
using System.Collections.Generic;

public class GameRule : MonoBehaviour
{
    [SerializeField] private int temperaturaInicial;
    [SerializeField] private int temperaturaDelta;
    [SerializeField] private TMP_Text temperaturaText;
    [SerializeField] private List<Color> colors;

    void Start()
    {
        temperaturaText.text = $"Temperatura dos servidores: {temperaturaInicial.ToString()}\u00b0C";
        temperaturaText.color = colors[0];
    }
    
    public void Progresso()
    {
        temperaturaInicial += temperaturaDelta;
        temperaturaText.text = $"Temperatura dos servidores: {temperaturaInicial.ToString()}\u00b0C";
        temperaturaText.color = colors[colors.IndexOf(temperaturaText.color) + 1];
    }
}
