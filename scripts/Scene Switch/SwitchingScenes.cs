using System.Collections;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;
using UnityEngine.Serialization;

public class SwitchingScenes : MonoBehaviour
{
    public static readonly int Hash_DoorOpen = Animator.StringToHash("doorOpen");
    
    public int spawnId;
    public int sceneId;
    private Collider2D doorCollider;
    public Animator anim;
    public Animator door;
    public AudioClip doorOpen;
    public AudioSource audioSource;
    public UnityEvent hints;

   
    // if the Player walks into the door, the scene gets changed and the hints in the living room get turned off
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            StartCoroutine(FadeIn());
            FindObjectOfType<ChangeSceneManager>().SetSceneId(spawnId);
            hints?.Invoke();
        }
    }
    
    
    
    IEnumerator FadeIn()
    {
        anim.Play("FadePanel_fade_in");
        audioSource.PlayOneShot(doorOpen);
        door.SetTrigger(Hash_DoorOpen);
        yield return new WaitForSeconds(1f);
        SceneManager.LoadScene(sceneId);
    }
}
