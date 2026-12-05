using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class TreatManager : MonoBehaviour
{
   public int treatCount;
   public TMP_Text treatText;

   
   // checks at the start of each room, how many treats have been collected and puts them into the treatCount
   private void Start()
   {
      if (PlayerPrefs.HasKey("treatKey"))
      {
         treatCount = PlayerPrefs.GetInt("treatKey");
      }
   }

   // sets the treatCount into a string so that it can be shown on the screen
   private void Update()
   {
      treatText.text = treatCount.ToString();
      SetInt("treatKey", treatCount);
    
   }
   
   
   public void SetInt(string KeyName, int Value)
   {
      PlayerPrefs.SetInt(KeyName, Value);
      PlayerPrefs.Save();
   }
   
  
}
