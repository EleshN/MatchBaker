using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SetPiece : Environmental
{
    //The following enum is a design pattern that will be followed by
    //many other implementations of the environmental class

    [SerializeField]
    public MySprites whichSprite;

    Animator anim;
    public enum MySprites
    {
        Bush,
        BushSnow,
        Chair,
        Lamp,
        Sign,
        SmallBush,
        SmallBushSnow,
        SnowPile1,
        SnowPile2,
        SnowScatter,
        SnowScatter2,
        SnowScatter3,
        Stall2Red,
        Stall2RedSnow,
        Table,
        Tree,
        TreeShadow,
        TreeSnow,
        StallSide,
        StallGreen,
        StallGreenSnow
    }

    public override string getSpriteName()
    {
        return whichSprite.ToString();
    }

    // Start is called before the first frame update
    void Start()
    {

    }

    private void Awake()
    {
        configureSprite();
    }
}
