using NUnit.Framework;
using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
using System;
using UnityEngine.Audio;

public enum TileType
{
    Attack,
    Shield,
    Heal,
    Gold,
    Bomb,
    None
}


[CreateAssetMenu(fileName = "TilesSO", menuName = "ScriptableObjects/GridTile/Tile", order = 1)]
public class TilesSO : ScriptableObject
{
    public TileType _tileType;
    public Sprite _tileSprite;
    public Color _tileSpriteColor;
    public AudioResource _tileSoundFX;
    [Tooltip("Keep this 0 if the tile has no damage")]
    [Min(0)] public float _attackTileDamage;
    [Min(0)] public int _coinAddition;
    [Min(0)] public int _shieldAmount = 5;
    [Min(0)] public int _healAmount = 5;

    [Header("Shop Details")]
    public string _displayName;
    [TextArea] public string _description;
    [Min(0)] public int _price = 10;
}
