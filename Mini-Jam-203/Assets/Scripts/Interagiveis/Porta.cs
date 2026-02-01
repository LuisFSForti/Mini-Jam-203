using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Porta : MonoBehaviour, IInteractable
{
    [Header("Configuração")]
    [SerializeField] private List<HingeJoint> dobradicas;
    [SerializeField] private List<float> angulosAbertura; // Ângulo alvo para cada porta
    [SerializeField] private float forcaMola = 10f, forcaMolaChute;
    [SerializeField] private float damperMola = 3f;
    
    private bool estaAberta = false;

    void Start()
    {
        dobradicas.Add(GetComponent<HingeJoint>());
        // Configurar todas as dobradiças para usar Spring
        foreach (var hinge in dobradicas)
        {
            if (hinge != null)
            {
                hinge.useSpring = true;
                
                JointSpring spring = hinge.spring;
                spring.spring = forcaMola;
                spring.damper = damperMola;
                spring.targetPosition = 0f; // Começa fechada (ângulo 0)
                
                hinge.spring = spring;
            }
        }
    }

    public void Interact()
    {
        estaAberta = !estaAberta;
        
        for (int i = 0; i < dobradicas.Count; i++)
        {
            if (dobradicas[i] != null)
            {
                // Definir novo alvo: ângulo de abertura ou 0 (fechada)
                float anguloAlvo = estaAberta ? angulosAbertura[i] : 0f;
                
                // Aplicar ao spring
                JointSpring spring = dobradicas[i].spring;
                spring.spring = forcaMola;
                spring.targetPosition = anguloAlvo;
                dobradicas[i].spring = spring;
                
                // Acordar o rigidbody para garantir que a física reaja
                if (dobradicas[i].GetComponent<Rigidbody>())
                {
                    dobradicas[i].GetComponent<Rigidbody>().WakeUp();
                }
            }
        }
    }

    public void ForcarPortaAberta()
    {
        estaAberta = true;
        
        for (int i = 0; i < dobradicas.Count; i++)
        {
            if (dobradicas[i] != null)
            {
                // Definir novo alvo: ângulo de abertura ou 0 (fechada)
                float anguloAlvo = estaAberta ? angulosAbertura[i] : 0f;
                
                // Aplicar ao spring
                JointSpring spring = dobradicas[i].spring;
                spring.spring = forcaMolaChute;
                spring.targetPosition = anguloAlvo;
                dobradicas[i].spring = spring;
                
                // Acordar o rigidbody para garantir que a física reaja
                if (dobradicas[i].GetComponent<Rigidbody>())
                {
                    dobradicas[i].GetComponent<Rigidbody>().WakeUp();
                }
            }
        }
    }
}
