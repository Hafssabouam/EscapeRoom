using System;
using System.Collections.Generic;
using UnityEngine;

public class Inventory : MonoBehaviour
{
    private Dictionary<string, int> items = new Dictionary<string, int>();

    // Kay3lem ay script mhtem mli tzad chi haja
    public event Action<string> ItemAdded;

    public void AddItem(string itemId)
    {
        if (items.ContainsKey(itemId))
        {
            items[itemId]++;
        }
        else
        {
            items.Add(itemId, 1);
        }

        Debug.Log("Item collected: " + itemId);

        ItemAdded?.Invoke(itemId);
    }

    public bool HasItem(string itemId)
    {
        return items.ContainsKey(itemId) && items[itemId] > 0;
    }

    public bool RemoveItem(string itemId)
    {
        if (!HasItem(itemId))
            return false;

        items[itemId]--;

        if (items[itemId] == 0)
            items.Remove(itemId);

        return true;
    }
}