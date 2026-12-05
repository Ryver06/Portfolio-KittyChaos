using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class GlobalLightPlayerPrefs : MonoBehaviour
{
    // this script gives the global Light a Key and turns it off when the int is set to 1
    // later on, was used on other Objects, such as the hints in the Living room or the music in the Office
    
    public string Key;
    private void Start()
    {
        if (PlayerPrefs.HasKey(Key))
        {
            gameObject.SetActive(PlayerPrefs.GetInt(Key) == 0);
        }
    }

   
    

    public void SetInt(string KeyName, int Value)
    {
        PlayerPrefs.SetInt(KeyName, Value);
        PlayerPrefs.Save();
    }
    
    public void SetInt( int Value)
    {
        PlayerPrefs.SetInt(Key, Value);
        PlayerPrefs.Save();
    }
}
