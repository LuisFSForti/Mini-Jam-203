using UnityEngine;
using UnityEngine.InputSystem;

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
        
        rb.linearVelocity = new Vector3(direcao.x, rb.linearVelocity.y, direcao.z) * VelocidadeAtual();
    }

    float VelocidadeAtual()
    {
        switch (walkSlowAction.IsPressed(), walkFastAction.IsPressed())
        {
            case (false, false):
                return velocidadeNormal;
            case (true, false):
                return velocidadeLento;
            case (false, true):
                return velocidadeRapido;
            case (true, true):
                return velocidadeNormal;
        }
    }
}
