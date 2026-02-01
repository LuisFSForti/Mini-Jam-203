using System;
using UnityEngine;

public class Gerador : MonoBehaviour, IInteractable
{
    [SerializeField] private GameRule gameRule;
    [SerializeField] private AudioClip loopNormalAudio;
    [SerializeField] private AudioClip loopBrokenAudio;
    [SerializeField] private AudioClip turnAudio;
    [SerializeField] private AudioSource audioSourceNormal;
    [SerializeField] private AudioSource audioSourceBroken;

    private void Start()
    {
        audioSourceNormal.clip = loopNormalAudio;
        audioSourceNormal.loop = true;
        audioSourceNormal.Play();
    }

    public void Interact()
    {
        audioSourceNormal.loop = false;
        audioSourceNormal.clip = turnAudio;
        audioSourceBroken.loop = true;
        audioSourceBroken.clip = loopBrokenAudio;
        audioSourceNormal.Play();
        audioSourceBroken.PlayScheduled(turnAudio.length);
            
        gameRule.Progresso();
        Destroy(this);
    }
}
