using System.Collections.Generic;
using UnityEngine;

public abstract class ItemProcessor
{
    public abstract bool InsertInput(ItemData itemData);
    public abstract bool ProcessInput(Inventory input, Inventory output);
    public abstract bool CanAddItem(ItemData itemData);
    public abstract bool CanAddItem();

    // The recipe crafted by the most recent successful ProcessInput call, or null
    // if nothing was crafted. Used to report crafts to the recipe book.
    public Recipe LastCraftedRecipe { get; protected set; }
}
