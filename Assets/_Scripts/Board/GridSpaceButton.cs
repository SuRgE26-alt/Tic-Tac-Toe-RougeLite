using System;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class GridSpaceButton : MonoBehaviour
{
    [SerializeField] private Button _button;
    [SerializeField] private Image _tileImage;
    [SerializeField] private TextMeshProUGUI _buttonText;
    [SerializeField] private TilesSO _tileProperty;

    [Header("Block visuals")]
    [SerializeField] private GameObject _blockOverlay;      // shown when the cell is locked
    [SerializeField] private GameObject _nullifyOverlay;    // shown when the tile effect is nullified
    [SerializeField] private Color _lockColor = new Color(0f, 0f, 0f, 0.6f);
    [SerializeField] private Color _nullifyColor = new Color(0.6f, 0.2f, 0.8f, 0.4f);

    private GameController _gameController;
    private int _cellIndex;

    public TileType CurrentTile => _tileProperty._tileType;

    public bool _isFree => _button.interactable;

    private void Awake()
    {
        RefreshTileImage();
    }

    public void SetTile(TilesSO tile)
    {
        _tileProperty = tile;
        RefreshTileImage();
    }

    void RefreshTileImage()
    {
        if (_tileImage == null || _tileProperty == null) return;

        _tileImage.sprite = _tileProperty._tileSprite;
        _tileImage.color = _tileProperty._tileSpriteColor;
    }

    void CheckAIInput()
    {
        
    }

    public void ShowBlock(BlockMode mode, int movesLeft)
    {
        bool isLock = (mode == BlockMode.Lock);

        SetOverlay(_blockOverlay, isLock, _lockColor);
        SetOverlay(_nullifyOverlay, !isLock, _nullifyColor);
    }

    public void HideBlock()
    {
        if (_blockOverlay != null) _blockOverlay.SetActive(false);
        if (_nullifyOverlay != null) _nullifyOverlay.SetActive(false);
    }

    void SetOverlay(GameObject overlay, bool show, Color color)
    {
        if (overlay == null) return;

        overlay.SetActive(show);
        if (!show) return;

        Image image = overlay.GetComponent<Image>();
        if (image != null) image.color = color;
    }

    public void SetCellIndex(int cellIndex)
    {
        _cellIndex = cellIndex;
    }

    public void SetSpace()
    {
        if(_gameController._playerMove == true)
        {
            ClaimSpace(_gameController.GetPlayerSide());
        }
    }

    public void ClaimSpace(string side)
    {
        bool nullified = side == _gameController.GetPlayerSide() && _gameController.IsNullified(_cellIndex);

        _buttonText.text = side;
        _button.interactable = false;

        if (nullified) Debug.Log($"{side}: tile effect has been nullified on cell {_cellIndex}");

        else
            ActivteTile(side);
        _gameController.EndTurn();
    }

    void ActivteTile(string side)
    {
        float multiplier = (_tileProperty._tileType == TileType.None) ? 1f : _gameController.ConsumeMultiplier(side);

        switch (_tileProperty._tileType)
        {
            case TileType.Damage: //give damage opponent
                Debug.Log($"{side} Damage tile activated!");
                if(side == _gameController.GetPlayerSide())
                    _gameController._enemyHealth.TakeDamage(_tileProperty._attackTileDamage * multiplier);
                else
                    _gameController._playerHealth.TakeDamage(_tileProperty._attackTileDamage * multiplier);
                break;
            case TileType.Shield: //add sheild to self
                Debug.Log($"{side} Shield tile activated!");
                if (side == _gameController.GetPlayerSide())
                    _gameController._playerHealth.AddDefense(_tileProperty._attackTileDamage * multiplier);
                else
                    _gameController._enemyHealth.AddDefense(_tileProperty._attackTileDamage * multiplier);
                break;
            case TileType.Heal: //heal self
                Debug.Log($"{side} Heal tile activated!");
                if (side == _gameController.GetPlayerSide())
                    _gameController._playerHealth.Heal(_tileProperty._attackTileDamage * multiplier);
                else
                    _gameController._enemyHealth.Heal(_tileProperty._attackTileDamage * multiplier);
                break;
            case TileType.Gold: //earn gold, take gold if enemy
                Debug.Log($"{side} Heal tile activated!");
                if (side == _gameController.GetPlayerSide())
                    CoinManager.Instance.AddCoins(_tileProperty._coinAddition * Convert.ToInt32(multiplier));
                else
                    CoinManager.Instance.RemoveCoins(_tileProperty._coinAddition * Convert.ToInt32(multiplier));
                break;
            case TileType.None:
                //Debug.Log($"{side} No special effect.");
                break;
        }
    }

    public void SetGameControllerRef(GameController controller)
    {
        _gameController = controller;
    }
}
