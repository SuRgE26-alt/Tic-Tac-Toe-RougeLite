using NUnit.Framework;
using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
using System;

public enum TileType
{
    Damage,
    Shield,
    Heal,
    Gold,
    None
}


[CreateAssetMenu(fileName = "TilesSO", menuName = "ScriptableObjects/GridTile/Tile", order = 1)]
public class TilesSO : ScriptableObject
{
    public TileType _tileType;
    public Sprite _tileSprite;
    public Color _tileSpriteColor;
    [Tooltip("Keep this 0 if the tile has no damage")]
    public float _attackTileDamage;
    public int _coinAddition;

    [Header("Shop Details")]
    public string _displayName;
    [TextArea] public string _description;
    [Min(0)] public int _price = 10;
}
