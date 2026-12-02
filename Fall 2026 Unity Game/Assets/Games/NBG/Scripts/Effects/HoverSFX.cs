using UnityEngine;
using UnityEngine.EventSystems;

public class HoverSFX : MonoBehaviour, IPointerEnterHandler
{
    public void OnPointerEnter(PointerEventData eventData)
    {
        // TODO: Change to constant later
        AudioManager.Instance.PlaySfxClip(0);
    }
}
