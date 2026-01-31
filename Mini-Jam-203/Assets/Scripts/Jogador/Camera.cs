using UnityEngine;
using UnityEngine.InputSystem;

public class Camera : MonoBehaviour
{
    [SerializeField] private float sensibilidade;
    [SerializeField] private Transform cameraTransform;
    
    private PlayerInput _playerInput;
    private InputAction _lookAction;
    private float _rotacaoAcomulada;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _playerInput = GetComponent<PlayerInput>();
        _lookAction = _playerInput.actions["Visao"];
        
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
        cameraTransform.localRotation = Quaternion.Euler(_rotacaoAcomulada, 0f, 0f);
        
        transform.Rotate(Vector3.up * mouseX);
    }
}
