using UnityEngine;

public class Gerador : MonoBehaviour, IInteractable
{
    [SerializeField] private GameRule gameRule;
    
    public void Interact()
    {
        gameRule.Progresso();
        enabled = false;
    }
}
