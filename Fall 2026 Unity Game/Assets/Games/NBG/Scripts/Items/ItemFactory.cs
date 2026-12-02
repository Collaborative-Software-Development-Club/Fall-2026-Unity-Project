using System;
using UnityEngine;

public static class ItemFactory
{
    /// <summary>
    /// Creates a runtime Item from ItemData as a GameObject with a component.
    /// All implemented items (Machine, Brainrot, Lootbox) are MonoBehaviours.
    /// Tool, Seed, and Contract are not implemented yet and throw exceptions.
    /// </summary>
    public static Item CreateItemFromSO(ItemData data)
    {
        if (data is null) return null;

        switch (data.type)
        {
            case ItemType.None:
                //Debug.LogWarning($"Cannot create an item of type {data.type}");
                return null;

            case ItemType.Machine:
                if (data is not MachineData machineData) throw new InvalidCastException("ItemData is not MachineData");

                // Heating machines own the heat behavior; everything else is a plain machine.
                if (machineData is HeatingMachineData heatingMachineData)
                    return new HeatingMachine(heatingMachineData);

                // Build the concrete machine for this process type so each
                // machine is its real subclass, not a generic Machine.
                return CreateMachine(machineData);
            case ItemType.Processable:
                if (data is not ProcessableData processableData) throw new InvalidCastException("ItemData is not ProcessableData");

                // Only heated processables carry heat.
                if (processableData is HeatedItemData heatedItemData)
                    return new HeatedItem(heatedItemData);

                Processable processable = new Processable(processableData);
                return processable;
            case ItemType.Box:
                if (data is not BoxData boxData) throw new InvalidCastException("ItemData is not BoxData");
                
                Box box = new Box(boxData);
                return box;
            default:
                throw new ArgumentOutOfRangeException($"Unhandled ItemType: {data.type}");
        }
    }

    // Maps a machine's process type to its concrete subclass. Falls back to the
    // base Machine for machineType.None or any type without a dedicated class.
    private static Machine CreateMachine(MachineData machineData)
    {
        switch (machineData.processType)
        {
            case machineType.Furnace:  return new Furnace(machineData);
            case machineType.Hammer:   return new Hammer(machineData);
            case machineType.Crucible: return new Crucible(machineData);
            case machineType.Grinder:  return new Grinder(machineData);
            case machineType.Mixer:    return new Mixer(machineData);
            default:                   return new Machine(machineData);
        }
    }

    public static GameObject CreateItemHolder(ItemData data)
    {
        if (data == null) return null;
        Item item = CreateItemFromSO(data);
        
        return ItemHolder.CreateObj(item);
    }
}