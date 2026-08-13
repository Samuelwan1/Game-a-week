using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{

    public AudioSource music;

    public bool startplaying;

    public BeatScroller BS;

    public static GameManager instance;

    public int currentScore;
    public int scorePerNote = 50;

    public int currentMult;
    public int multTracker;
    public int[] multiplierThresholds;

    public Text scoretext;
    public Text multi;

    public int totalseeds;

    public GameObject resultScreen, currScoredisplay, startpanel;
    public Text totalseedsreceived, YourScore, chickenrelationship;
    // Start is called before the first frame update
    void Start()
    {
        instance = this;

        scoretext.text = "score: 0";
        currentMult = 1;

    }

    // Update is called once per frame
    void Update()
    {
        if (!startplaying)
        {
            if (Input.anyKeyDown)
            {
                startplaying = true;
                startpanel.SetActive(false);
                BS.hasstarted = true;

                music.Play();
                
            }
        }
        else
        {
            if (!music.isPlaying && !resultScreen.activeInHierarchy)
            {
                currScoredisplay.SetActive(false);
                resultScreen.SetActive(true);
                YourScore.text = "Your Score: " + scoretext.text;
                totalseedsreceived.text = "SeedsEarned: " + totalseeds;
                if (totalseeds >= 50)
                {
                    chickenrelationship.text = "you feel like you have become friends with your chicken";
                }
                else
                {
                    chickenrelationship.text = "you don't feel like you are close to your chicken yet";
                }
            }
        }
    }

    public void NoteHit() 
    {
        Debug.Log("hit on time");
        totalseeds++;
        if(currentMult - 1 < multiplierThresholds.Length)
        {
            multTracker++;

            if (multiplierThresholds[currentMult - 1] <= multTracker)
            {
                multTracker = 0;
                currentMult++;
            }
        }

        //currentScore += scorePerNote * currentMult;
        scoretext.text = "score: " + currentScore;
        multi.text = "Multiplier: x" + currentMult;
    }

    public void Normalhit()
    {
        currentScore += scorePerNote * currentMult;
        NoteHit();

    }


    public void NoteMiss() 
    {
        Debug.Log("missed note");

        currentMult = 1;
        multTracker = 0;

        multi.text = "multiplier: x" + currentMult;
    }

}
