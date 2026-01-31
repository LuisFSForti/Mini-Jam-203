using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Porta : MonoBehaviour, IInteractable
{
    [Header("Portas")]
    [SerializeField] private List<Transform> portas = new List<Transform>();
    [SerializeField] private List<Vector3> angulosRotacao;
    [SerializeField] private float velocidadeAbertura = 2f;
    
    private List<Quaternion> rotacoesIniciais;
    private List<Quaternion> rotacoesAbertas;
    private bool portasAbertas = false;
    private bool emMovimento = false;
    
    void Start()
    {
        portas.Add(GetComponent<Transform>());
        rotacoesIniciais = new List<Quaternion>();
        rotacoesAbertas = new List<Quaternion>();
        
        for (int i = 0; i < portas.Count; i++)
        {
            if (portas[i] != null)
            {
                rotacoesIniciais.Add(portas[i].rotation);
                
                Quaternion rotacaoAberta = portas[i].rotation * Quaternion.Euler(angulosRotacao[i]);
                rotacoesAbertas.Add(rotacaoAberta);
            }
        }
    }
    
    public void Interact()
    {
        if (!emMovimento)
        {
            StartCoroutine(AnimarPortas());
        }
    }

    private IEnumerator AnimarPortas()
    {
        emMovimento = true;
        
        // Alternar estado
        portasAbertas = !portasAbertas;
        
        float progresso = 0f;
        
        while (progresso < 1f)
        {
            progresso += Time.deltaTime * velocidadeAbertura;
            
            for (int i = 0; i < portas.Count; i++)
            {
                if (portas[i] != null)
                {
                    Quaternion inicio = portasAbertas ? rotacoesIniciais[i] : rotacoesAbertas[i];
                    Quaternion fim = portasAbertas ? rotacoesAbertas[i] : rotacoesIniciais[i];
                    
                    portas[i].rotation = Quaternion.Lerp(inicio, fim, progresso);
                }
            }
            
            yield return null;
        }
        emMovimento = false;
    }
}
