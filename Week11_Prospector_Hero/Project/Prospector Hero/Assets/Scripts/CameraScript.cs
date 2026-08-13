using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraScript : MonoBehaviour
{

    private Vector3 offset = new Vector3(0f, 0f, -10f);
    private float smoothTIme = 0.25f;
    private Vector3 velocity = Vector3.zero;

    int orthosize;

    [SerializeField] private Transform target;

    // Start is called before the first frame update
    void Start()
    {
        //orthosize = PlayerPrefs.GetInt("cameraDist") + 5;
        transform.GetComponent<Camera>().orthographicSize = PlayerPrefs.GetInt("cameraDist") + 5; 
    }

    // Update is called once per frame
    void Update()
    {
        target = GameObject.FindGameObjectWithTag("Player").transform;

        Vector3 targetPosition = target.position + offset;
        transform.position = Vector3.SmoothDamp(transform.position, targetPosition, ref velocity, smoothTIme);
    }
}
