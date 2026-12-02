using System;
using System.Collections.Generic;
using System.Linq;
using JetBrains.Annotations;
using UnityEngine;

public class Machine : Item, IConveyorable 
{
    private const int ProcessTicks = 2;

    private MachineData machineData => data as MachineData;

    protected Inventory Input;
    protected Inventory Output;

    private List<ItemQuantity> _pendingOutputs;
    private int _ticksRemaining;
    
    public Action<Recipe, MachineData> OnCraft;
    public Action<Item> OnInputAdded;
    public Action<ItemQuantity> OnOutputAdded;

    private Dictionary<ItemData, List<Recipe>> _currentAvailableRecipes;
    private Recipe _currentCraftableRecipe;
    
    private ItemProcessor _processor;
    
    /// <summary>
    /// Function for retrieving the machine's data
    /// </summary>
    /// <returns></returns>
    public override ItemData GetData()
    {
        return machineData;
    }

    // Function for retrieving the type this machine is.
    public machineType GetMachineType() 
    {
        return machineData.processType;
    }

    // Function for retrieving the input inventory of this machine.
    public Inventory GetInputInventory()
    {
        return Input;
    }
    // Function for retrieving the output inventory of this machine.
    public Inventory GetOutputInventory()
    {
        return Output;
    }
    // Function for retrieving items found within Input.
    public Item GetInputFromSlot(int slot)
    { 
        return Input.GetItemAt(slot).GetItem();
    }

    // Function for retrieving items found within Output.
    public Item GetOutputFromSlot(int slot)
    {
        return Output.GetItemAt(slot).GetItem();
    }

    /// <summary>
    /// Function for adding an item to the input inventory of this machine.
    /// Returns true if successful, false if the input inventory is full.
    /// </summary>
    /// <param name="item">The item to add.</param>
    /// <param name="quantity">The quantity of the item to add. Defaults to 1.</param>
    /// <returns>
    /// True if successful; otherwise false.
    /// </returns>
    public bool AddItemToInput(Item item, int quantity = 1)
    {
        if (item == null) return false;

        // Items this machine can't process are sent straight through to the output
        // so they ride back onto the belt instead of jamming the line. "Can't process"
        // means no recipe here uses the item (a non-processable, or a processable this
        // machine doesn't care about). Items a recipe does use wait for space instead.
        bool machineUsesItem = item is Processable && _processor.UsesItem(item.GetData());
        if (!machineUsesItem)
            return AddItemToOutput(item, quantity);

        int newIndex = -1;

        if (_processor.InsertInput(item.GetData()))
        {
            newIndex = Input.AddItemToInventory(item, quantity);
            OnInputAdded?.Invoke(item);
        }

        return newIndex > -1;
    }

    public bool AddItemToInput(ItemQuantity itemQuantity)
    {
        return AddItemToInput(itemQuantity.Item, itemQuantity.Quantity);
    }

    /// <summary>
    /// Function for adding an item to the output inventory of this machine.
    /// Returns true if successful, false if the output inventory is full.
    /// </summary>
    /// <param name="item">The item to add.</param>
    /// <param name="quantity">The quantity of the item to add. Defaults to 1.</param>
    /// <returns>
    /// True if successful; otherwise false.
    /// </returns>
    public bool AddItemToOutput(Item item, int quantity = 1)
    {
        int newIndex = Output.AddItemToInventory(item, quantity);

        return newIndex > -1;
    }

    /// <summary>
    /// Function for removing an item from the input inventory of this machine.
    /// Returns true if successful, false if the input inventory is empty or does not contain the item.
    /// </summary>
    /// <param name="item">The item to remove.</param>
    /// <param name="quantity">The quantity of the item to remove. Defaults to 1.</param>
    /// <returns>
    /// True if successful; otherwise false.
    /// </returns>
    public bool RemoveItemFromInput(Item item, int quantity = 1)
    {
        int index = -1;
        for (int i = 0; i < Input.Length && index == -1; i++)
        {
            var slotItem = Input.GetItemAt(i);
            if (slotItem != null && slotItem.GetItem() == item) 
                index = i;
        }

        if (index == -1)
        {
            Debug.LogWarning($"Item {item.GetName()} not found in input inventory!");
            return false;
        }

        InventorySlot removed = Input.RemoveFromSlot(index, quantity);

        return removed != null && removed.GetQuantity() > 0;
    }

