using UnityEngine;
using UnityEngine.EventSystems;

public class FormationSlot : MonoBehaviour,IDropHandler
{
    public int positionIndex;

    public void OnDrop(PointerEventData eventData) {
        DraggableIcon draggable =eventData.pointerDrag?.GetComponent<DraggableIcon>();
        if (draggable != null) {

            draggable.originalParent = transform;
            draggable.transform.SetParent(transform);
            draggable.GetComponent<RectTransform>().localPosition = Vector3.zero;

            var player = GameObject.FindGameObjectWithTag("Player");
            var stats = player.GetComponent<PlayerStatsContainer>().stats;
            stats.currentFormationIndex = positionIndex;
        }
    }
}
