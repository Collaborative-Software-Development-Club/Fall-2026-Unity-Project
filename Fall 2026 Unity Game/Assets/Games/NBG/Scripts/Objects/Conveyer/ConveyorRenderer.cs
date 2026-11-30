using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// This should be seen as a temp solution to rendering and shouldn't be kept forever, this should be replaced with sections controlling all items 
/// </summary>
[RequireComponent(typeof(Collider2D))]
public class ConveyorRenderer : PlaceableObj 
{
    private List<ConveyorItemRenderer> _items = new();
    private Conveyor _connectedConveyor;
    
    private BoxCollider2D _collider;

    private void Start()
    {
       _collider = GetComponent<BoxCollider2D>(); 
    }

    public void SetConveyor(Conveyor connectedConveyor)
    {
        _connectedConveyor = connectedConveyor;
    }

    public bool RemoveItem(ConveyorItemRenderer item)
    {
        return _items.Remove(item);
    }
    
    public Conveyor GetConveyor() => _connectedConveyor;

    private void FixedUpdate()
    {
        _items.RemoveAll(item => item is null); 
    
        if (_items.Count == 0) return;

        for (int i = 0; i < _items.Count; i++)
        {
            var item = _items[i];

            Vector3 potentialPosition = item.transform.position;
            potentialPosition.x -= Math.Sign(GetDirection().x) * _collider.size.x / (i + 1); 
            potentialPosition.y -= Math.Sign(GetDirection().y) * _collider.size.y / (i + 1); 
                
            if(!item.gameObject.transform.position.Equals(potentialPosition))
                item.Move(GetDirection());
        }
    }

    private void OnTriggerStay2D(Collider2D other)
    {
        if (!other.TryGetComponent(out ConveyorItemRenderer itemRenderer) || itemRenderer.HasParent) return;
        
        _items.Add(itemRenderer);
        itemRenderer.SetParentRenderer(this);
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (!other.TryGetComponent(out ConveyorItemRenderer itemRenderer) || !itemRenderer.IsParent(this)) return;
        
        _items.Remove(itemRenderer);
        itemRenderer.SetParentRenderer(null);
    }

    public void Destroy()
    {
        Destroy(this);
    }
}
