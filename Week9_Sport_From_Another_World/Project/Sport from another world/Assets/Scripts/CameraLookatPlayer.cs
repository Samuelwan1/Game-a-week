using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.GraphicsBuffer;

public class CameraLookatPlayer : MonoBehaviour
{
    public GameObject player;
    Vector3 upwards;
    // Update is called once per frame
    private void Start()
    {
        upwards = new Vector3(-15, 0, 0);
    }
    void Update()
    {
        transform.LookAt(player.transform);
    }
}
