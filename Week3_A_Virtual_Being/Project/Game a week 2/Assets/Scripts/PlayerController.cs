using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class PlayerController : MonoBehaviour
{

    public float movespeed = 5f;
    public Transform Movepoint;

    public LayerMask Wall;

    //public Animator anim;

    // Start is called before the first frame update
    void Start()
    {
        Movepoint.parent = null;
    }

    // Update is called once per frame
    void Update()
    {
        transform.position = Vector3.MoveTowards(transform.position, Movepoint.position, movespeed * Time.deltaTime);

        if (Vector3.Distance(transform.position, Movepoint.position) <= .05f)
        {

            if (Mathf.Abs(Input.GetAxisRaw("Horizontal")) == -1f)
            {
                if (!Physics2D.OverlapCircle(Movepoint.position + new Vector3(Input.GetAxisRaw("Horizontal"), 0f, 0f), .2f, Wall))
                {
                    Movepoint.position += new Vector3(Input.GetAxisRaw("Horizontal"), 0f, 0f);
                }
            }
            if (Mathf.Abs(Input.GetAxisRaw("Vertical")) == -1f)
            {
                if (!Physics2D.OverlapCircle(Movepoint.position + new Vector3(0f, Input.GetAxisRaw("Vertical"), 0f), .2f, Wall))
                {
                    Movepoint.position += new Vector3(0f, Input.GetAxisRaw("Vertical"), 0f);
                }
            }
        }
        /*    anim.SetBool("moving", false);
        }
        else
        {
            anim.SetBool("moving", true);
        }
        */
    }
}
