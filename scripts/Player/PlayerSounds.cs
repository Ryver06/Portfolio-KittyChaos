using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerSounds : MonoBehaviour
{
    public AudioSource audioSource;
    
    #region audio clip
    
    [Header("Punching Sounds")] 
    public AudioClip[] punchingSounds;

    [Header("Walking Sound")] 
    public AudioClip[] walkingSound;
    
    [Header("Jumping Sound")] 
    public AudioClip[] jumpingSound;
     
    [Header("Landing Sound")] 
    public AudioClip[] landingSound;
    
    #endregion

    #region Auiod Methods
    
    public void AnimEvent_PlayerPunch()
    {
        PlayRandomSound(punchingSounds);
    }

    public void AnimEvent_PlayerWalk()
    {
        PlayRandomSound(walkingSound);
    }
    
    public void AnimEvent_PlayerJump()
    {
        PlayRandomSound(jumpingSound);
    }
    
    public void AnimEvent_PlayerLand()
    {
        PlayRandomSound(landingSound);
    }
    #endregion
    
    
    ///Plays a random sound between 0 and the length of the Array
    void PlayRandomSound(AudioClip[] audioClips)
    {
        int index = Random.Range(0, audioClips.Length);
        audioSource.PlayOneShot(audioClips[index]);
    }
}
