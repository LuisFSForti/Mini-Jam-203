using System;
using UnityEngine;

public class BombaDAgua : MonoBehaviour, IInteractable
{
    [SerializeField] private GameRule gameRule;
    [SerializeField] private AudioClip loopAudio;
    [SerializeField] private AudioClip turnOffAudio;
    private AudioSource audioSource;
    
    public void Start()
    {
        audioSource = GetComponent<AudioSource>();
        audioSource.clip = loopAudio;
        audioSource.loop = true;
        audioSource.Play();
    }

    public void Interact()
    {
        audioSource.clip = turnOffAudio;
        audioSource.loop = false;
        audioSource.Play();
        gameRule.Progresso();
        Destroy(this);
    }
}
