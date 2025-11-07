using UnityEngine;
using UnityEngine.EventSystems;
using System;

using UnityEngine.InputSystem;
using System.Collections.Generic;
using TMPro;
using UnityEngine.UI;
using UnityEngine.Events;
public class ItemSlot : MonoBehaviour, IPointerClickHandler, IPointerEnterHandler, IPointerExitHandler, IEndDragHandler, IDragHandler, IBeginDragHandler {
    public ItemObject item;
    public Potion potion;
    public int amount;

    public GameObject selectedShader;
    Color selectedColor = new Color(1, 0.7219756f, 0.4748427f, 0.3294118f); //FFB879
    Color backgroundColor = new Color(0.8632076f, 0.9702145f, 1, 0.254902f); //DCF7FF
    public GameObject itemImage;
    public GameObject extraImage;
    public GameObject liquidLayers;
    public bool isSelected;

    public Vector2 initialPos;
    public bool hasLabel;

    //private InventoryManager manager;
    public static event Action<ItemSlot> OnSlotSelected;
    public static event Action<ItemSlot> OnRemove;
    public static event Action<ItemSlot> OnHover;

    private bool mouse_over = false;

    public bool isFixed;
    public bool isDroppable;
    public string droppableType;
    private GameObject DraggingIcon;

    bool isDragging = false;
    public ItemSlot dropTarget;
    public string stationSlot;
    public GameObject dragPrefab;

    void Update() {
        if (mouse_over || OnRemove != null) {
            //Debug.Log("Mouse Over");
        }
    }

    public void OnPointerEnter(PointerEventData eventData) {
        mouse_over = true;
        //Debug.Log("Mouse enter");
        OnHover(this);
    }

    public void OnPointerExit(PointerEventData eventData) {
        mouse_over = false;
        //Debug.Log("Mouse exit");
        OnHover(null);
    }


    public void addToStack(int number) {
        amount += number;
    }

    public void resetSlot() {
        item = new ItemObject();
        potion = new Potion();
        Transform liquidChild = gameObject.transform.Find("Liquid");
        if (liquidChild != null) {
            liquidChild.gameObject.SetActive(false);

        }
        amount = 0;
        updateObject();
    }

    public void updateSlot(ItemObject thing, int number) {
        item = thing;
        amount = number;

        if (thing.GetType() == typeof(Potion)) {
            potion = (Potion)thing;
        }
        updateObject();
    }
    public void OnPointerClick(PointerEventData eventData) {
        //Debug.Log("clicked");
        if (eventData.button == PointerEventData.InputButton.Left) {
            OnLeftClick();
        } else if (eventData.button == PointerEventData.InputButton.Right) {

        }
    }

    public void updateObject() {
        GameObject slot = gameObject;
        slot = itemImage;

        if (extraImage == null) {
            Debug.Log("no extra image at " + gameObject.name);
        }
        if (item.id == -1) {
            /* obj.GetComponent<ItemSlot>();
            itemsDisplayed.Add(obj, new ItemSlot(newItem, amount)); */
            itemImage.GetComponent<Image>().sprite = null;
            itemImage.GetComponent<Image>().color = Color.grey;
            itemImage.SetActive(false);
            extraImage.SetActive(false);
            gameObject.GetComponentInChildren<TextMeshProUGUI>().text = "";
        } else if (item.GetType() == typeof(Potion)) {
            //            Debug.Log("item type: " + item.GetType());
            //Potion thisPotion = (Potion)item;
            potion = (Potion)item;
            //            Debug.Log("finding Liquid child in " + slot.name + ", child of " + slot.transform.parent.gameObject.name + ", child of " + slot.transform.parent.parent.gameObject.name + ": " + (slot.transform.Find("Liquid")));
            GameObject liquidChild = gameObject.transform.Find("Liquid").gameObject;
            potion.setSprite(gameObject);
            potion.setSprite(itemImage, liquidLayers);
            liquidChild.SetActive(true);
            itemImage.SetActive(true);
            gameObject.GetComponentInChildren<TextMeshProUGUI>().text = amount.ToString("n0");

        } else {
            itemImage.SetActive(true);
            gameObject.GetComponentInChildren<TextMeshProUGUI>().text = amount.ToString("n0");
            itemImage.GetComponent<Image>().sprite = item.thumbnail;
            itemImage.GetComponent<Image>().color = item.color;
            Debug.Log("extraThumbnail: "+item.extraThumbnail);
            if (item.extraThumbnail == null) {

                extraImage.SetActive(false);
            } else {
                extraImage.SetActive(true);
                extraImage.GetComponent<Image>().sprite = item.extraThumbnail;

            }
        }
        
        if (amount <= 0) {
            if (isFixed) {
                gameObject.GetComponentInChildren<TextMeshProUGUI>().text = "";
                itemImage.SetActive(false);

                itemImage.GetComponent<Image>().sprite = null;
                itemImage.GetComponent<Image>().color = Color.grey;
            } else {
                //???
            }

        }

        /* obj.GetComponent<ItemSlot>();
        itemsDisplayed.Add(obj, new ItemSlot(newItem, amount)); */

        /* slot.GetComponent<ItemSlot>().item = item;
        slot.GetComponent<ItemSlot>().amount = amount; */
    }

