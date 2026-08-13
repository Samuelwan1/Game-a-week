using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "Mineral", menuName = "Block", order = 0)]
public class BlockAttribute : ScriptableObject
{
    public string blockID;

    public int Score;
    public Sprite blockSprite;
}
