using System.Collections;
using System.Collections.Generic;
using Unity.Mathematics;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GridBasedMovement : MonoBehaviour
{

    [SerializeField] private bool repeatpresskey = false;

    [SerializeField] private float moveDuration = 0.1f;

    [SerializeField] private float gridSize = 1f;

    public BlockAttribute blockattri;

    Text Score;

    int move;

    private bool isMoving = false;

    public int PlayerScore;

    int TotalMovesUsed;

    Rigidbody2D rb2d;
    private void Start()
    {
        TotalMovesUsed = 0;
        move = PlayerPrefs.GetInt("StartingMoves") + 20;
        rb2d = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {
        if (!isMoving)
        {
            //transform.position = new Vector2(Mathf.Round(transform.position.x), Mathf.Round(transform.position.y));
            transform.position = new Vector2(Mathf.FloorToInt(transform.position.x), Mathf.FloorToInt(transform.position.y));
            System.Func<KeyCode, bool> inputFunction;

            if (repeatpresskey)
            {
                inputFunction = Input.GetKey;
            }
            else
            {
                inputFunction = Input.GetKeyDown;
            }
            if (inputFunction(KeyCode.W))
            {
                StartCoroutine(Move(Vector2.up));
                move -= 1;
            }
            if (inputFunction(KeyCode.S))
            {
                StartCoroutine(Move(Vector2.down));
                move -= 1;
            }
            if (inputFunction(KeyCode.A))
            {
                StartCoroutine(Move(Vector2.left));
                move -= 1;
            }
            if (inputFunction(KeyCode.D))
            {
                StartCoroutine(Move(Vector2.right));
                move -= 1;
            }
            if (PlayerScore >= 500)
            {
                SceneManager.LoadScene(2);
            }
            if (move <  0)
            {
                SceneManager.LoadScene(0);
            }
        }
    }
    private IEnumerator Move(Vector2 Direction)
    {
        isMoving = true;

        Vector2 startPosition = transform.position;
        Vector2 endPosition = startPosition + (Direction * gridSize);

        float elapsedTime = 0;
        while (elapsedTime < moveDuration)
        {
            elapsedTime += Time.deltaTime;
            float perccent = elapsedTime / moveDuration;
            transform.position = Vector2.Lerp(startPosition, endPosition, perccent);
            //rb2d.MovePosition(Vector2.Lerp(startPosition, endPosition, perccent));
            yield return null;
        }

        transform.position = endPosition;

        isMoving = false;
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "Stone")
        {
            Destroy(collision.gameObject);
            InitBlock blocks;
            bool hascomponent = collision.gameObject.TryGetComponent<InitBlock>(out blocks);
            if (hascomponent)
            {
                switch (collision.gameObject.GetComponent<InitBlock>().blockattri.blockID)
                {
                    case "Oil":
                        PlayerScore += 50;
                        move = move + 23 + PlayerPrefs.GetInt("OreBuffs");
                        break;
                    case "Gold":
                        PlayerScore += 25;
                        move = move + 13 + PlayerPrefs.GetInt("OreBuffs");
                        break;
                    case "Iron":
                        PlayerScore += 10;
                        move = move + 3 + PlayerPrefs.GetInt("OreBuffs"); ;
                        break;
                    case "Coal":
                        PlayerScore += 5;
                        move = move + 8 + PlayerPrefs.GetInt("OreBuffs"); ;
                        break;
                    case "Stone":
                        PlayerScore += 1;
                        PlayerPrefs.SetInt("CurrStone", (PlayerPrefs.GetInt("CurrStone") + 1));
                        break;
                }
            }
        }
        Text Score = GameObject.Find("Score").GetComponent<UnityEngine.UI.Text> ();
        Score.text = "Score: " + PlayerScore;
        Text Moves = GameObject.Find("Moves").GetComponent<UnityEngine.UI.Text>();
        Moves.text = "Moves: " + move;
        TotalMovesUsed++;
        PlayerPrefs.SetInt("totalMovesUsed", TotalMovesUsed);
    }
}
