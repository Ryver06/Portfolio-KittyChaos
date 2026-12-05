using UnityEngine;

public class CollectingTreats : MonoBehaviour
{
    public TreatManager tm;
    public string playerPrefKey;
    public bool showWithoutKey;
    
    //turns the treat off and adds +1 to the treat counter
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            gameObject.SetActive(false);
            tm.treatCount++;
            SetInt(playerPrefKey, 2);
        }
       
    }
    
    
    void Start()
    {
        
        
        
        if (PlayerPrefs.HasKey(playerPrefKey))
        {
            print($"Has Key {PlayerPrefs.GetInt(playerPrefKey)}");

            gameObject.SetActive(PlayerPrefs.GetInt(playerPrefKey) == 1);
        }
        else
        {
            gameObject.SetActive(showWithoutKey);
        }
        
    }

    
   
    public void SetInt(string KeyName, int value)
    {
        PlayerPrefs.SetInt(KeyName, value);
        PlayerPrefs.Save();
    }

    public void SetInt(int value)
    {
        PlayerPrefs.SetInt(playerPrefKey, value);
        PlayerPrefs.Save();
    }

  
}
