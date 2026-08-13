using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AbilityZone : MonoBehaviour
{

    public GameObject effect;

    public bool abilityAllowed; 

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag == "Player")
        {
            abilityAllowed = true;
            effect.SetActive(true);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.gameObject.tag == "Player")
        {
            abilityAllowed = false;
            effect.SetActive(false);
        }
    }
}
