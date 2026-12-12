using System.Collections.Generic;
using UnityEngine;

public static class IngredientPouch
{
    public class Item
    {
        public string name;
        public Color color;
        public GameObject source; 
    }

    static readonly List<Item> items = new List<Item>();

    public static int Count => items.Count;
    public static Item Peek => items.Count > 0 ? items[0] : null;

    public static void Add(Item item) => items.Add(item);

    public static Item Take()
    {
        if (items.Count == 0) return null;
        var first = items[0];
        items.RemoveAt(0);
        return first;
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetOnPlay() => items.Clear();
}
