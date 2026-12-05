using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Serialization;

public class BreakingObject : MonoBehaviour
{
    [FormerlySerializedAs("objCollider")] public Collider2D breakableObjCollider;
    public UnityEvent onBreak;

    // grabs the collider of the breakable object
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Breakable Object"))
        {
            breakableObjCollider = other;
        }
    }

    //if player walks away from the object, the collider gets removed from the script so that it cant be turned off from a distance
    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Breakable Object"))
        {
            breakableObjCollider = null;
        }
    }

    
    
    //turns the collider off and gets back turned on in the AnimatingObjects script
    public void Breaking()
    {
        if (breakableObjCollider == null) return;

        Debug.Log("isBreaking");
        breakableObjCollider.GetComponent<AnimatingObject>().FallingDown();
        onBreak.Invoke();
        breakableObjCollider = null;
    }

    
}
