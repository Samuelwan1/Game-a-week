using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BeatScroller : MonoBehaviour
{
    public float beatTempo;

    public bool hasstarted;

    // Start is called before the first frame update
    void Start()
    {
        beatTempo = beatTempo / 30f;
    }

    // Update is called once per frame
    void Update()
    {
        if (!hasstarted)
        {
            /*if (Input.anyKeyDown) 
            {
                hasstarted = true;
            }*/
        }
        else
        {
            transform.position -= new Vector3(0f, beatTempo * Time.deltaTime, 0f);
        }
    }
}
