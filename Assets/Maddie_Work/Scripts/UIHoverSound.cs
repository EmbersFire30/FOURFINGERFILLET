using UnityEngine;
using UnityEngine.EventSystems;

// Put on a button: plays a Jenga block sound when the mouse moves onto it
public class UIHoverSound : MonoBehaviour, IPointerEnterHandler
{
    public void OnPointerEnter(PointerEventData eventData)
    {
        AudioManager.PlayHover();
    }
}
