using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class Dialogue 
{
    public string SourceName; //npc, lore tablet, etc

    [TextArea(3, 15)]
    [NonReorderable]
    public string[] sentences;

    public Dialogue() {
        SourceName = "";
        sentences = new string[1];
    } //Expect this only to ever make something with 1 sentence

}
