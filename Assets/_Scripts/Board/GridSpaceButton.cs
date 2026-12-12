using Map;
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
        bool isPlayer = side == _gameController.GetPlayerSide();
        bool nullified = isPlayer && _gameController.IsNullified(_cellIndex);
        bool playerOnly = !isPlayer && _gameController.IsPlayerOnlyTile(CurrentTile);

        _buttonText.text = side;
        _button.interactable = false;

        if (nullified) Debug.Log($"{side}: tile effect has been nullified on cell {_cellIndex}");
        else if (playerOnly) Debug.Log($"{side}: {CurrentTile} tiles are player-only, so no effect.");
        else
            ActivteTile(side);

        _gameController.EndTurn(_cellIndex);
    }

    void ActivteTile(string side)
    {
        bool isPlayer = side == _gameController.GetPlayerSide();

        float multiplier = (_tileProperty._tileType == TileType.None || _tileProperty._tileType == TileType.Bomb) ? 1f : _gameController.ConsumeMultiplier(side);
        float strength = isPlayer ? _gameController._playerHealth.Strength : _gameController._enemyHealth.Strength;

        switch (_tileProperty._tileType)
        {
            case TileType.Attack: //give damage opponent
                //Debug.Log($"{side} Attack tile activated!");
                float damage = EffectAmount(_tileProperty._attackTileDamage, multiplier, strength);
                SoundFXManager._instance.PlaySoundFXClip(_tileProperty._tileSoundFX, transform, 1f);
                if (isPlayer) _gameController._enemyHealth.TakeDamage(damage);
                else _gameController._playerHealth.TakeDamage(damage);
                break;
            case TileType.Shield: //add sheild to self
                //Debug.Log($"{side} Shield tile activated!");
                float defence = EffectAmount(_tileProperty._shieldAmount, multiplier, strength);
                SoundFXManager._instance.PlaySoundFXClip(_tileProperty._tileSoundFX, transform, 1f);
                if (isPlayer) _gameController._playerHealth.AddDefense(defence);
                else _gameController._enemyHealth.AddDefense(defence);
                break;
            case TileType.Heal: //heal self
                //Debug.Log($"{side} Heal tile activated!");
                float healAmount = EffectAmount(_tileProperty._healAmount, multiplier, strength);
                SoundFXManager._instance.PlaySoundFXClip(_tileProperty._tileSoundFX, transform, 1f);
                if (isPlayer) _gameController._playerHealth.Heal(healAmount);
                else _gameController._enemyHealth.Heal(healAmount);
                break;
            case TileType.Gold: //earn gold, take gold if enemy
                //Debug.Log($"{side} Gold tile activated!");
                float goldAmount = EffectAmount(_tileProperty._coinAddition, multiplier, strength);
                SoundFXManager._instance.PlaySoundFXClip(_tileProperty._tileSoundFX, transform, 1f);
                if (isPlayer) CoinManager.Instance.AddCoins(Convert.ToInt32(goldAmount));
                else CoinManager.Instance.RemoveCoins(Convert.ToInt32(goldAmount));
                break;
            case TileType.Bomb:
                //Debug.Log($"{side} Bomb tile activated!");
                SoundFXManager._instance.PlaySoundFXClip(_tileProperty._tileSoundFX, transform, 1f);
                _gameController.DetonateBomb(_cellIndex);
                break;
            case TileType.None:
                //Debug.Log($"{side} No special effect.");
                break;
        }
    }

    float EffectAmount(float baseAmount, float multiplier, float strength)
    {
        return (baseAmount + strength) * multiplier;
    }

    public void SetGameControllerRef(GameController controller)
    {
        _gameController = controller;
    }
}
