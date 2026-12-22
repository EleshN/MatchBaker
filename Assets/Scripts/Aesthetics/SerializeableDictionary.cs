using System;
using System.Collections.Generic;
using UnityEngine;

//String x sprite
[Serializable]
public class SerializableDictionaryStringSprite
{
    [SerializeField]
    SerializableDictionaryItemStringSprite[] items;

    public Dictionary<string, Sprite> toDictionary()
    {
        Dictionary<string, Sprite> dict = new Dictionary<string, Sprite>();

        foreach (var item in items)
        {
            dict.Add(item.name, item.sprite);
        }
        return dict;
    }
}

[Serializable]
public class SerializableDictionaryItemStringSprite
{
    public string name;
    public Sprite sprite;
}