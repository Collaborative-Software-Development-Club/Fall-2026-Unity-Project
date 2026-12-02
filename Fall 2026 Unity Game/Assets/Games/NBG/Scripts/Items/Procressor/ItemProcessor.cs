using System.Collections.Generic;
using UnityEngine;

public abstract class ItemProcessor
{
    public abstract bool InsertInput(ItemData itemData);
    public abstract bool ProcessInput(Inventory input, Inventory output);
    public abstract bool CanAddItem(ItemData itemData);
    public abstract bool CanAddItem();

    // True if any of this machine's recipes use the item as an input, regardless of
    // whether there's room right now. Used to decide pass-through: an item no recipe
    // uses should be ejected, but one a recipe uses should wait for space, not eject.
    public abstract bool UsesItem(ItemData itemData);

    // True if taking this item in would let the machine finish a recipe right now
    // (on its own for single-input machines, or together with what's already buffered
    // for multi-input ones). Machines use this so they don't swallow an ingredient and
    // then sit on it forever when the rest of the recipe never shows up, which was
    // draining items off the belt. Defaults to UsesItem for processors that don't
    // need the stricter check.
    public virtual bool WouldCompleteRecipe(ItemData itemData) => UsesItem(itemData);

    // The recipe crafted by the most recent successful ProcessInput call, or null
    // if nothing was crafted. Used to report crafts to the recipe book.
    public Recipe LastCraftedRecipe { get; protected set; }
}
