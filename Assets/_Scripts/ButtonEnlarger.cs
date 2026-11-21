using UnityEngine;
using UnityEngine.EventSystems;

public class ButtonEnlarger : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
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
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        _rectTransform.localScale = _originalSize;
    }
}
