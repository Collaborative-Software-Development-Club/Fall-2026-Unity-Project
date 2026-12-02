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
    private SpriteRenderer _renderer;
    
    private BoxCollider2D _collider;

    private void Start()
    {
       _collider = GetComponent<BoxCollider2D>(); 
       _renderer = GetComponent<SpriteRenderer>();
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

            // Lock the item to this tile's travel axis every step. The belt moves
            // along one axis, so the other axis should always sit on the tile's
            // centerline. Without this the drift carried in from the previous
            // (perpendicular) tile is never corrected, so items slide off at corners.
            KeepOnBeltAxis(item);

            Vector3 potentialPosition = item.transform.position;
            potentialPosition.x -= Math.Sign(GetDirection().x) * _collider.size.x / (i + 1); 
            potentialPosition.y -= Math.Sign(GetDirection().y) * _collider.size.y / (i + 1); 
                
            if(!item.gameObject.transform.position.Equals(potentialPosition))
                item.Move(GetDirection());
        }
    }

    // Snaps the item onto the centerline of the axis the belt is NOT moving along,
    // leaving its travel-axis position untouched so forward motion is unaffected.
    private void KeepOnBeltAxis(ConveyorItemRenderer item)
    {
        Vector2 dir = GetDirection();
        Vector3 pos = item.transform.position;

        if (dir.x != 0)       // moving horizontally -> lock Y to the tile centerline
            pos.y = transform.position.y;
        else if (dir.y != 0)  // moving vertically -> lock X to the tile centerline
            pos.x = transform.position.x;
        else
            return;           // no direction set, leave the item alone

        item.transform.position = pos;
    }

    private void OnTriggerStay2D(Collider2D other)
    {
        if (!other.TryGetComponent(out ConveyorItemRenderer itemRenderer) || itemRenderer.HasParent || _items.Contains(itemRenderer)) return;
        
        // Fixes items position
        var dir = GetDirection();
        
        var posX = transform.position.x;
        var posY = transform.position.y;
        
        if (dir.x != 0)
        {
            posY = transform.position.y;
            posX = dir.x > 0 
                ? transform.position.x - (_renderer.size.x * 0.5f) 
                : transform.position.x + (_renderer.size.x * 0.5f);
        }
        else if (dir.y != 0)
        {
            posX = transform.position.x;
            posY = dir.y > 0 
                ? transform.position.y - (_renderer.size.y * 0.5f) 
                : transform.position.y + (_renderer.size.y * 0.5f);
        }
        
        itemRenderer.GetComponent<Rigidbody2D>().MovePosition(new Vector2(posX, posY));
        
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
