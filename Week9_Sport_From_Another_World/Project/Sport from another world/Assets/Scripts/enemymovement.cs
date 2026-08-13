using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class enemymovement : MonoBehaviour
{
    GameObject ball;

    OpponentzoneCheck zoneCheck;


    private void Start()
    {
        ball = GameObject.FindGameObjectWithTag("ball");
        zoneCheck = GameObject.FindGameObjectWithTag("Opponentzone").GetComponent<OpponentzoneCheck>();
    }

    void Update()
    {
        if (zoneCheck.in_zone)
        {
            Vector3 targetloc = new Vector3 (ball.transform.position.x, gameObject.transform.position.y, ball.transform.position.z);
            transform.position = Vector3.MoveTowards(gameObject.transform.position, targetloc, 0.5f);
            
        }
    }
}
