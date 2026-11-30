using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class Relic : MonoBehaviour
{
    [SerializeField] private Image _icon;
    [SerializeField] private TextMeshProUGUI _nameText;
    [SerializeField] private TextMeshProUGUI _descriptionText;

    public void Init(RelicSO relic)
    {
        _icon.sprite = relic._icon;
        _nameText.text = relic._displayName;
        _descriptionText.text = relic._description;
    }
}
