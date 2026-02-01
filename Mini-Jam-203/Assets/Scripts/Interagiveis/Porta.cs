using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Porta : MonoBehaviour, IInteractable
{
    [Header("Configuração")]
    [SerializeField] private List<HingeJoint> dobradicas;
    [SerializeField] private List<float> angulosAbertura; // Ângulo alvo para cada porta
    [SerializeField] private float forcaMola = 10f;
    [SerializeField] private float damperMola = 3f;
    [SerializeField] private AudioClip openClip;
    [SerializeField] private AudioClip closingClip;
    [SerializeField] private AudioSource audioSource;
    
    private bool estaAberta = false;

    void Start()
    {
        audioSource = GetComponent<AudioSource>();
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

        if (estaAberta)
        {
            audioSource.clip = openClip;
        }
        else
        {
            audioSource.clip = closingClip;
        }
        audioSource.Play();
        
        for (int i = 0; i < dobradicas.Count; i++)
        {
            if (dobradicas[i] != null)
            {
                // Definir novo alvo: ângulo de abertura ou 0 (fechada)
                float anguloAlvo = estaAberta ? angulosAbertura[i] : 0f;
                
                // Aplicar ao spring
                JointSpring spring = dobradicas[i].spring;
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
