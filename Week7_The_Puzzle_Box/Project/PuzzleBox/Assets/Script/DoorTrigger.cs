using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DoorTrigger : MonoBehaviour
{

    [SerializeField] GameObject Door;

    bool doorOpened = false;

    void OnTriggerEnter(Collider other)
    {
        if (!doorOpened)
        {
            doorOpened = true;
            Door.transform.position = new Vector3(Door.transform.position.x, Door.transform.position.y + 12, Door.transform.position.z);
        }    
    }
}
