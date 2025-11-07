using UnityEngine;
using TMPro;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.UI;

public class DisplayInventory : MonoBehaviour {
    public FixedInventory inventory;
    public int X_PADDING;
    public int Y_PADDING;
    public int NUM_COLUMNS;
    public int X_START;
    public int Y_START;
    public GameObject slotTemplate;

    //public Dictionary<InventorySlot, GameObject> itemsDisplayed = new Dictionary<InventorySlot, GameObject>();
    //public Dictionary<ItemObject, GameObject> itemsDisplayed = new Dictionary<ItemObject, GameObject>();

    public Dictionary<GameObject, InventorySlot> itemsDisplayed = new Dictionary<GameObject, InventorySlot>();

    void Start() {
        createSlots();
    }
    void Update() {
        updateSlots();


    }

    public void updateSlots() {
        foreach (var slot in itemsDisplayed) {
            if (slot.Value.item != null) {
                //                Debug.Log(slot.Value.item.thumbnail);
                slot.Key.transform./* GetChild(0). */GetComponent<Image>().sprite = slot.Value.item.thumbnail;
                slot.Key.transform./* GetChild(0). */GetComponent<Image>().color = slot.Value.item.color;
                slot.Key.transform./* GetChild(0). */GetComponent<Image>().color = slot.Value.item.color;
                slot.Key.GetComponentInChildren<TextMeshProUGUI>().text = slot.Value.amount.ToString("n0");

            } else {
                slot.Key.GetComponentInChildren<TextMeshProUGUI>().text = "";
            }

        }
    }


    public void createSlots() {
        NUM_COLUMNS = inventory.width;
        //        Debug.Log(inventory.Container.Length);
        itemsDisplayed = new Dictionary<GameObject, InventorySlot>();
        for (int i = 0; i < inventory.Container.Length; i++) {

            var obj = Instantiate(slotTemplate, Vector3.zero, Quaternion.identity, transform);
            obj.GetComponent<RectTransform>().localPosition = getPosition(i);
            obj.GetComponentInChildren<TextMeshProUGUI>().text = inventory.Container[i].amount.ToString("n0");
            itemsDisplayed.Add(obj, inventory.Container[i]);

            if (inventory.Container[i].item != null) {
                obj.GetComponent<UnityEngine.UI.Image>().sprite = inventory.Container[i].item.thumbnail;

            }
        }
    }
    
    public Vector3 getPosition(int i) {
        return new Vector3(X_START + (X_PADDING * (i % NUM_COLUMNS)), Y_START + (-1 * Y_PADDING * (i / NUM_COLUMNS)), 0f);
    }

    /* public void updateDisplay() {

        int i = 0;
        foreach (var currentItem in inventory.items) {
            if (itemsDisplayed.ContainsKey(currentItem.Key)) {
                itemsDisplayed[currentItem.Key].GetComponentInChildren<TextMeshProUGUI>().text = currentItem.Value.ToString("n0");
            } else {
                var obj = Instantiate(slotTemplate, Vector3.zero, Quaternion.identity, transform);
                GameObject model = obj.transform.GetChild(1).gameObject;

                model.GetComponent<MeshFilter>().mesh = currentItem.Key.model;
                model.GetComponent<MeshRenderer>().material = currentItem.Key.material;
                model.transform.localScale = new Vector3(100, 100, 100);
                model.transform.Translate(0, currentItem.Key.model.bounds.extents.y, 0);

                obj.GetComponent<UnityEngine.UI.Image>().sprite = currentItem.Key.thumbnail;
                obj.GetComponent<UnityEngine.UI.Image>().color = currentItem.Key.material.color;
                obj.GetComponent<RectTransform>().localPosition = getPosition(i);
                obj.GetComponentInChildren<TextMeshProUGUI>().text = currentItem.Value.ToString("n0");
                itemsDisplayed.Add(currentItem.Key, obj);

            }
            i++;
        }

    } */

}
