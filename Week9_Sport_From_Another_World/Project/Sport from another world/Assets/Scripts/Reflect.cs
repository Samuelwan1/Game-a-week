using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Reflect : MonoBehaviour
{

    [SerializeField] private ReflectMethod reflect;
    [SerializeField] private bool adjustBulletPosition;
    public int CurrScore;

    enum ReflectMethod
    {
        inverse,
        reflected,
        aimed
    }

    private void Start()
    {
        CurrScore = 0;
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Mouse0))
        {
            GetComponent<MeshRenderer>().enabled = false;
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("ball"))
        {
            CurrScore++;
            PlayerPrefs.SetInt("score", CurrScore);
            Vector3 direction = ((other.transform.position + other.transform.forward) - other.transform.position).normalized;
            Vector3 inverse = direction * -1;
            Vector3 position = other.transform.position;
            switch (reflect)
            {
                case ReflectMethod.inverse:
                    Debug.DrawRay(position, inverse, Color.magenta, 100f);
                    other.transform.rotation = Quaternion.LookRotation(inverse);
                    if (!other.GetComponent<BallBounce>().IsUpdatingTravel())
                    {
                        other.GetComponent<Rigidbody>().velocity *= -1;
                    }
                    break;
                case ReflectMethod.reflected:
                    Debug.DrawRay(position, Vector3.Reflect(direction, transform.forward), Color.magenta, 100f);
                    Vector3 reflected = Vector3.Reflect(direction, transform.forward);
                    other.transform.rotation = Quaternion.LookRotation(reflected);
                    float mag = other.transform.GetComponent<Rigidbody>().velocity.magnitude;
                    if (!other.GetComponent<BallBounce>().IsUpdatingTravel())
                    {
                        other.GetComponent<Rigidbody>().velocity = reflected.normalized * mag;
                    }
                    break;
                case ReflectMethod.aimed:
                    Vector3 aimDirection = Camera.main.transform.forward;
                    other.transform.rotation = Quaternion.LookRotation(aimDirection);
                    float mag1 = other.transform.GetComponent<Rigidbody>().velocity.magnitude;
                    if (!other.GetComponent<BallBounce>().IsUpdatingTravel())
                    {
                        other.GetComponent<Rigidbody>().velocity = aimDirection * mag1 * 1.4f;
                    }
                    if (adjustBulletPosition)
                    {
                        other.transform.position = transform.position;
                        Debug.DrawRay(other.transform.position, aimDirection, Color.magenta, 100f);
                    }
                    else
                    {
                        Debug.DrawRay(position, aimDirection, Color.magenta, 100f);
                    }
                    break;
            }
        }

    }

}
