using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LoadZone : MonoBehaviour
{
    public int buildindex;

    public KeyCode presskey;
    private bool playernear;

    public GameObject pressF;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(presskey) && playernear)
        {
            SceneManager.LoadScene(buildindex);
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if(other.tag == "Player")
        {
            playernear = true;   
            pressF.SetActive(true);

        }
    }
    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.tag == "Player")
        {
            playernear = false;
            pressF.SetActive(false);
        }
    }
}
