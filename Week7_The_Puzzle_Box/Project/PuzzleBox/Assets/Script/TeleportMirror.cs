using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.ProBuilder.Shapes;
using static UnityEngine.GraphicsBuffer;

public class TeleportMirror : MonoBehaviour
{

    public GameObject Mirror;

    

    private void Start()
    {

        GameObject[] Teleports = GameObject.FindGameObjectsWithTag("Teleports");
    }


    void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag == "Player")
        {
            var characterController = other.GetComponent<CharacterController>();
            characterController.Move(Mirror.transform.position - characterController.transform.position);

            
        }
    }
}
