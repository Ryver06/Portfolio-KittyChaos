using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerKill : MonoBehaviour
{
    public GameObject respawnPoint;
    public AudioSource audioSource;
    public AudioClip deathSound;
    
    // plays the deathSound AudioClip and sets the player to te respawnPoint
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            audioSource.PlayOneShot(deathSound);
            other.transform.position = respawnPoint.transform.position;
        }
    }
    
    
  


}
