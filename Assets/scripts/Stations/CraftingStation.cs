using UnityEngine;
using System;
using System.Collections.Generic;
using UnityEngine.Events;

public class CraftingStation : Interactible {
    //public Dictionary<string, IngredientObject> storedItems = new Dictionary<string, IngredientObject>();
    public static event Action<CraftingStation> openMenuEvent;
    //public UnityEvent<CraftingStation> openMenuEvent;

    public override void interact(GameObject Player) {
        if (openMenuEvent != null) {
            openMenuEvent.Invoke(this);
        }

    }

    void Start() {
        updateObj();
    }

    public virtual void checkAvailableSlots(ItemObject input) {

    }

    public virtual void updateObj() {

    }
}
