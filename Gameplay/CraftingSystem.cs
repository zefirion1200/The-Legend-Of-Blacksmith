using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Showcase excerpt based on the crafting logic in ItemsSystem.
/// Depends on the project's inventory and crafting data classes.
/// </summary>
public class CraftingSystem : MonoBehaviour
{
    public bool HasIngredients(List<CraftIngredient> ingredients)
    {
        Dictionary<string, int> needed = new Dictionary<string, int>();

        foreach (CraftIngredient ingredient in ingredients)
        {
            if (needed.ContainsKey(ingredient.itemName))
                needed[ingredient.itemName] += ingredient.count;
            else
                needed.Add(ingredient.itemName, ingredient.count);
        }

        ButtonOfInventory[] slots = Resources.FindObjectsOfTypeAll<ButtonOfInventory>();

        foreach (ButtonOfInventory slot in slots)
        {
            if (slot.itemInSlot == "Null" || !needed.ContainsKey(slot.itemInSlot))
                continue;

            needed[slot.itemInSlot]--;

            if (needed[slot.itemInSlot] <= 0)
                needed.Remove(slot.itemInSlot);

            if (needed.Count == 0)
                return true;
        }

        return needed.Count == 0;
    }

    public bool ConsumeIngredients(List<CraftIngredient> ingredients)
    {
        if (!HasIngredients(ingredients))
            return false;

        Dictionary<string, int> toRemove = new Dictionary<string, int>();

        foreach (CraftIngredient ingredient in ingredients)
        {
            if (toRemove.ContainsKey(ingredient.itemName))
                toRemove[ingredient.itemName] += ingredient.count;
            else
                toRemove.Add(ingredient.itemName, ingredient.count);
        }

        ButtonOfInventory[] slots = Resources.FindObjectsOfTypeAll<ButtonOfInventory>();

        foreach (ButtonOfInventory slot in slots)
        {
            if (slot.itemInSlot == "Null" ||
                !toRemove.ContainsKey(slot.itemInSlot) ||
                toRemove[slot.itemInSlot] <= 0)
            {
                continue;
            }

            string itemName = slot.itemInSlot;
            slot.itemInSlot = "Null";
            slot.UpdateSlotText();
            toRemove[itemName]--;
        }

        return true;
    }

    public bool Craft(List<CraftIngredient> ingredients, CraftResult result)
    {
        if (!HasIngredients(ingredients))
        {
            Debug.Log("Not enough resources.");
            return false;
        }

        ButtonOfInventory emptySlot = FindEmptyInventorySlot(result.itemName);

        if (emptySlot == null)
        {
            Debug.Log("No inventory space for the crafted item.");
            return false;
        }

        if (!ConsumeIngredients(ingredients))
            return false;

        emptySlot.itemInSlot = result.itemName;
        emptySlot.UpdateSlotText();

        Debug.Log($"Crafted: {result.itemName}");
        return true;
    }

    // In the original project, empty-slot selection is handled by ItemsSystem.
    // This method is intentionally left as a dependency point for the showcase.
    private ButtonOfInventory FindEmptyInventorySlot(string itemName)
    {
        ButtonOfInventory[] slots = Resources.FindObjectsOfTypeAll<ButtonOfInventory>();

        foreach (ButtonOfInventory slot in slots)
        {
            if (!slot.lockSlot &&
                slot.itemInSlot == "Null" &&
                !slot.handSlot &&
                !slot.backSlot &&
                !slot.leftSlot &&
                !slot.rightSlot &&
                !slot.BucketSlotInFurnace &&
                !slot.backpackSlot &&
                slot.CanAcceptItem(itemName))
            {
                return slot;
            }
        }

        return null;
    }
}