    /// <summary>
    /// Function for removing an item from the output inventory of this machine.
    /// Returns true if successful, false if the output inventory is empty or does not contain the item.
    /// </summary>
    /// <param name="item">The item to remove.</param>
    /// <param name="quantity">The quantity of the item to remove. Defaults to 1.</param>
    /// <returns>
    /// True if successful; otherwise false.
    /// </returns>

    // TODO: Need to change back to RemoveItemFromInventory, RemoveFromSlot is a very temp fix
    public InventorySlot RemoveItemFromOutput(int index, int quantity = 1)
    {
        var removed = Output.RemoveFromSlot(index, quantity);

        return removed;
    }
    public Machine(MachineData itemData)
    {
        data = itemData;
        
        int inputSize = Mathf.Max(0, machineData.inputCount);
        Input = new Inventory(inputSize);

        int outputSize = Mathf.Max(0, machineData.outputCount);
        Output = new Inventory(outputSize);

        if (machineData.processType == machineType.None)
            Debug.LogWarning($"{machineData.name} has no machine type.");

        bool areRecipesOneToOne = machineData.recipes.All(recipe => recipe.GetInputs.Count <= 1 && recipe.GetOutputs.Count <= 1);

        if (areRecipesOneToOne)
            _processor = new SingleItemProcessor(machineData.recipes);
        else
            _processor = new MultiItemProcessor(machineData.recipes);

        Output.OnItemAdded += (ItemQuantity itemQuantity) =>
        {
            OnOutputAdded?.Invoke(itemQuantity);
        };
    }
    public Machine(MachineData itemData, string itemName) : this(itemData)
    {
        Name = itemName;
    }

    public bool PerformOperation()
    {
        // TODO: Add a timer / operation time
        bool crafted = _processor.ProcessInput(Input, Output);

        // Report the craft so the recipe book can record it.
        if (crafted && _processor.LastCraftedRecipe != null)
        {
            OnCraft?.Invoke(_processor.LastCraftedRecipe, machineData);
            Debug.Log($"[CRAFT] {machineData.name} crafted {_processor.LastCraftedRecipe.name}");
        }

        return crafted;
    }

    // TODO: Abstract out in the future to have a in-between to the conveyor ( THIS IS GOOD ENOUGH FOR THE PRESENTATION )

    #region ConveyorInteraction 

    public int GetSize() => Input.Length;
    public bool AddItemQuantityToPart(ItemQuantity itemQuantity)
    {
        return AddItemToInput(itemQuantity);
    }

    public ItemQuantity RemoveLastItemFromPart()
    {
        for (int i = 0; i < Output.Length; i++)
        {
            InventorySlot slot = Output.GetItemAt(i);
            if (slot?.GetItem() == null || slot.GetQuantity() <= 0) continue;

            Item item = slot.GetItem();
            int quantity = slot.GetQuantity();
            Output.RemoveFromSlot(i, quantity);
            OnItemRemovedFromOutput(item);
            return new ItemQuantity(item, quantity);
        }

        return null;
    }

    /// <summary>
    /// Hook called as an item leaves the output. Base machines do nothing;
    /// subclasses (e.g. HeatingMachine) override this to act on the outgoing item.
    /// </summary>
    protected virtual void OnItemRemovedFromOutput(Item item)
    {
    }

    public bool DoAction(IConveyorable nextConveyorable)
    {
        bool crafted = PerformOperation();
        
        if (nextConveyorable == null || !nextConveyorable.HasSpace())
            return false;

        ItemQuantity outputItem = RemoveLastItemFromPart();
        if (outputItem == null || outputItem.IsEmpty())
            return false;

        if (nextConveyorable.AddItemQuantityToPart(outputItem))
            return true;

        return false;
    }

    public bool HasSpace()
    {
        if (!_processor.CanAddItem()) return false; 
        
        for (int i = 0; i < Input.Length; i++)
        {
            InventorySlot slot = Input.GetItemAt(i);
            if (slot == null || slot.GetItem() == null || slot.GetQuantity() <= 0)
                return true;
        }

        return false;
    }

    /// <summary>
    /// True if this machine should take the item in right now. A machine only accepts
    /// an item when doing so lets it finish a recipe (immediately for single-input
    /// machines, or together with buffered ingredients for multi-input ones). Items it
    /// can't yet complete a recipe with pass through on the belt instead of being taken
    /// in and hidden, which kept draining items out of play.
    /// </summary>
    public bool CanAccept(Item item)
    {
        return item is Processable && _processor.WouldCompleteRecipe(item.GetData());
    }

    public bool IsEmpty() => Input.IsEmpty() && Output.IsEmpty();

    #endregion
}
