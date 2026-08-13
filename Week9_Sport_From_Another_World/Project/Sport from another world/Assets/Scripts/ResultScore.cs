using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
public class ResultScore : MonoBehaviour
{
    int score;
    public Text scoreText;

    private void Start()
    {
        score = PlayerPrefs.GetInt("score");
        scoreText.text = "Your Score: " + score;
    }
}
