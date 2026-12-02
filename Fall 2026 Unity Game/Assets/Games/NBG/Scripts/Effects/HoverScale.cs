using DG.Tweening;
using UnityEngine;
using UnityEngine.EventSystems;

public class HoverScale : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    private bool _scaled;

    [SerializeField] private float scaleSize = 1.2f;
    [SerializeField] private float scaleDuration = 0.3f;
    
    
    private void ScaleButton()
    {
        if (_scaled) return;
        
        transform.DOPunchScale(new Vector3(0.2f, 0.2f, 0), 0.25f, 1, 0.5f).OnComplete(() => _scaled= false);
        _scaled= true;
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        Debug.Log("Print hello world");
        transform.DOScale(scaleSize, scaleDuration);
    }
    
    public void OnPointerExit(PointerEventData eventData)
    {
        transform.DOScale(1f, scaleDuration);
    }
}
