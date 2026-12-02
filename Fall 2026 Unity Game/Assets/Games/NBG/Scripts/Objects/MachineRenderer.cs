using System;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class MachineRenderer : PlaceableObj
{
    private Machine _machine;
    private GameObject _itemPrefab;
    private float _elapsed;

    private List<ConveyorItemRenderer> _touchedItems = new();
    private readonly HashSet<ConveyorItemRenderer> _exitingItems = new();

    // The machine's own sprite, drawn on a child object above the belt so the
    // conveyor underneath stays visible instead of being overwritten.
    private SpriteRenderer _machineSpriteRenderer;

    // Sorting order for the machine sprite. Belts sit at their default order (0),
    // so anything above that puts the machine on top of the conveyor.
    private const int MachineSortingOrder = 10;

    // Target on-screen size (world units) for every machine's longest side. This
    // matches the furnace's tuned size (its sprite is 1032px at 200 PPU = 5.16 units
    // on its longest side), so every machine renders at the furnace's scale instead
    // of its own mismatched pixels-per-unit.
    private const float TargetMachineSize = 5.16f;

    public Machine GetMachine => _machine;

    public void SetMachine(Machine machine)
    {
        _machine = machine;
    }

    public void Initialize(Machine machine)
    {
        Initialize(machine, GetDirection(), ConveyorGenerator.ItemPrefab);
    }

    public void Initialize(Machine machine, Vector2 beltDirection, GameObject itemPrefab)
    {
        Initialize(machine, beltDirection, itemPrefab, null);
    }

    public void Initialize(Machine machine, Vector2 beltDirection, GameObject itemPrefab, Sprite fallbackSprite)
    {
        _machine = machine;
        _itemPrefab = itemPrefab;
        SetDirection(beltDirection.sqrMagnitude > 0.01f ? beltDirection.normalized : Vector2.right);
        SetMachineSprite(ResolveMachineSprite(machine, fallbackSprite));

        if (!_itemPrefab)
            Debug.LogError("Machine has no item prefab, so it cannot spawn output sprites.", this);
        
        _machine.OnOutputAdded += EmptyOutput;
        _machine.OnInputAdded += AddItem;
    }

    // Picks the best available sprite for the machine so it is never invisible:
    // the item icon, then MachineData.texture, then the box's sprite passed in by
    // the placer. Logs if none exist so missing art is obvious instead of blank.
    private Sprite ResolveMachineSprite(Machine machine, Sprite fallbackSprite)
    {
        Sprite icon = machine.GetIcon();
        if (icon != null) return icon;

        if (machine.GetData() is MachineData machineData && machineData.texture != null)
            return machineData.texture;

        if (fallbackSprite != null) return fallbackSprite;

        Debug.LogWarning($"[MachineRenderer] Machine '{machine.GetName()}' has no icon, texture, or fallback sprite; it will render blank. Assign an icon on its MachineData asset.", this);
        return null;
    }

    // Draws the machine sprite on a dedicated child renderer layered above the belt,
    // rather than overwriting the conveyor's own SpriteRenderer on this GameObject.
    // Also normalizes the child's scale so every machine renders at the same size
    // regardless of its source sprite's pixels-per-unit or resolution.
    private void SetMachineSprite(Sprite sprite)
    {
        if (_machineSpriteRenderer == null)
        {
            GameObject spriteObj = new GameObject("MachineSprite");
            spriteObj.transform.SetParent(transform, false);
            spriteObj.transform.localPosition = Vector3.zero;

            _machineSpriteRenderer = spriteObj.AddComponent<SpriteRenderer>();
            _machineSpriteRenderer.sortingOrder = MachineSortingOrder;
        }

        if (sprite == null) return;

        _machineSpriteRenderer.sprite = sprite;

        // Scale so the sprite's longest side equals TargetMachineSize in world units.
        // sprite.bounds.size is the sprite's size in world units at scale 1 (it already
        // accounts for pixels-per-unit), so dividing gives the uniform scale factor.
        Vector2 worldSize = sprite.bounds.size;
        float longestSide = Mathf.Max(worldSize.x, worldSize.y);
        if (longestSide <= 0f) return;

        float scale = TargetMachineSize / longestSide;
        _machineSpriteRenderer.transform.localScale = new Vector3(scale, scale, 1f);
    }

    private void EmptyOutput(ItemQuantity added)
    {
        if (added == null || added.IsEmpty() || added.Item == null) return;

        // TODO: Need to spawn box renderers if it's a box renderer
        ConveyorItemRenderer itemRenderer =  SpawnOutputRenderer();
        if (itemRenderer == null) return;

        _exitingItems.Add(itemRenderer);
        itemRenderer.DetachFromBelt();
        itemRenderer.SetItem(added.Item);
        itemRenderer.transform.position = (Vector2)transform.position + GetDirection() * 0.5f;
        itemRenderer.gameObject.SetActive(true);

        SpriteRenderer spriteRenderer = itemRenderer.GetSpriteRenderer;
        if (spriteRenderer != null)
            spriteRenderer.enabled = true;

        _touchedItems.Add(itemRenderer);
    }
    private ConveyorItemRenderer SpawnOutputRenderer()
    {
        if (_itemPrefab == null)
        {
            Debug.LogError("Machine has no item prefab, so it cannot spawn output sprites.", this);
            return null;
        }

        GameObject spawned = Instantiate(_itemPrefab);
        ConveyorItemRenderer itemRenderer = spawned.GetComponent<ConveyorItemRenderer>();
        if (itemRenderer != null) return itemRenderer;

        Debug.LogError("Item prefab has no ConveyorItemRenderer.", spawned);
        Destroy(spawned);
        return null;
    }

    private void AddItem(Item item)
    {
        // Should do a check to see if this is contained when added if not don't add it in should also stall conveyors
    }

    private void OnTriggerStay2D(Collider2D other)
    {
        if (!other.TryGetComponent(out ConveyorItemRenderer itemRenderer)) return;
        if (!_touchedItems.Contains(itemRenderer) || !itemRenderer.gameObject.activeInHierarchy) return;
        itemRenderer.Move(GetDirection());
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.TryGetComponent(out ConveyorItemRenderer itemRenderer) || _exitingItems.Contains(itemRenderer) || _touchedItems.Contains(itemRenderer) || !_machine.HasSpace()) return;
        
        _touchedItems.Add(itemRenderer);
        itemRenderer.gameObject.SetActive(false);
    }
    
    private void OnTriggerExit2D(Collider2D other)
    {
        if (!other.TryGetComponent(out ConveyorItemRenderer itemRenderer)) return;

        if (!itemRenderer.gameObject.activeInHierarchy && _touchedItems.Contains(itemRenderer))
            return;

        _touchedItems.Remove(itemRenderer);
        _exitingItems.Remove(itemRenderer);
    }
}
