using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BallBounce : MonoBehaviour
{

    [SerializeField] private float travelSpeed;
    [SerializeField] private bool useGrav, updateTravel, useVelocity;

    private Rigidbody rb;

    // Start is called before the first frame update
    void Start()
    {
        rb = GetComponent<Rigidbody>();
        rb.useGravity = useGrav;
        if (!updateTravel)
            rb.velocity = transform.forward * travelSpeed;
        
    }

    // Update is called once per frame
    void Update()
    {
        if (updateTravel)
        {
            if(useVelocity)
            {
                rb.velocity = transform.forward * travelSpeed;
            }
            else
            {
                transform.position += transform.forward * travelSpeed * Time.deltaTime;
            }
        }
    }

    public bool IsUpdatingTravel()
    {
        return updateTravel;
    }    
}
