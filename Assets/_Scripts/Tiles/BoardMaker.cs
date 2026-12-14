using System;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

[System.Serializable]
public class MakerSlot
{
    public Button _button;
    public Image _icon;
}

public class BoardMaker : MonoBehaviour
{
    [SerializeField] private MakerSlot[] _slots = new MakerSlot[9];
    [SerializeField] private PaletteEntry _paletteEntryPrefab;
    [SerializeField] private Transform _paletteParent;
    [SerializeField] private Button _saveButton;
    [SerializeField] private TextMeshProUGUI _messageText;
    [SerializeField] private TextMeshProUGUI _boardCountText;
    [SerializeField] private BoardListEntry _boardEntryPrefab;
    [SerializeField] private Transform _boardListParent;
    [SerializeField] private TextMeshProUGUI _modeText;

    private int _editingIndex = -1;       // -1 means a new board

    private TilesSO _selectedTile;

    private readonly TilesSO[] _working = new TilesSO[9];
    private readonly List<BoardListEntry> _boardEntries = new List<BoardListEntry>();
    private readonly List<PaletteEntry> _entries = new List<PaletteEntry>();

    void Awake()
    {
        for (int i = 0; i < _slots.Length; i++)
        {
            int index = i;
            _slots[i]._button.onClick.AddListener(() => PlaceInSlot(index));
        }
    }

    void OnEnable()
    {
        TileInventory inventory = TileInventory.Instance;
        if (inventory == null || LayoutManager.Instance == null || inventory.NoneTile == null) return;

        _selectedTile = null;
        _editingIndex = -1;
        for (int i = 0; i < _working.Length; i++) _working[i] = inventory.NoneTile;
        _messageText.text = "";

        BuildPalette();
        RebuildBoardList();
        LayoutManager.Instance.OnChanged += OnLayoutChanged;
        Refresh();
    }

    void OnDisable()
    {
        if (LayoutManager.Instance != null) LayoutManager.Instance.OnChanged -= OnLayoutChanged;
    }

    void OnLayoutChanged()
    {
        RebuildBoardList();
        Refresh();
    }

    void BuildPalette()
    {
        foreach (PaletteEntry entry in _entries) Destroy(entry.gameObject);
        _entries.Clear();

        TileInventory inventory = TileInventory.Instance;
        List<TilesSO> tiles = new List<TilesSO> { inventory.NoneTile };
        tiles.AddRange(inventory.GetOwnedTiles());

        foreach (TilesSO tile in tiles)
        {
            TilesSO item = tile;
            PaletteEntry entry = Instantiate(_paletteEntryPrefab, _paletteParent);
            entry.Init(item, () => SelectTile(item));
            _entries.Add(entry);
        }
    }

    void SelectTile(TilesSO tile)
    {
        _selectedTile = tile;
        _messageText.text = "";
        Refresh();
    }

    void PlaceInSlot(int index)
    {
        if (_selectedTile == null)
        {
            _messageText.text = "Select a tile first.";
            return;
        }

        if (!TileInventory.CanPlaceAt(_selectedTile, index))
        {
            _messageText.text = "Bomb tiles can only go in corners.";
            return;
        }

        if (_working[index] == _selectedTile) return;
        if (Available(_selectedTile) <= 0) return;

        _working[index] = _selectedTile;
        _messageText.text = "";
        Refresh();
    }

    int CountInWorking(TilesSO tile)
    {
        int count = 0;
        foreach (TilesSO t in _working)
            if (t == tile) count++;
        return count;
    }

    int Available(TilesSO tile)
    {
        return TileInventory.Instance.GetAvailable(tile, _editingIndex) - CountInWorking(tile);
    }

    void Refresh()
    {
        if (_selectedTile != null && Available(_selectedTile) <= 0) _selectedTile = null;

        for (int i = 0; i < _slots.Length; i++)
        {
            TilesSO tile = _working[i];
            _slots[i]._icon.sprite = tile != null ? tile._tileSprite : null;
            _slots[i]._icon.enabled = tile != null && tile._tileSprite != null;
            _slots[i]._button.interactable = _selectedTile == null || TileInventory.CanPlaceAt(_selectedTile, i);
        }

        foreach (PaletteEntry entry in _entries)
        {
            entry.UpdateState(Available(entry.Tile));
            entry.SetSelected(entry.Tile == _selectedTile);
        }

        LayoutManager layouts = LayoutManager.Instance;
        _saveButton.interactable = _editingIndex >= 0 || !layouts.IsFull;
        _boardCountText.text = $"Boards: {layouts.BoardCount}/{LayoutManager.MaxBoards}";
        _modeText.text = _editingIndex >= 0 ? $"Editing board {_editingIndex + 1}" : "New board";

        for (int i = 0; i < _boardEntries.Count; i++)
            _boardEntries[i].SetEditing(i == _editingIndex);
    }

    public void SaveBoard()
    {
        LayoutManager layouts = LayoutManager.Instance;
        bool editing = _editingIndex >= 0;

        if (!editing && layouts.IsFull)
        {
            _messageText.text = "Board limit reached. Delete a board first.";
            return;
        }

        bool hasTile = false;
        foreach (TilesSO t in _working)
            if (!TileInventory.IsUnlimited(t)) hasTile = true;

        if (!hasTile)
        {
            _messageText.text = "Place at least one tile.";
            return;
        }

        bool saved = editing ? layouts.ReplaceBoard(_editingIndex, _working) : layouts.AddBoard(_working);
        if (!saved) return;

        _messageText.text = editing ? "Board updated!" : "Board saved!";
        ClearBoard(false);
    }

    void RebuildBoardList()
    {
        foreach (BoardListEntry entry in _boardEntries) Destroy(entry.gameObject);
        _boardEntries.Clear();

        LayoutManager layouts = LayoutManager.Instance;
        for (int i = 0; i < layouts.BoardCount; i++)
        {
            int index = i;
            BoardListEntry entry = Instantiate(_boardEntryPrefab, _boardListParent);
            entry.Init(index, index == 0, () => BeginEdit(index), () => DeleteBoard(index));
            _boardEntries.Add(entry);
        }
    }

    void BeginEdit(int index)
    {
        TilesSO[] board = LayoutManager.Instance.GetBoard(index);
        if (board == null) return;

        for (int i = 0; i < _working.Length; i++) _working[i] = board[i];
        _editingIndex = index;
        _selectedTile = null;
        _messageText.text = "";
        Refresh();
    }

    void DeleteBoard(int index)
    {
        bool wasEditing = _editingIndex == index;
        if (_editingIndex > index) _editingIndex--;
        if (wasEditing) _editingIndex = -1;

        LayoutManager.Instance.RemoveBoard(index);
        if (wasEditing) ClearBoard(true);
    }

    public void ClearBoard()
    {
        ClearBoard(true);
    }

    void ClearBoard(bool resetMessage)
    {
        for (int i = 0; i < _working.Length; i++) _working[i] = TileInventory.Instance.NoneTile;
        _selectedTile = null;
        if (resetMessage) _messageText.text = "";
        Refresh();
    }
}