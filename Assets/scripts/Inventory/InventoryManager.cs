using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections.Generic;
using TMPro;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class InventoryManager : MonoBehaviour {
    public FlexibleInventory inventory;
    public GameObject inventoryMenu;
    public GameObject inventorySlots;
    //public GameObject focusedItem;

    public GameObject focusName;
    public GameObject focusText;
    public GameObject focusImage;

    public GameObject slotTemplate;
    private bool menuOpen;
    /*  private float width; */
    public Dictionary<GameObject, ItemSlot> itemsDisplayed = new Dictionary<GameObject, ItemSlot>();
    public List<GameObject> itemSlots = new List<GameObject>();



    void Start() {

        /* inventorySlots = inventoryMenu.transform.Find("InventorySlots").gameObject;
        width = inventorySlots.GetComponent<RectTransform>().sizeDelta.x; */


        /* for (int i = 0; i < inventory.Container.Count; i++) {
            var obj = Instantiate(slotTemplate, Vector3.zero, Quaternion.identity, inventorySlots.transform);
            obj.GetComponentInChildren<TextMeshProUGUI>().text = inventory.Container[i].amount.ToString("n0");
            itemsDisplayed.Add(obj, inventory.Container[i]);
            itemSlots.Add(obj);

            if (inventory.Container[i].item != null) {
                obj.GetComponent<Image>().sprite = inventory.Container[i].item.thumbnail;
            }
            obj.GetComponent<ItemSlot>().item = inventory.Container[i].item;
            obj.GetComponent<ItemSlot>().amount = inventory.Container[i].amount;
            //displayNewItem(inventory.Container[i].item, inventory.Container[i].amount);
        } */
        Debug.Log("loading items: " + inventory.items.Count);
        foreach (var currentItem in inventory.items) {
            //foreach (var currentItem in inventory.Container) {
            displayNewItem(currentItem.item, currentItem.amount);
            Debug.Log(currentItem.item + ": " + currentItem.amount);
            /* var obj = Instantiate(slotTemplate, Vector3.zero, Quaternion.identity, inventorySlots.transform);
            obj.GetComponentInChildren<TextMeshProUGUI>().text = currentItem.Value.ToString("n0");
            //itemsDisplayed.Add(obj, inventory.Container[i]);
            itemSlots.Add(obj);


            obj.GetComponent<Image>().sprite = currentItem.Key.thumbnail;

            obj.GetComponent<ItemSlot>().item = currentItem.Key;
            obj.GetComponent<ItemSlot>().amount = currentItem.Value; */
            //displayNewItem(inventory.Container[i].item, inventory.Container[i].amount);
        }

    }

    void Update() {

    }

    public void onToggleInventory(InputAction.CallbackContext context) {
        if (menuOpen) {
            Time.timeScale = 1;
            inventoryMenu.SetActive(false);
            menuOpen = false;
            Cursor.lockState = CursorLockMode.Locked;
        } else {
            Time.timeScale = 0;
            inventoryMenu.SetActive(true);
            menuOpen = true;
            Cursor.lockState = CursorLockMode.None;
        }

    }

    private void OnEnable() {
        Character.OnPickupEvent += pickupItem;
        ItemSlot.OnSlotSelected += slotSelected;
    }

    private void OnDisable() {
        Character.OnPickupEvent -= pickupItem;
        ItemSlot.OnSlotSelected -= slotSelected;
    }

    public void pickupItem(ItemObject newItem, int amount) {
        for (int i = 0; i < itemSlots.Count; i++) {
            ItemSlot thisSlot = itemSlots[i].GetComponent<ItemSlot>();
            if (thisSlot.item == newItem) {
                thisSlot.amount += amount;

                itemSlots[i].GetComponentInChildren<TextMeshProUGUI>().text = thisSlot.amount.ToString("n0");
                return;
            }

        }
        displayNewItem(newItem, amount);
    }

    public void displayNewItem(ItemObject newItem, int amount) {
        GameObject obj = Instantiate(slotTemplate, Vector3.zero, Quaternion.identity, inventorySlots.transform);
        //obj.transform.localScale = new Vector3(1.5f, 1.5f, 1.5f);
        obj.GetComponentInChildren<TextMeshProUGUI>().text = amount.ToString("n0");
        /* obj.GetComponent<ItemSlot>();
        itemsDisplayed.Add(obj, new ItemSlot(newItem, amount)); */
        itemSlots.Add(obj);
        if (newItem != null) {
            obj.GetComponent<Image>().sprite = newItem.thumbnail;
            obj.GetComponent<Image>().color = newItem.color;

        }
        obj.GetComponent<ItemSlot>().item = newItem;
        obj.GetComponent<ItemSlot>().amount = amount;
    }


    public void slotSelected(ItemSlot selection) {
        focusText.GetComponent<TextMeshProUGUI>().text = selection.item.description;
        focusName.GetComponent<TextMeshProUGUI>().text = selection.item.name;

        focusText.GetComponent<TextMeshProUGUI>().text = selection.item.description;
        focusImage.GetComponent<Image>().sprite = selection.item.thumbnail;
        focusImage.GetComponent<Image>().color = selection.item.color;

    }



    /* public void deselectAll() {
        for (int i = 0; i < itemsDisplayed.Count; i++) {
            itemSlots[i].GetComponent<ItemSlot>().deselect();
        }
    } */

}
