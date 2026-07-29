using UnityEngine;
using UnityEngine.EventSystems;

public class ChoiceButton : MonoBehaviour,
    IPointerEnterHandler
{


    public void OnPointerEnter(PointerEventData eventData)
    {
        GameSystem.gameSystem.talkSystem.Select((RectTransform)transform);
    }
}