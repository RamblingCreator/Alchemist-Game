using UnityEngine;
using System.Collections.Generic;

public class Storage : CraftingStation {
    //public FlexibleInventory storedItems;

    // public Dictionary<ItemObject, int> items = new Dictionary<ItemObject, int>();
    // public List<ItemObject> items2 = new List<ItemObject>();
    public List<InventorySlot> items = new List<InventorySlot>();

    /* public Potion output;
    public IngredientObject output2; */
    void Start() {
        items.Add(new InventorySlot(new Potion(), 3));
    }


    public void addItem(ItemObject thing, int number) {
        if (items.Exists(x => x.item.Equals(thing))) {
            items[items.FindIndex(x => x.item.Equals(thing))].amount += number;
        } else {
            items.Add(new InventorySlot(thing, number));
        }
    }

    public void addItem(ItemSlot slot) {
        addItem(slot.item, slot.amount);
    }


    void Update() {

    }
}
