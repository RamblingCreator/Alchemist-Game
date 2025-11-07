using UnityEngine;
using System.Collections.Generic;

public class TestingStation : CraftingStation {
    //public FlexibleInventory storedItems;

    // public Dictionary<ItemObject, int> items = new Dictionary<ItemObject, int>();
    // public List<ItemObject> items2 = new List<ItemObject>();
    public List<InventorySlot> items = new List<InventorySlot>();

    public Potion output;
    //public IngredientObject output2;
    void Start() {
        //output = new Potion() { id = 4 };
        items.Add(new InventorySlot(output, 1));
        /* if (openMenuEvent != null) {
            openMenuEvent.Invoke(this);
        } */
        //Character.OnPickupEvent();
        GameObject player = GameObject.Find("Player");
        /* Debug.Log(player.name);
        interact(player); */
            // player.GetComponent<Character>().getItem(output);
        
    }

    void Update() {

    }
    
    public override void interact(GameObject Player) {
        Player.GetComponent<Character>().getItem(output, 1);
    }
}
