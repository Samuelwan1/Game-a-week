using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Movement2D : MonoBehaviour
{
    public float movespeed;
    public Rigidbody2D rb2d;
    private Vector2 moveInput;

    public Animator anim;
    public GameObject dialoguepanel;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {

        if (dialoguepanel.activeInHierarchy)
        {
            
        }
        else
        {
            moveInput.x = Input.GetAxisRaw("Horizontal");
            moveInput.y = Input.GetAxisRaw("Vertical");

            moveInput.Normalize();

            rb2d.velocity = moveInput * movespeed;
        }
    }
}
