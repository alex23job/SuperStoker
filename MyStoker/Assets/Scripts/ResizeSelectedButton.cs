using UnityEngine;
using UnityEngine.EventSystems;

public class ResizeSelectedButton : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler

{
    public void OnPointerEnter(PointerEventData eventData)
    {
        transform.localScale = new Vector3(1.03f, 1.03f, 1.03f);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        transform.localScale = new Vector3(1f, 1f, 1f);
    }
}
