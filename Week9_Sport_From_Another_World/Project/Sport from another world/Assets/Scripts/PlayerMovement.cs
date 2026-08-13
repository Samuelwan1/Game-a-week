using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{

    public CharacterController controller;

    public float speed = 15f;
    public float gravity = -9.81f;
    public float jumpHeight = 3f;
    public bool doublejump;

    public Transform OnGround;
    public float groundDist = 0.4f;
    public LayerMask groundMask;

    Vector3 velocity;
    [SerializeField] bool isGrounded;

    public float offsetTime = 2f;
    public float timer = 0f;
    public GameObject hitbox;
    public GameObject slice;

    // Start is called before the first frame update
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        
        if (timer >= 0)
        {
            timer -= Time.deltaTime;
        }
        if (timer <= 0 && hitbox.activeInHierarchy)
        {
            hitbox.SetActive(false);
            slice.SetActive(false);
        }

        isGrounded = Physics.CheckSphere(OnGround.position, groundDist, groundMask);

        if (isGrounded && velocity.y < 0)
        {
            velocity.y = -2f;
        }

        float x = Input.GetAxis("Horizontal");
        float z = Input.GetAxis("Vertical");

        Vector3 move = transform.right * x + transform.forward * z;

        controller.Move(move * speed * Time.deltaTime);

        if (Input.GetButtonDown("Jump") && isGrounded)
        {
            velocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);
            doublejump = true;
        }

        if (!isGrounded && doublejump)
        {
            if (Input.GetButtonDown("Jump"))
            {
                velocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);
                doublejump = false;
            }
        }

        velocity.y += gravity * Time.deltaTime;

        controller.Move(velocity * Time.deltaTime);

        if (Input.GetButtonDown("Fire1") && !hitbox.activeInHierarchy && timer <= 0)
        {
            hitbox.SetActive(true);
            slice.SetActive(true);
            timer = 0.2f;
        }
    }

}
