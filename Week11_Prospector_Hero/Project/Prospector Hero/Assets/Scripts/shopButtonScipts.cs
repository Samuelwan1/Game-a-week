using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
public class shopButtonScipts : MonoBehaviour
{

    private void Update()
    {
        Text currStoneAmount = GameObject.Find("CurrStoneAmount").GetComponent<UnityEngine.UI.Text>();
        currStoneAmount.text = "Current amount of stone: " + PlayerPrefs.GetInt("CurrStone");
    }

    public void OreExtraSteps()
    {
        if (PlayerPrefs.GetInt("CurrStone") >= 100)
        {
            PlayerPrefs.SetInt("OreBuffs", (PlayerPrefs.GetInt("OreBuffs") + 5));
            PlayerPrefs.SetInt("CurrStone", (PlayerPrefs.GetInt("CurrStone") - 100));
        }
    }

    public void ExtraStartingSteps()
    {
        if (PlayerPrefs.GetInt("CurrStone") >= 50)
        {
            PlayerPrefs.SetInt("StartingMoves", (PlayerPrefs.GetInt("StartingMoves") + 10));
            PlayerPrefs.SetInt("CurrStone", (PlayerPrefs.GetInt("CurrStone") - 50));
        }
    }

    public void RadarUpgrade()
    {
        if (PlayerPrefs.GetInt("CurrStone") >= 100)
        {
            PlayerPrefs.SetInt("cameraDist", (PlayerPrefs.GetInt("cameraDist") + 2));
            PlayerPrefs.SetInt("CurrStone", (PlayerPrefs.GetInt("CurrStone") - 100));
        }
    }
    public void LoadNextScene(int sceneIndex)
    {
        SceneManager.LoadScene(sceneIndex);
    }
}
