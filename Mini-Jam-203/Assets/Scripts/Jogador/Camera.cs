using UnityEngine;
using UnityEngine.InputSystem;

public class Camera : MonoBehaviour
{
    [Header("Camera basica")]
    [SerializeField] private float sensibilidade;
    [SerializeField] private Transform cameraTransform;
    
    [Header("Olhada de quina")]
    [SerializeField] private float angulo;
    [SerializeField] private float offset;
    [SerializeField] private float velocidade;
    
    private PlayerInput _playerInput;
    private InputAction _lookAction;
    private InputAction _olharEsquedaAction;
    private InputAction _olharDireitaAction;
    private float _rotacaoAcomulada;
    private float _anguloAtual;
    
    private Quaternion _rotacaoInicial;
    private Vector3 _posicaoInicial;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _playerInput = GetComponent<PlayerInput>();
        _lookAction = _playerInput.actions["Visao"];
        _olharEsquedaAction = _playerInput.actions["OlharEsquerda"];
        _olharDireitaAction = _playerInput.actions["OlharDireita"];
        
        _posicaoInicial = cameraTransform.localPosition;
        _rotacaoInicial = cameraTransform.localRotation;
        
        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Locked;
    }

    // Update is called once per frame
    void Update()
    {
        Vector2 input = _lookAction.ReadValue<Vector2>();
        
        float mouseX = input.x * sensibilidade;
        float mouseY = input.y * sensibilidade;
        
        _rotacaoAcomulada -= mouseY;
        _rotacaoAcomulada = Mathf.Clamp(_rotacaoAcomulada, -90f, 90f);

        AplicarAngulo();
        
        float leanZ = _anguloAtual * -angulo;
        cameraTransform.localRotation = Quaternion.Euler(_rotacaoAcomulada, 0f, leanZ);
        
        transform.Rotate(Vector3.up * mouseX);
    }
    
    void AplicarAngulo()
    {
        float leanAlvo = 0f;
        
        if (_olharEsquedaAction.IsPressed())
        {
            leanAlvo = -1f;
        }
        else if (_olharDireitaAction.IsPressed())
        {
            leanAlvo = 1f;
        }

        _anguloAtual = Mathf.Lerp(_anguloAtual, leanAlvo, Time.deltaTime * velocidade);
        
        Vector3 novaPosicao = _posicaoInicial;
        novaPosicao.x += _anguloAtual * offset;
        cameraTransform.localPosition = novaPosicao;
    }
}
