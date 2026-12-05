using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

public class LevelSpawnManager : MonoBehaviour
{
    private Transform player;
    public SpawnPoint[] spawnPoints;

    private void OnEnable()
    {
        player = FindObjectOfType<PlayerController>().transform;

        int roomId = FindObjectOfType<ChangeSceneManager>().sceneChangeId;
        
        for (int i = 0; i < spawnPoints.Length; i++)
        {
            if (roomId == spawnPoints[i].id)
            {
                player.position = spawnPoints[i].spawnPoint.position;
            }
        }
    }
}

[Serializable]
public class SpawnPoint
{
    public Transform spawnPoint;
    public int id;
}
