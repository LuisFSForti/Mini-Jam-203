using System;
using UnityEngine;

public class BombaDAgua : MonoBehaviour, IInteractable
{
    [SerializeField] private GameRule gameRule;
    [SerializeField] private AudioClip loopAudio;
    [SerializeField] private AudioClip turnOffAudio;
    [SerializeField] private AudioSource audioSourceLoop, audioSourceFim;
    
    public void Start()
    {
        audioSourceLoop.clip = loopAudio;
        audioSourceLoop.loop = true;

        audioSourceFim.clip = turnOffAudio;
        audioSourceFim.loop = false;

        audioSourceLoop.Play();
    }

    public void Interact()
    {
        audioSourceLoop.Stop();
        audioSourceFim.Play();
        gameRule.Progresso();
        Destroy(this);
    }
}
