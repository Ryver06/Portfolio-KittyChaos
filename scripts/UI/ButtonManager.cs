using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Serialization;

public class ButtonManager : MonoBehaviour
{
    [SerializeField] GameObject pauseScreen;
    [SerializeField] GameObject controlsScreen;
    [SerializeField] GameObject menuScreen;
    
    public Animator anim;
   
    
    public void Button_NewGame()
    {
        PlayerPrefs.DeleteAll();
        FadeInLoadScene();
        SceneManager.LoadScene(2);
    }
    

    IEnumerator FadeInLoadScene()
    {
        anim.Play("FadePanel_fade_in");
        yield return new WaitForSeconds(2);
        anim.Play("FadePanel_fade_out");
       
    }

    

    public void Controls()
    {
        menuScreen.SetActive(false);
        controlsScreen.SetActive(true);
    }
    
    public void Back()
    {
        menuScreen.SetActive(true);
        controlsScreen.SetActive(false);
    }

    public void QuitGame()
    { 
        Application.Quit();
        Debug.Log("Quit");
    }

    public void Pause()
    {
        Debug.Log("Paused");
        pauseScreen.SetActive(true);
        Time.timeScale = 0f;
    }

    public void Resume()
    {
        pauseScreen.SetActive(false);
        Time.timeScale = 1f;
    }

    public void Menu()
    {
        SceneManager.LoadScene(1);
        Time.timeScale = 1f;

    }
    
    
}