    public void OnLeftClick() {
        //manager.deselectAll();
        if (selectedShader == null) {
            Debug.Log("no shader on " + gameObject.name);
        }
        selectedShader.SetActive(true);

        selectedShader.GetComponent<Image>().color = selectedColor;
        isSelected = true;
        //Debug.Log("Selected item: "+item);
        if (OnSlotSelected != null) {
            OnSlotSelected(this);
        }
    }

    public void deselect() {
        if (selectedShader != null) {
            // selectedShader.SetActive(false);
            selectedShader.GetComponent<Image>().color = backgroundColor;
        }
        isSelected = false;
    }

    private void OnEnable() {
        OnSlotSelected += slotSelected;
        OnHover += checkHover;
    }

    private void OnDisable() {
        OnHover += checkHover;
    }

    public void checkHover(ItemSlot hoveredSlot) {
        if (isDragging) {
            dropTarget = hoveredSlot;
        }
    }

    public void slotSelected(ItemSlot selection) {
        if (selection != this) {
            deselect();
        }
    }

    public static event Action<ItemSlot, ItemSlot, Vector2> onDropItem;
    //    public static event Action<ItemSlot, ItemSlot, bool> onDropItem;

    //public UnityEvent<ItemSlot, Vector2> onDropItem;
    public void OnEndDrag(PointerEventData eventData) {
        isDragging = false;
        //Debug.Log(eventData.position);
        /* if (eventData.position.x < 600 && eventData.position.x > 35 && eventData.position.y < 600 && eventData.position.y > 35) {
            //ItemSlot inventoryPlaceholder = new ItemSlot { droppableType = "inventory" };
            Debug.Log("sending drop into inventory");

            onDropItem.Invoke(this, dropTarget, true);


        } else {
            onDropItem.Invoke(this, dropTarget, false);
        } */
        onDropItem.Invoke(this, dropTarget, eventData.position);

        if (DraggingIcon != null)
            DestroyImmediate(DraggingIcon);
        /* Debug.Log("dropped itemslot"); */

    }

    public void cancelDrag() {
        transform.position = initialPos;
        Debug.Log("cancel drag");
    }

    public bool dropItem() {
        bool removeFromInventory = false;
        if (isFixed) {
            //reset item

        } else {
            amount--;
            if (amount <= 0) {
                //removeItem(thisItem);
                removeFromInventory = true;
            } else {
                updateObject();
            }

            updateObject();
        }
        //transform.position = initialPos;
        return removeFromInventory;
    }

    public void OnDrag(PointerEventData eventData) {
        DraggingIcon.transform.position = eventData.position;
    }

    public void OnBeginDrag(PointerEventData eventData) {
        isDragging = true;
        var canvas = GetComponentInParent<Canvas>(gameObject);
        //DraggingIcon = new GameObject("DraggingIcon");
        DraggingIcon = Instantiate(dragPrefab, canvas.transform);
        //DraggingIcon.transform.SetParent(canvas.transform, false);
        DraggingIcon.transform.SetAsLastSibling();
        DraggingIcon.layer = 2;

        DraggingIcon.GetComponent<Image>().sprite = item.thumbnail;
        Color newColor = item.color;
        newColor.a = 0.5f;
        DraggingIcon.GetComponent<Image>().color = newColor;
        //DraggingIcon.transform.SetParent(canvas.transform, false);
        //DraggingIcon.transform.SetAsLastSibling();

        /*  var image = DraggingIcon.AddComponent<Image>();
         //image.color = new Color(1, 1, 1, 0.5f);
         Color newColor = item.color;
         newColor.a = 0.5f;
         image.color = newColor;

         image.sprite = item.thumbnail;
  */

        initialPos = transform.position;
        //        Debug.Log("begin drag");
    }
}
