using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Ending : MonoBehaviour
{
    [Header("Finish line")]
    public GameObject Ending1;
    public GameObject Ending2;
    public GameObject Ending3;
    public GameObject canvas;
    public TreatManager tm;
    
    //checks the number of the treatCount and activates the corrects Ending
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            if (tm.treatCount < 9)
            {
                Ending1.SetActive(true);
                
            }

            if (tm.treatCount >= 10 && tm.treatCount < 20)
            {
                Ending2.SetActive(true);
            }

            if (tm.treatCount > 19)
            {
                Ending3.SetActive(true);
            }
            canvas.SetActive(false);
            Time.timeScale = 0f;
   
        }
    }
}
