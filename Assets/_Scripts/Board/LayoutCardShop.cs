using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class LayoutCardShop : MonoBehaviour
{
    [SerializeField] private Image _image;
    [SerializeField] private TextMeshProUGUI _nameText;
    [SerializeField] private TextMeshProUGUI _descriptionText;
    [SerializeField] private Button _buyButton;
    [SerializeField] private TextMeshProUGUI _buyLabel;

    public void Init(BoardLayoutSO layout, System.Action onBuy)
    {
        _image.sprite = layout._displayImage;
        _nameText.text = layout._displayName;
        _descriptionText.text = layout._description;

        _buyButton.onClick.RemoveAllListeners();
        _buyButton.onClick.AddListener(() => onBuy());
    }

    public void UpdateState(bool owned, bool canAfford, BoardLayoutSO layout)
    {
        _buyLabel.text = owned ? "Added" : $"{layout._price.ToString()} Buy";
        _buyButton.interactable = !owned && canAfford;
    }
}