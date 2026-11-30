using UnityEngine;
using UnityEngine.EventSystems;

public class ButtonEffects : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    public GameObject _descriptionPanel;

    public float _buttonSizeMultiplier = 1.3f;

    private Vector2 _originalSize;
    private RectTransform _rectTransform;

    private void Awake()
    {
        _rectTransform = GetComponent<RectTransform>();
        _originalSize = _rectTransform.localScale;
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        _rectTransform.localScale = _originalSize * _buttonSizeMultiplier;
        if (_descriptionPanel != null)
            _descriptionPanel.SetActive(true);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        _rectTransform.localScale = _originalSize;
        if (_descriptionPanel != null)
            _descriptionPanel.SetActive(false);
    }
}
