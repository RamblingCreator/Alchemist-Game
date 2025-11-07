using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System.Linq;

[CreateAssetMenu(fileName = "New Flexible Inventory", menuName = "FlexibleInventory")]

public class FlexibleInventory : ScriptableObject {

    /*  public int width = 4;
     public int height = 6;
  */
    //public List<ItemSlot> Container = new List<ItemSlot>();
    //public Dictionary<ItemObject, int> Container = new Dictionary<ItemObject, int>();
    //public InventorySlot[] Container = new InventorySlot[24];
    //public Dictionary<ItemObject, int> items = new Dictionary<ItemObject, int>();
    public List<InventorySlot> items = new List<InventorySlot>();


    public void addItem(ItemObject thing, int number) {
        /* bool hasItem = items.ContainsKey(thing);
        if (hasItem) {
            items[thing] += number;
        } else {
            items.Add(thing, number);
        }

        stuff.Add(thing); */
        /* if (Container.ContainsKey(thing)) {
            Container[thing] += number;
        } else {
            Container.Add(thing, number);
        } */

        // Debug.Log("adding item: " + thing + ", " + number);


        if (items.Exists(x => x.item.Equals(thing))) {
            items[items.FindIndex(x => x.item.Equals(thing))].amount += number;

            // Debug.Log("item is in list " + thing + ", " + number);
        } else {
            items.Add(new InventorySlot(thing, number));

            // Debug.Log("adding to list " + thing + ", " + number);
        }
        /* Debug.Log("printing items");
        foreach (var item in items) {
            Debug.Log(item);
            
        } */
        /* for (int i = 0; i < Container.Count; i++) {
            if (Container[i].item == thing) {
                Container[i].amount += number;
                return;
            }
        } */
        //Container.Add(new ItemSlot(thing, number));
        //addNewItem(thing, number);
    }

    /*  public InventorySlot addNewItem(ItemObject thing, int number) {
         for (int i = 0; i < Container.Count; i++) {
             if (Container[i].item == null) {
                 Container[i].updateSlot(thing, number);
                 return Container[i];
             }
         }
         return null; // inventory is full
     } */

}


