using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class InitBlock : MonoBehaviour
{
    //public Image image;

    public BlockAttribute blockattri;
    public string blockID;

    private void Start()
    {
        InitialiseBlock(blockattri);
    }

    public void InitialiseBlock(BlockAttribute newBlock)
    {
        blockattri = newBlock;
        blockID = newBlock.blockID;
        //image.sprite = newBlock.blockSprite;
    }
}
