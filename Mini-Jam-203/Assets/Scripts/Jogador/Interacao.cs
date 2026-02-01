using UnityEngine;
using UnityEngine.InputSystem;

public class Interacao : MonoBehaviour
{
    [SerializeField] private float distanciaInteracao;
    [SerializeField] private Transform cameraTransform;
    [SerializeField] private GameObject indicador;
    [SerializeField] private LayerMask layers;
    
    private PlayerInput _playerInput;
    private InputAction _interacaoAction;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _playerInput = GetComponent<PlayerInput>();
        _interacaoAction = _playerInput.actions["Interacao"];
        _interacaoAction.performed += OnInteract;
    }

    // Update is called once per frame
    void Update()
    {
        Ray ray = new Ray(cameraTransform.position, cameraTransform.forward);
        RaycastHit hit;
        
        if (Physics.Raycast(ray, out hit, distanciaInteracao, layers))
        {
            IInteractable interactable = hit.collider.GetComponent<IInteractable>();
            
            if (interactable != null)
            {
                indicador.SetActive(true);
                return;
            }
        }
        
        indicador.SetActive(false);
    }

    public void OnInteract(InputAction.CallbackContext context)
    {
        Ray ray = new Ray(cameraTransform.position, cameraTransform.forward);
        RaycastHit hit;
        
        if (Physics.Raycast(ray, out hit, distanciaInteracao, layers))
        {
            IInteractable interactable = hit.collider.GetComponent<IInteractable>();
            
            if (interactable != null)
            {
                interactable.Interact();
            }
        }
    }
    
    void OnDrawGizmos()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawRay(cameraTransform.position, cameraTransform.forward * distanciaInteracao);
    }
}
