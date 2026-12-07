using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class TileCard : MonoBehaviour
{
    [SerializeField] private Image _icon;
    [SerializeField] private TextMeshProUGUI _nameText;
    [SerializeField] private TextMeshProUGUI _descriptionText;
    [SerializeField] private TextMeshProUGUI _priceText;
    [SerializeField] private TextMeshProUGUI _ownedText;
    [SerializeField] private Button _buyButton;

    public void Init(TilesSO tile, System.Action onBuy)
    {
        _icon.sprite = tile._tileSprite;
        _icon.enabled = tile._tileSprite != null;
        _nameText.text = tile._displayName;
        _descriptionText.text = tile._description;
        _priceText.text = tile._price.ToString();

        _buyButton.onClick.RemoveAllListeners();
        _buyButton.onClick.AddListener(() => onBuy());
    }

    public void UpdateState(int owned, bool canAfford)
    {
        _priceText.text = owned > 0 ? $"{owned} owned" : "Not owned";
        _buyButton.interactable = canAfford;
    }
}