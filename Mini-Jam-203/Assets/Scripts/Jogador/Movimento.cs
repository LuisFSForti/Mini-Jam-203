using System;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class Movimento : MonoBehaviour
{
    [Header("Andar lento")]
    [SerializeField] private float velocidadeLento;
    [SerializeField] private float somEmitidoLentol;
    [Header("Andar normal")]
    [SerializeField] private float velocidadeNormal;
    [SerializeField] private float somEmitidoNormal;
    [Header("Andar rapido")]
    [SerializeField] private float velocidadeRapido;
    [SerializeField] private float somEmitidoRapido;
    
    [Header("Apenas olhe")]
    [SerializeField]private float somSendoEmitido;
    private Rigidbody rb;
    private PlayerInput playerInput;
    private InputAction moveAction;
    private InputAction walkSlowAction;
    private InputAction walkFastAction;
    
    void Start()
    {
        rb = GetComponent<Rigidbody>();
        
        playerInput = GetComponent<PlayerInput>();
        moveAction = playerInput.actions["Move"];
        walkSlowAction = playerInput.actions["MoverLento"];
        walkFastAction = playerInput.actions["MoverRapido"];
    }
    
    void Update()
    {
        Vector2 input = moveAction.ReadValue<Vector2>();
        
        Vector3 direcao = transform.forward * input.y + transform.right * input.x;
        
        if (direcao.magnitude > 1f)
            direcao.Normalize();
        
        rb.linearVelocity = new Vector3(direcao.x, rb.linearVelocity.y, direcao.z) * VelocidadeAtual() * this.transform.localScale.y;
    }

    float VelocidadeAtual()
    {
        switch (walkSlowAction.IsPressed(), walkFastAction.IsPressed())
        {
            case (false, false):
                somSendoEmitido = somEmitidoNormal;
                return velocidadeNormal;
            case (true, false):
                somSendoEmitido = somEmitidoLentol;
                return velocidadeLento;
            case (false, true):
                somSendoEmitido = somEmitidoRapido;
                return velocidadeRapido;
            case (true, true):
                somSendoEmitido = somEmitidoNormal;
                return velocidadeNormal;
        }
    }

    void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, somSendoEmitido);
    }

    private void OnCollisionEnter(Collision other)
    {
        if (other.gameObject.CompareTag("Guarda"))
        {
            Cursor.visible = true;
            Cursor.lockState = CursorLockMode.None;
            SceneManager.LoadScene("Pego");
        }
    }
}
