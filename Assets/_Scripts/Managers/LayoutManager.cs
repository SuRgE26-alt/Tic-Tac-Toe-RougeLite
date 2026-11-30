using System.Collections.Generic;
using UnityEngine;

public class LayoutManager : MonoBehaviour
{
    public static LayoutManager Instance { get; private set; }

    [SerializeField] private BoardLayoutSO _defaultLayout;
    [SerializeField] private List<BoardLayoutSO> _catalog;
    [SerializeField] private BoardLayoutSO _testEquipped;      // testing only: starts the game with this layout
    [SerializeField] private List<BoardLayoutSO> _testOwned;

    private readonly List<BoardLayoutSO> _owned = new List<BoardLayoutSO>();

    public IReadOnlyList<BoardLayoutSO> Catalog => _catalog;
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
        ResetToDefault();

        foreach (BoardLayoutSO layout in _testOwned)
            if (layout != null && !_owned.Contains(layout)) _owned.Add(layout);
    }

    public bool Owns(BoardLayoutSO layout)
    {
        return _owned.Contains(layout);
    }

    public bool TryPurchase(BoardLayoutSO layout)
    {
        if (layout == null || Owns(layout)) return false;
        if (CoinManager.Instance == null || !CoinManager.Instance.TrySpend(layout._price)) return false;

        _owned.Add(layout);
        OnChanged?.Invoke();
        return true;
    }

    public void ResetToDefault()
    {
        _owned.Clear();
        if (_defaultLayout != null) _owned.Add(_defaultLayout);

        OnChanged?.Invoke();
    }

    public BoardLayoutSO GetLayoutForBoard(int boardIndex)
    {
        if (_owned.Count == 0) return null;
        return _owned[boardIndex % _owned.Count];
    }

    public List<BoardLayoutSO> RollShopStock(int count)
    {
        List<BoardLayoutSO> available = new List<BoardLayoutSO>();
        foreach (BoardLayoutSO layout in _catalog)
        {
            if (layout != null && !Owns(layout) && !available.Contains(layout))
                available.Add(layout);
        }

        List<BoardLayoutSO> stock = new List<BoardLayoutSO>();
        while (stock.Count < count && available.Count > 0)
        {
            int index = Random.Range(0, available.Count);
            stock.Add(available[index]);
            available.RemoveAt(index);
        }

        return stock;
    }
}