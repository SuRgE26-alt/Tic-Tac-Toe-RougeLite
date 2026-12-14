using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class PaletteEntry : MonoBehaviour
{
    [SerializeField] private Image _icon;
    [SerializeField] private TextMeshProUGUI _nameText;
    [SerializeField] private TextMeshProUGUI _countText;
    [SerializeField] private Button _button;
    [SerializeField] private GameObject _selectedMarker;

    public TilesSO Tile { get; private set; }

    public void SetSelected(bool selected)
    {
        if (_selectedMarker != null) _selectedMarker.SetActive(selected);
    }

    public void Init(TilesSO tile, System.Action onClick)
    {
        Tile = tile;
        _icon.sprite = tile._tileSprite;
        _icon.enabled = tile._tileSprite != null;
        _nameText.text = TileInventory.IsUnlimited(tile) ? "Empty" : tile._displayName;

        _button.onClick.RemoveAllListeners();
        _button.onClick.AddListener(() => onClick());
    }

    public void UpdateState(int available)
    {
        bool unlimited = TileInventory.IsUnlimited(Tile);
        _countText.text = unlimited ? "Unlimited" : $"x{available}";
        _button.interactable = unlimited || available > 0;
    }
}