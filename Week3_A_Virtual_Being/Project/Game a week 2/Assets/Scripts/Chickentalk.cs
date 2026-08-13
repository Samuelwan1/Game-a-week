using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Chickentalk : MonoBehaviour
{

    public GameObject speechbackground;
    public Text dialoguetext;
    public string[] dialogue;
    private int index;

    public float wordSpeed;
    public bool player_detect;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.F) && player_detect) 
        {
            if(speechbackground.activeInHierarchy)
            {
                cleartext();
            }
            else
            {
                speechbackground.SetActive(true);
                StartCoroutine(Typing());
            }
        }
    }


    public void cleartext()
    {
        dialoguetext.text = "";
        index = 0;
        speechbackground.SetActive(false);
    }

    IEnumerator Typing()
    {
        foreach(char letter in dialogue[index].ToCharArray())
        {
            dialoguetext.text += letter;
            yield return new WaitForSeconds(wordSpeed);
        }
    }

    public void NextLine()
    {
        if(index < dialogue.Length - 1)
        {
            index++;
            dialoguetext.text = "";
            StartCoroutine(Typing());
        }
        else
        {
            cleartext();
        }
    }


    private void OnTriggerEnter2D(Collider2D other)
    {
        if(other.CompareTag("Player"))
        {
            player_detect = true;
        }
    }
    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            player_detect = false;
            cleartext();
        }
    }
}
