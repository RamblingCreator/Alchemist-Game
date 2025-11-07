using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System.Linq;

[CreateAssetMenu(fileName = "New Fixed Inventory", menuName = "FixedInventory")]

public class FixedInventory : ScriptableObject {

    public int width = 4;
    public int height = 6;

    //public List<InventorySlot> Container = new List<InventorySlot>();
    public InventorySlot[] Container = new InventorySlot[24];
    /* public Dictionary<ItemObject, int> items = new Dictionary<ItemObject, int>();
    public List<ItemObject> stuff = new List<ItemObject>(); */

    public FixedInventory() {
        Container = new InventorySlot[24];
    }

    public void addItem(ItemObject thing, int number) {
        /* bool hasItem = items.ContainsKey(thing);
        if (hasItem) {
            items[thing] += number;
        } else {
            items.Add(thing, number);
        }

        stuff.Add(thing); */


        for (int i = 0; i < Container.Length; i++) {
            if (Container[i].item == thing) {
                Container[i].amount += number;
                return;
            }
        }
        addNewItem(thing, number);
    }

    public InventorySlot addNewItem(ItemObject thing, int number) {
        for (int i = 0; i < Container.Length; i++) {
            if (Container[i].item == null) {
                Container[i].updateSlot(thing, number);
                return Container[i];
            }
        }
        return null; // inventory is full
    }

}




/* [System.Serializable]
public class InventorySlot {
    public ItemObject item;
    public int amount;

    public InventorySlot(ItemObject thing, int number) {
        item = thing;
        amount = number;
    }

    public void addToStack(int number) {
        amount += number;
    }
    public void updateSlot(ItemObject thing, int number) {
        item = thing;
        amount = number;
    }
} */