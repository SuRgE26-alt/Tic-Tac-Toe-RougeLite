using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class BoardListEntry : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI _label;
    [SerializeField] private Button _editButton;
    [SerializeField] private Button _deleteButton;
    [SerializeField] private GameObject _editingMarker;

    public void Init(int index, bool isDefault, System.Action onEdit, System.Action onDelete)
    {
        _label.text = isDefault ? "Board 1 (Default)" : $"Board {index + 1}";
        _editButton.interactable = !isDefault;
        _deleteButton.interactable = !isDefault;

        _editButton.onClick.RemoveAllListeners();
        _editButton.onClick.AddListener(() => onEdit());
        _deleteButton.onClick.RemoveAllListeners();
        _deleteButton.onClick.AddListener(() => onDelete());
    }

    public void SetEditing(bool editing)
    {
        if (_editingMarker != null) _editingMarker.SetActive(editing);
    }
}