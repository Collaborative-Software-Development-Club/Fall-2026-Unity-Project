using System;
using System.Collections.Generic;
using Unity.VisualScripting.FullSerializer;
using UnityEngine;

public class MachinePlace
{
    /// <summary>
    /// Fires after a machine is successfully placed on the belt, passing the data
    /// that was placed. The ConveyorGenerator subscribes to this to drive inbuilt
    /// machine progression (hand out the next machine box once the current one is placed).
    /// </summary>
    public static event Action<MachineData> OnMachinePlaced;

    /// <summary>
    /// THIS IS A VERY MUCH TEMP FILE AND SHOULD BE HEAVILY TWEAKED IN THE FUTURE
    /// </summary>
    /// <param name="conveyor"></param>
    /// <param name="machineData"></param>
    /// <param name="conveyorRenderer"></param>
    /// <param name="unboxableConveyorItem"></param>
    public static void Place(MachineData machineData, UnboxableConveyorItem unboxableConveyorItem)
    {
       /*
        * TODO: Implement complex place,
        * I.E. waiting for conveyor to free up
        * than placing the machine prefab right where the conveyor goes
        * than hooking into into the conveyor manager
        */

       ConveyorManager conveyorManager = GameManager.Instance.conveyorManager;

       ConveyorRenderer conveyorRenderer = FindConveyorUnder(unboxableConveyorItem);

       if (conveyorRenderer is null)
       {
           Debug.LogWarning($"[MachinePlace] No conveyor found under box '{machineData.name}'. Placement aborted.");
           return;
       }

       Machine newMachine = ItemFactory.CreateItemFromSO(machineData) as Machine;
       if (newMachine == null)
       {
           Debug.LogWarning($"[MachinePlace] CreateItemFromSO returned null/non-Machine for '{machineData.name}'. Placement aborted.");
           return;
       }

       if (!conveyorManager.ReplaceWithMachine(conveyorRenderer.GetConveyor(), newMachine))
       {
           Debug.LogWarning($"[MachinePlace] ReplaceWithMachine failed for '{machineData.name}' (conveyor not found in any chain). Placement aborted.");
           return;
       }

       Debug.Log($"[MachinePlace] Placing '{machineData.name}' as {newMachine.GetType().Name}. icon={(newMachine.GetIcon() != null ? newMachine.GetIcon().name : "NULL")}");

       // Grab the box's current sprite as a last-resort visual so a machine with no
       // art assigned still shows something instead of vanishing.
       Sprite boxSprite = null;
       SpriteRenderer boxRenderer = unboxableConveyorItem.GetSpriteRenderer;
       if (boxRenderer != null) boxSprite = boxRenderer.sprite;

       // Replace renderer with machine renderer
       GameObject rendererObj = conveyorRenderer.gameObject;
       Vector2 beltDirection = conveyorRenderer.GetDirection();
       MachineRenderer newMachineRenderer = rendererObj.AddComponent<MachineRenderer>();
       newMachineRenderer.Initialize(newMachine, beltDirection, ConveyorGenerator.ItemPrefab, boxSprite);
       conveyorRenderer.Destroy();
       unboxableConveyorItem.Destroy();

       OnMachinePlaced?.Invoke(machineData);
    }

    /// <summary>
    /// Finds the conveyor tile sitting under the box. Belt colliders are triggers,
    /// so the overlap query must explicitly include triggers; the no-filter overload
    /// depends on the project's global "Queries Hit Triggers" setting and was silently
    /// finding nothing, which is why most placements failed. Falls back to a point
    /// overlap at the box's center if the collider overlap comes up empty (e.g. the box
    /// is mid-transfer between two tiles).
    /// </summary>
    private static ConveyorRenderer FindConveyorUnder(UnboxableConveyorItem box)
    {
        Collider2D boxCollider = box.GetComponent<Collider2D>();

        ContactFilter2D filter = new ContactFilter2D();
        filter.useTriggers = true;
        filter.NoFilter();

        if (boxCollider != null)
        {
            List<Collider2D> contacts = new List<Collider2D>();
            boxCollider.Overlap(filter, contacts);

            foreach (Collider2D contact in contacts)
            {
                if (contact.TryGetComponent(out ConveyorRenderer conveyor))
                    return conveyor;
            }
        }

        // Fallback: the box may be between tiles, so probe its center point directly.
        Vector2 point = box.transform.position;
        List<Collider2D> atPoint = new List<Collider2D>();
        Physics2D.OverlapPoint(point, filter, atPoint);

        foreach (Collider2D contact in atPoint)
        {
            if (contact.TryGetComponent(out ConveyorRenderer conveyor))
                return conveyor;
        }

        return null;
    }
}
