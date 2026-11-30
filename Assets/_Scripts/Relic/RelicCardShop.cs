using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class RelicCardShop : MonoBehaviour
{
    [SerializeField] private Image _icon;
    [SerializeField] private TextMeshProUGUI _nameText;
    [SerializeField] private TextMeshProUGUI _descriptionText;
    [SerializeField] private TextMeshProUGUI _priceText;
    [SerializeField] private Button _buyButton;

    public void Init(RelicSO relic, System.Action onBuy)
    {
        _icon.sprite = relic._icon;
        _nameText.text = relic._displayName;
        _descriptionText.text = relic._description;

        _buyButton.onClick.RemoveAllListeners();
        _buyButton.onClick.AddListener(() => onBuy());
    }

    public void UpdateState(bool owned, bool canAfford, RelicSO relic)
    {
        _priceText.text = owned ? "Owned" : $"{relic._price.ToString()} Buy";
        _buyButton.interactable = !owned && canAfford;
    }
}