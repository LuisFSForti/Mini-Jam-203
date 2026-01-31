using UnityEngine;

public class BombaDAgua : MonoBehaviour, IInteractable
{
    [SerializeField] private GameRule gameRule;
    
    public void Interact()
    {
        gameRule.Progresso();
        enabled = false;
    }
}
