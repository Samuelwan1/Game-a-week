using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class barrierScript : MonoBehaviour
{
    private void Start()
    {
        GameObject ball = GameObject.FindGameObjectWithTag("ball");
        Physics.IgnoreCollision(ball.GetComponent<Collider>(), GetComponent<Collider>());
    }
}
