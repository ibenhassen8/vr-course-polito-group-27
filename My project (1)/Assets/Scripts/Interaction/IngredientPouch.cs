using System.Collections.Generic;
using UnityEngine;

// La "bisaccia" dell'apprendista: tiene gli ingredienti raccolti nel bosco.
// Non e' un Interactable: e' solo un piccolo contenitore di dati condiviso
// tra chi raccoglie (IngredientGather) e chi usa (CauldronBrew).
public static class IngredientPouch
{
    public class Item
    {
        public string name;
        public Color color;
        public GameObject source; // l'oggetto raccolto (nascosto), usato come modello da lanciare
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

    // Svuota la bisaccia a ogni avvio del Play (utile in Editor con "Enter Play Mode" veloce).
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetOnPlay() => items.Clear();
}
