using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// Processor for machines whose recipes take more than one input (or output).
// Buffers whatever comes in and crafts a recipe once the buffer has all of its
// ingredients. Extra or unrelated items are left alone so a line never hard jams.
public class MultiItemProcessor : ItemProcessor
{
    private List<Recipe> _recipes;

    // Each recipe's ingredients as ItemData -> quantity needed
    private Dictionary<Recipe, Dictionary<ItemData, int>> _recipeInputs = new();

    // Recipes sorted most ingredients first, so the first match found is the most specific one
    private List<Recipe> _recipesBySpecificity;

    // Every ItemData any recipe uses as an input, so we can reject junk at the door
    private HashSet<ItemData> _usableInputs = new();

    // What's currently buffered, ItemData -> quantity. Mirrors the input inventory but as a map for quick matching
    private Dictionary<ItemData, int> _buffer = new();

    // Only re-check for a match when the buffer actually changed
    private bool _dirty = true;
    private Recipe _matchedRecipe;

    // Rotates which recipe wins when several are equally valid for the same buffer
    // (e.g. Steel Ingot can become a Steel Gear or a Steel Screw). Without rotation the
    // first one in the list always won, so the machine only ever made gears.
    private int _tieBreakRotation;

    public MultiItemProcessor(List<Recipe> recipes)
    {
        _recipes = recipes ?? new List<Recipe>();

        foreach (Recipe recipe in _recipes)
        {
            if (recipe == null) continue;

            var inputs = new Dictionary<ItemData, int>();
            foreach (ItemDataQuantity input in recipe.GetInputs)
            {
                if (input?.ItemData == null) continue;

                // Combine duplicate ingredient lines into one requirement
                inputs.TryGetValue(input.ItemData, out int existing);
                inputs[input.ItemData] = existing + input.Quantity;

                _usableInputs.Add(input.ItemData);
            }

            _recipeInputs[recipe] = inputs;
        }

        _recipesBySpecificity = _recipes
            .Where(r => r != null && _recipeInputs.ContainsKey(r))
            .OrderByDescending(r => _recipeInputs[r].Values.Sum())
            .ToList();
    }

    public override bool InsertInput(ItemData itemData)
    {
        // Only take items some recipe actually uses
        if (itemData == null) return false;
        if (!_usableInputs.Contains(itemData)) return false;

        _buffer.TryGetValue(itemData, out int existing);
        _buffer[itemData] = existing + 1;
        _dirty = true;
        return true;
    }

    public override bool ProcessInput(Inventory Input, Inventory Output)
    {
        LastCraftedRecipe = null;

        Recipe recipe = GetMatchedRecipe();
        if (recipe == null) return false;

        Dictionary<ItemData, int> requirements = _recipeInputs[recipe];

        // Don't craft unless the outputs have room, otherwise leave the inputs where they are
        if (!OutputsFit(recipe, Output)) return false;

        // Consume the ingredients from both the real inventory and the buffer
        foreach (KeyValuePair<ItemData, int> requirement in requirements)
        {
            if (!ConsumeFromInventory(Input, requirement.Key, requirement.Value))
            {
                // Buffer and inventory got out of sync, rebuild and bail without a half craft
                Resync(Input);
                return false;
            }

            _buffer.TryGetValue(requirement.Key, out int buffered);
            int remaining = buffered - requirement.Value;
            if (remaining > 0) _buffer[requirement.Key] = remaining;
            else _buffer.Remove(requirement.Key);
        }

        // Adding to Output raises OnItemAdded, which is what shows the item leaving
        foreach (ItemDataQuantity outputData in recipe.GetOutputs)
        {
            if (outputData?.ItemData == null) continue;

            for (int i = 0; i < outputData.Quantity; i++)
            {
                Item outputItem = ItemFactory.CreateItemFromSO(outputData.ItemData);
                if (outputItem == null) continue;
                Output.AddItemToInventory(outputItem);
            }
        }

        _dirty = true;
        LastCraftedRecipe = recipe;

        // Advance the tie-break rotation so the next craft prefers a different one of
        // the equally-valid recipes (gear this time, screw next time, etc.).
        _tieBreakRotation++;

        return true;
    }

    public override bool CanAddItem(ItemData itemData)
    {
        return itemData != null && _usableInputs.Contains(itemData);
    }

    public override bool UsesItem(ItemData itemData)
    {
        return itemData != null && _usableInputs.Contains(itemData);
    }

    // Take the item in only if some recipe still needs more of it than the buffer
    // already holds. This lets the machine collect the distinct ingredients a recipe
    // needs (so multi-item recipes still assemble and craft), but stops it from
    // sucking in extra copies of something it already has enough of, which was
    // hoarding items off the belt and slowly emptying the game.
    public override bool WouldCompleteRecipe(ItemData itemData)
    {
        if (itemData == null || !_usableInputs.Contains(itemData)) return false;

        foreach (Recipe recipe in _recipesBySpecificity)
        {
            Dictionary<ItemData, int> requirements = _recipeInputs[recipe];

            // This recipe has to use the incoming item for taking it to make sense.
            if (!requirements.TryGetValue(itemData, out int needed)) continue;

            _buffer.TryGetValue(itemData, out int have);

            // There's still a recipe that wants more of this item than we're holding.
            if (have < needed) return true;
        }

        return false;
    }

    public override bool CanAddItem()
    {
        // Keep taking input as long as there's a recipe that could use it
        return _usableInputs.Count > 0;
    }

