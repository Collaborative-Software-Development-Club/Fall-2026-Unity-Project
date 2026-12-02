using System.Collections.Generic;
using Unity.VisualScripting.FullSerializer;
using UnityEngine;

// Processor for machines whose recipes are strictly one input to one output.
// Crafting is driven by whatever item is actually sitting in input slot 0, so the
// output always matches the real input instead of a separately tracked value that
// could drift out of sync.
public class SingleItemProcessor : ItemProcessor
{
    private readonly List<Recipe> _recipes;

    // Input ItemData -> output ItemData
    private readonly Dictionary<ItemData, ItemData> _outputByInput = new();

    // Input ItemData -> the recipe, so a successful craft can be reported
    private readonly Dictionary<ItemData, Recipe> _recipeByInput = new();

    // The item currently held for processing. Mirrors input slot 0.
    private ItemData _held;

    public SingleItemProcessor(List<Recipe> recipes)
    {
        _recipes = recipes ?? new List<Recipe>();

        foreach (Recipe recipe in _recipes)
        {
            if (recipe == null || recipe.GetInputs.Count == 0 || recipe.GetOutputs.Count == 0)
                continue;

            ItemData input = recipe.GetInputs[0].ItemData;
            if (input == null) continue;

            _outputByInput[input] = recipe.GetOutputs[0].ItemData;
            _recipeByInput[input] = recipe;

            if (recipe.GetInputs.Count > 1)
                Debug.LogWarning($"{recipe.name} has more than 1 input in a single item processor");
            if (recipe.GetOutputs.Count > 1)
                Debug.LogWarning($"{recipe.name} has more than 1 output in a single item processor");
        }
    }

    public override bool InsertInput(ItemData itemData)
    {
        // Only hold one item at a time, and only one this machine has a recipe for.
        if (_held != null) return false;
        if (itemData == null || !_outputByInput.ContainsKey(itemData)) return false;

        _held = itemData;
        return true;
    }

    public override bool ProcessInput(Inventory input, Inventory output)
    {
        LastCraftedRecipe = null;

        // Drive everything from the real item in slot 0 so the output can never
        // be for a different item than the one being consumed.
        InventorySlot slot = input.GetItemAt(0);
        Item slotItem = slot?.GetItem();
        if (slotItem == null || slot.GetQuantity() <= 0) return false;

        ItemData inputData = slotItem.GetData();
        if (inputData == null || !_outputByInput.TryGetValue(inputData, out ItemData outputData))
            return false;

        Item outputItem = ItemFactory.CreateItemFromSO(outputData);
        if (outputItem == null) return false;

        // Adding to output raises OnItemAdded, which is what shows the item leaving.
        int addedIndex = output.AddItemToInventory(outputItem);
        if (addedIndex < 0) return false;

        input.RemoveFromSlot(0, 1);
        LastCraftedRecipe = _recipeByInput.GetValueOrDefault(inputData);

        // Clear the held item only when the slot is now empty.
        InventorySlot remaining = input.GetItemAt(0);
        if (remaining?.GetItem() == null || remaining.GetQuantity() <= 0)
            _held = null;

        return true;
    }

    public override bool CanAddItem(ItemData itemData)
    {
        return _held == null && itemData != null && _outputByInput.ContainsKey(itemData);
    }

    public override bool CanAddItem()
    {
        return _held == null;
    }

    public override bool UsesItem(ItemData itemData)
    {
        return itemData != null && _outputByInput.ContainsKey(itemData);
    }
}
