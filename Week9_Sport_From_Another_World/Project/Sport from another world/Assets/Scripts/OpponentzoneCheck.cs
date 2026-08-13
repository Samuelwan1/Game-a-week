using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class OpponentzoneCheck : MonoBehaviour
{
    public bool in_zone;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("ball"))
        {
            in_zone = true;
        }
    }
    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("ball"))
        {
            in_zone = false;
        }
    }
}
