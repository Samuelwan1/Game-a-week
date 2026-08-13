using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class DashScript : MonoBehaviour
{
    CharacterController CharacterController;

    PlayerMovement movement;

    AbilityZone abilityZone;

    public Text OrbUIcount;

    public float dashSpeed;
    public float dashTime;

    public float DashCooldown;

    float WaitTime;

    public int dashCount;
    // Start is called before the first frame update
    void Start()
    {
        CharacterController = GameObject.FindGameObjectWithTag("Player").GetComponent<CharacterController>();
        abilityZone = GameObject.FindGameObjectWithTag("Abilityzone").GetComponent<AbilityZone>();
        OrbUIcount = OrbUIcount.GetComponent<Text>();
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetMouseButtonDown(1) && dashCount > 0 && abilityZone.abilityAllowed)
        {
            StartCoroutine(Dash());
        }
    }

    IEnumerator Dash()
    {
        float startTime = Time.time;

        while(Time.time < startTime + dashTime) 
        {
            float x = Input.GetAxis("Horizontal");
            float z = Input.GetAxis("Vertical");

            

            Vector3 moveDir = transform.right * x + transform.forward * z;
            CharacterController.Move(moveDir * dashSpeed * Time.deltaTime);

            yield return null;
        }
        dashCount--;
        OrbUIcount.text = "Current Dash Count: " + dashCount;
    }

    public void DashCountIncrease()
    {
        Debug.Log("bruh");
        dashCount++;
        OrbUIcount.text = "Current Dash Count: " + dashCount;
    }
}
