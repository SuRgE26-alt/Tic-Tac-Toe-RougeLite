using UnityEngine;

[CreateAssetMenu(fileName = "BoardLayout", menuName = "ScriptableObjects/BoardLayoutSO", order = 4)]
public class BoardLayoutSO : ScriptableObject
{
    public Sprite _displayImage;
    public string _displayName;
    [TextArea] public string _description;
    [Min(0)] public int _price = 30;

    [Tooltip("Index = cell number, 0 to 8: left to right, top to bottom.")]
    public TilesSO[] _tiles = new TilesSO[9];

    private void OnValidate()
    {
        if (_tiles == null || _tiles.Length != 9) System.Array.Resize(ref _tiles, 9);

        for (int i = 0; i < _tiles.Length; i++)
            if (!TileInventory.CanPlaceAt(_tiles[i], i))
                Debug.LogWarning($"{name}: slot {i} holds a Bomb tile, which is only allowed in corners.", this);
    }
}