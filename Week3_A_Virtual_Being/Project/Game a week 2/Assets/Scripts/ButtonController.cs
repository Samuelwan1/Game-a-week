using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ButtonController : MonoBehaviour
{

    private SpriteRenderer SR;
    public Sprite defaultimage;
    public Sprite pressedimage;

    public KeyCode keytopress;

    // Start is called before the first frame update
    void Start()
    {
        SR = GetComponent<SpriteRenderer>();
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(keytopress))
        {
            SR.sprite = pressedimage;
        }

        if (Input.GetKeyUp(keytopress))
        {
            SR.sprite = defaultimage;
        }
    }
}
