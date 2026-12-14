using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class TileStock
{
    public TilesSO _tile;
    [Min(1)] public int _count = 1;
}

public class TileInventory : MonoBehaviour
{
    public static TileInventory Instance { get; private set; }

    [SerializeField] private List<TilesSO> _catalog;
    [SerializeField] private List<TileStock> _startingTiles;
    [SerializeField] private TilesSO _noneTile;

    private readonly Dictionary<TilesSO, int> _owned = new Dictionary<TilesSO, int>();

    public IReadOnlyList<TilesSO> Catalog => _catalog;
    public TilesSO NoneTile => _noneTile;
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

        if (_noneTile == null)
            Debug.LogError("TileInventory: None Tile is not assigned. The board maker needs it to fill empty slots.", this);

        ResetInventory();
    }

    public static bool IsUnlimited(TilesSO tile)
    {
        return tile != null && tile._tileType == TileType.None;
    }

    public int GetOwned(TilesSO tile)
    {
        return _owned.TryGetValue(tile, out int count) ? count : 0;
    }

    public int GetAvailable(TilesSO tile, int skipBoard = -1)
    {
        if (IsUnlimited(tile)) return int.MaxValue;

        int placed = LayoutManager.Instance != null ? LayoutManager.Instance.CountTileInCustomBoards(tile, skipBoard) : 0;
        return Mathf.Max(0, GetOwned(tile) - placed);
    }

    public bool TryPurchase(TilesSO tile)
    {
        if (tile == null || IsUnlimited(tile)) return false;
        if (CoinManager.Instance == null || !CoinManager.Instance.TrySpend(tile._price)) return false;

        AddTile(tile, 1);
        return true;
    }

    public void AddTile(TilesSO tile, int count)
    {
        if (tile == null || count <= 0 || IsUnlimited(tile)) return;

        _owned[tile] = GetOwned(tile) + count;
        OnChanged?.Invoke();
    }

    public void ResetInventory()
    {
        _owned.Clear();
        foreach (TileStock stock in _startingTiles)
        {
            if (stock._tile != null && !IsUnlimited(stock._tile)) _owned[stock._tile] = GetOwned(stock._tile) + stock._count;
        }
        OnChanged?.Invoke();
    }

    public static bool CanPlaceAt(TilesSO tile, int slot)
    {
        if (tile == null || tile._tileType != TileType.Bomb) return true;
        return slot == 0 || slot == 2 || slot == 6 || slot == 8;
    }

    public List<TilesSO> GetOwnedTiles()
    {
        List<TilesSO> list = new List<TilesSO>();
        foreach (KeyValuePair<TilesSO, int> pair in _owned)
        {
            if (pair.Value > 0) list.Add(pair.Key);
        }

        list.Sort((a, b) => string.Compare(a.name, b.name));
        return list;
    }

    public List<TilesSO> RollShopStock(int count)
    {
        List<TilesSO> pool = new List<TilesSO>();
        foreach (TilesSO tile in _catalog)
        {
            if (tile != null && !IsUnlimited(tile) && !pool.Contains(tile))
                pool.Add(tile);
        }

        List<TilesSO> stock = new List<TilesSO>();
        while (stock.Count < count && pool.Count > 0)
        {
            int index = Random.Range(0, pool.Count);
            stock.Add(pool[index]);
            pool.RemoveAt(index);
        }

        return stock;
    }

    [ContextMenu("Test: Buy first catalog tile")]
    void TestBuy()
    {
        if (_catalog.Count == 0) return;
        TilesSO tile = _catalog[0];
        Debug.Log($"Bought {tile.name}: {TryPurchase(tile)}. Owned {GetOwned(tile)}, available {GetAvailable(tile)}");
    }

    [ContextMenu("Test: Add 3 of first catalog tile")]
    void TestAdd()
    {
        if (_catalog.Count == 0) return;
        AddTile(_catalog[0], 3);
        Debug.Log($"Owned {GetOwned(_catalog[0])}, available {GetAvailable(_catalog[0])}");
    }
}