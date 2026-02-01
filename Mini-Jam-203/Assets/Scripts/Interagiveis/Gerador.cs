using System;
using UnityEngine;

public class Gerador : MonoBehaviour, IInteractable
{
    [SerializeField] private GameRule gameRule;
    [SerializeField] private AudioClip loopNormalAudio;
    [SerializeField] private AudioClip loopBrokenAudio;
    [SerializeField] private AudioClip turnAudio;
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioSource audioSourceTroca;

    private void Start()
    {
        audioSource.clip = loopNormalAudio;
        audioSource.loop = true;

        audioSourceTroca.loop = false;
        audioSourceTroca.clip = turnAudio;

        audioSource.Play();
    }

    public void Interact()
    {
        audioSourceTroca.Play();

        audioSource.Stop();
        audioSource.loop = true;
        audioSource.clip = loopBrokenAudio;
        audioSource.PlayScheduled(AudioSettings.dspTime + turnAudio.length);
            
        gameRule.Progresso();
        Destroy(this);
    }
}
