using UnityEngine;
using UnityEngine.EventSystems;

public class DraggableIcon : MonoBehaviour,IBeginDragHandler,IDragHandler,IEndDragHandler
{
    public int characterId;
    private Canvas canvas;
    private RectTransform rectTransform;
    private CanvasGroup canvasGroup;
    private Vector3 startPosition;
    public Transform originalParent;  

    private void Start()
    {
        rectTransform = GetComponent<RectTransform>();
        canvasGroup = GetComponent<CanvasGroup>();
        canvas = GetComponentInParent<Canvas>();

        if (canvas == null)
        {
            canvas = FindObjectOfType<Canvas>();
        }
    }

    public void OnBeginDrag(PointerEventData eventData) {
        startPosition = rectTransform.position;
        originalParent = transform.parent;
        canvasGroup.alpha = 0.6f;
        canvasGroup.blocksRaycasts = false;
        transform.SetParent(canvas.transform);
    }

    public void OnDrag(PointerEventData eventData) {
        rectTransform.position = eventData.position;
    }

    public void OnEndDrag(PointerEventData eventData) {
        canvasGroup.alpha = 1f;
        canvasGroup.blocksRaycasts = true;
        if (transform.parent == canvas.transform) {
            rectTransform.position = startPosition;
            transform.SetParent(originalParent);
        }
    }
}
