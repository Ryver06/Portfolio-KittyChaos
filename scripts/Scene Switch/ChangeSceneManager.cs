using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ChangeSceneManager : MonoBehaviour
{
    public int sceneChangeId;

    private void OnEnable()
    {
        DontDestroyOnLoad(this);
    }

    public void SetSceneId(int id)
    {
        sceneChangeId = id;
    }
}