    // Finds a recipe the buffer can satisfy, or null. Cached until the buffer changes.
    // Among recipes that are equally specific (same ingredient count) and all satisfied,
    // it rotates which one wins each craft so competing recipes on the same ingredient
    // (Steel Ingot -> Steel Gear vs Steel Ingot -> Steel Screw) both get made instead of
    // only ever the first in the list.
    private Recipe GetMatchedRecipe()
    {
        if (!_dirty) return _matchedRecipe;

        // Collect every recipe that could craft right now (satisfied and not holding
        // back for a bigger recipe in progress).
        List<Recipe> candidates = new List<Recipe>();
        int topSize = -1;

        foreach (Recipe recipe in _recipesBySpecificity)
        {
            if (!IsSatisfied(_recipeInputs[recipe])) continue;

            // Don't fire this recipe yet if a bigger recipe is already partly assembled
            // and firing this one would eat an ingredient that bigger recipe still needs.
            if (IsBlockedByLargerRecipeInProgress(recipe)) continue;

            int size = _recipeInputs[recipe].Values.Sum();

            // Prefer the most specific recipe. Once we've found candidates at the top
            // size, ignore smaller ones (they'd rob ingredients from the bigger craft).
            if (candidates.Count == 0)
            {
                topSize = size;
                candidates.Add(recipe);
            }
            else if (size == topSize)
            {
                candidates.Add(recipe);
            }
        }

        if (candidates.Count == 0)
            _matchedRecipe = null;
        else
            _matchedRecipe = candidates[_tieBreakRotation % candidates.Count];

        _dirty = false;
        return _matchedRecipe;
    }

    // True if some larger recipe (more ingredients) is partially assembled in the buffer
    // and the candidate recipe would consume one of that larger recipe's ingredients.
    // "Partially assembled" means the buffer already holds at least one of the larger
    // recipe's ingredients but not all of them, so it's actively being built toward.
    private bool IsBlockedByLargerRecipeInProgress(Recipe candidate)
    {
        Dictionary<ItemData, int> candidateInputs = _recipeInputs[candidate];
        int candidateSize = candidateInputs.Values.Sum();

        foreach (Recipe larger in _recipesBySpecificity)
        {
            if (ReferenceEquals(larger, candidate)) continue;

            Dictionary<ItemData, int> largerInputs = _recipeInputs[larger];
            if (largerInputs.Values.Sum() <= candidateSize) continue; // not actually larger

            bool partiallyAssembled = false;
            bool fullySatisfied = true;
            bool sharesIngredientWithCandidate = false;

            foreach (KeyValuePair<ItemData, int> req in largerInputs)
            {
                _buffer.TryGetValue(req.Key, out int have);
                if (have > 0) partiallyAssembled = true;
                if (have < req.Value) fullySatisfied = false;
                if (candidateInputs.ContainsKey(req.Key)) sharesIngredientWithCandidate = true;
            }

            // Only hold back for a bigger recipe that's genuinely in progress (has some
            // of its ingredients, not yet all) and that this candidate would rob.
            if (partiallyAssembled && !fullySatisfied && sharesIngredientWithCandidate)
                return true;
        }

        return false;
    }

    private bool IsSatisfied(Dictionary<ItemData, int> requirements)
    {
        foreach (KeyValuePair<ItemData, int> requirement in requirements)
        {
            _buffer.TryGetValue(requirement.Key, out int have);
            if (have < requirement.Value) return false;
        }
        return true;
    }

    private bool OutputsFit(Recipe recipe, Inventory Output)
    {
        // Count the free slots and which stackables already have a slot to grow into
        int freeSlots = 0;
        var stackableRoom = new HashSet<ItemData>();

        for (int i = 0; i < Output.Length; i++)
        {
            InventorySlot slot = Output.GetItemAt(i);
            if (slot?.GetItem() == null || slot.GetQuantity() <= 0)
            {
                freeSlots++;
                continue;
            }

            if (slot.GetItem().GetStackable())
                stackableRoom.Add(slot.GetItem().GetData());
        }

        int slotsNeeded = 0;
        foreach (ItemDataQuantity outputData in recipe.GetOutputs)
        {
            if (outputData?.ItemData == null) continue;

            // A stackable output that already has a stack doesn't need a new slot
            if (outputData.ItemData.isStackable && stackableRoom.Contains(outputData.ItemData))
                continue;

            slotsNeeded++;
        }

        return slotsNeeded <= freeSlots;
    }

    private bool ConsumeFromInventory(Inventory Input, ItemData itemData, int quantity)
    {
        int remaining = quantity;

        for (int i = 0; i < Input.Length && remaining > 0; i++)
        {
            InventorySlot slot = Input.GetItemAt(i);
            Item item = slot?.GetItem();
            if (item == null || slot.GetQuantity() <= 0) continue;
            if (!Equals(item.GetData(), itemData)) continue;

            int take = Mathf.Min(remaining, slot.GetQuantity());
            Input.RemoveFromSlot(i, take);
            remaining -= take;
        }

        return remaining == 0;
    }

    // Rebuilds the buffer from the inventory if the two ever drift apart
    private void Resync(Inventory Input)
    {
        _buffer.Clear();
        for (int i = 0; i < Input.Length; i++)
        {
            InventorySlot slot = Input.GetItemAt(i);
            Item item = slot?.GetItem();
            if (item == null || slot.GetQuantity() <= 0) continue;

            ItemData data = item.GetData();
            if (data == null) continue;

            _buffer.TryGetValue(data, out int existing);
            _buffer[data] = existing + slot.GetQuantity();
        }
        _dirty = true;
    }
}
