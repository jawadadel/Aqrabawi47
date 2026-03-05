using System.Collections.Generic;
using UnityEngine;

public class Inventory : MonoBehaviour
{
    public static Inventory Instance;

    private Dictionary<string, int> items = new Dictionary<string, int>();

    void Awake()
    {
        Instance = this;
        Debug.Log("Inventory system started!");
    }

    public void Add(string itemId, int amount)
    {
        Debug.Log("Add item called: " + itemId);

        if (!items.ContainsKey(itemId))
            items[itemId] = 0;

        items[itemId] += amount;

        Debug.Log(itemId + " total = " + items[itemId]);
    }

    public bool Remove(string itemId, int amount)
    {
        if (!items.ContainsKey(itemId)) return false;
        if (items[itemId] < amount) return false;

        items[itemId] -= amount;

        if (items[itemId] <= 0)
            items.Remove(itemId);

        return true;
    }

    public Dictionary<string, int> GetItems()
    {
        return items;
    }
}