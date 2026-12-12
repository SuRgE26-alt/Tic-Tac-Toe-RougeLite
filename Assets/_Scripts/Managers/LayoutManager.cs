using System.Collections.Generic;
using UnityEngine;

public class LayoutManager : MonoBehaviour
{
    public const int MaxBoards = 9;

    public static LayoutManager Instance { get; private set; }

    [SerializeField] private BoardLayoutSO _defaultLayout;
    [SerializeField] private List<BoardLayoutSO> _testBoards;     // testing only: extra boards added at startup

    private readonly List<TilesSO[]> _rotation = new List<TilesSO[]>();

    public int BoardCount => _rotation.Count;
    public bool IsFull => _rotation.Count >= MaxBoards;
    public event System.Action OnChanged;

    void Awake()
    {
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        if (_defaultLayout == null)
            Debug.LogError("LayoutManager: Default Layout is not assigned, so the boards will keep their scene tiles.", this);

        ResetToDefault();

        foreach (BoardLayoutSO layout in _testBoards)
            if (layout != null) AddBoard(layout._tiles);
    }

    public TilesSO[] GetTilesForBoard(int boardIndex)
    {
        if (_rotation.Count == 0) return null;
        return _rotation[boardIndex % _rotation.Count];
    }

    public TilesSO[] GetBoard(int index)
    {
        return (index >= 0 && index < _rotation.Count) ? _rotation[index] : null;
    }

    public bool ReplaceBoard(int index, TilesSO[] tiles)
    {
        if (index < 1 || index >= _rotation.Count || tiles == null || tiles.Length != 9) return false;

        for (int i = 0; i < tiles.Length; i++)
            if (!TileInventory.CanPlaceAt(tiles[i], i)) return false;

        _rotation[index] = (TilesSO[])tiles.Clone();
        OnChanged?.Invoke();
        return true;
    }

    public bool RemoveBoard(int index)
    {
        if (index < 1 || index >= _rotation.Count) return false;

        _rotation.RemoveAt(index);
        OnChanged?.Invoke();
        return true;
    }

    public bool AddBoard(TilesSO[] tiles)
    {
        if (tiles == null || tiles.Length != 9 || IsFull) return false;

        for (int i = 0; i < tiles.Length; i++)
            if (!TileInventory.CanPlaceAt(tiles[i], i)) return false;

        _rotation.Add((TilesSO[])tiles.Clone());
        OnChanged?.Invoke();
        return true;
    }

    public int CountTileInCustomBoards(TilesSO tile, int skipIndex = -1)
    {
        int count = 0;
        for (int i = 1; i < _rotation.Count; i++)
        {
            if (i == skipIndex) continue;
            foreach (TilesSO t in _rotation[i])
                if (t == tile) count++;
        }
        return count;
    }

    public void ResetToDefault()
    {
        _rotation.Clear();
        if (_defaultLayout != null) _rotation.Add((TilesSO[])_defaultLayout._tiles.Clone());

        OnChanged?.Invoke();
    }

    [ContextMenu("Test: Add first test board")]
    void TestAddBoard()
    {
        if (_testBoards.Count == 0 || _testBoards[0] == null) return;
        Debug.Log($"Added: {AddBoard(_testBoards[0]._tiles)}, boards now: {BoardCount}");
    }
}