using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GetPlayerPrefs : MonoBehaviour
{
    private void Start()
    {
        Text TotalMoves = GameObject.Find("TotalMoveUsed").GetComponent<UnityEngine.UI.Text>();
        TotalMoves.text = "Total Moves Used: " + PlayerPrefs.GetInt("totalMovesUsed");
    }

    public void Tryagain(int sceneindex)
    {
        SceneManager.LoadScene(sceneindex);
    }

}
