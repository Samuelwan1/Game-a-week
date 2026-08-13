using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DashOrb : MonoBehaviour
{
    DashScript dash;

    void Awake()
    {
        dash = GameObject.FindGameObjectWithTag("Player").GetComponent<DashScript>();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag == "Player")
        {
            dash.DashCountIncrease();
            Destroy(gameObject);
        }
    }
}
