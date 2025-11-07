using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections.Generic;
using TMPro;
using UnityEngine.UI;
using System;
using System.Reflection;

public class MenuController : MonoBehaviour {

    // public GameObject inventoryMenu;
    public GameObject player;
    public List<GameObject> itemSlots = new List<GameObject>();

    public ItemDatabase db;

    //[Header("")]
    public string activeMenu = "";
    public GameObject slotTemplate;
    public GameObject potionSlotTemplate;
    public GameObject background;
    public CraftingStation currentStation;


    public GameObject inventoryMenu;
    public GameObject storageMenu;
    public List<GameObject> storageSlots = new List<GameObject>();

    GameObject previousStorage;

    //Dictionary<string, ItemObject> items;

    [Header("Focused item")]
    public GameObject focusedItem;
    public GameObject focusedItemImage;
    public GameObject focusedPotionLayers;
    public GameObject focusedItemName;
    public GameObject focusedItemDesc;

    [Header("Extraction Menu")]
    public GameObject extractionMenu;
    public GameObject[] extractionInputs = new GameObject[3];
    public GameObject extractionOutput;

    [Header("Merge Menu")]
    public GameObject mergeMenu;
    public GameObject mergeElement;
    public GameObject mergeArea;
    public GameObject mergeOutput;

    [Header("Mix Menu")]
    public GameObject mixMenu;
    public GameObject mixInput;
    public GameObject mixContainer;
    public GameObject mixOutput;

    [Header("Identify Menu")]
    public GameObject identifyMenu;
    public GameObject[] identifyInputs;

    //public GameObject openMenu; // maybe????
    /* public List<GameObject> ingredientSlots = new List<GameObject>(); */

    void Start() {
        //items = GameObject.Find("worldGenerator").GetComponent<worldGenerator>().loadItems();
        /* FieldInfo[] fields = GetType().GetFields();
        for (int i = 0; i < fields.Length; i++) {
            Debug.Log("fields[" + i + "] = " + fields[i].Name);
        } */
    }

    private void OnEnable() {
        Character.OnPickupEvent += pickupItem;
        ItemSlot.OnRemove += removeItem;
        CraftingStation.openMenuEvent += openMenu;
        ItemSlot.OnSlotSelected += slotSelected;
        ItemSlot.onDropItem += itemDropped;
    }

    private void OnDisable() {
        Character.OnPickupEvent -= pickupItem;
        ItemSlot.OnRemove -= removeItem;
        CraftingStation.openMenuEvent -= openMenu;
        ItemSlot.OnSlotSelected -= slotSelected;
        ItemSlot.onDropItem -= itemDropped;

    }

    public void openMenu(CraftingStation thisStation) {
        toggleMenu(true);
        inventoryMenu.SetActive(true);

        //Debug.Log(thisStation.GetType());
        if (thisStation.GetType() == typeof(ExtractionStation)) {
            openExtractionMenu((ExtractionStation)thisStation);
        } else if (thisStation.GetType() == typeof(MixStation)) {
            openMixMenu((MixStation)thisStation);
        } else if (thisStation.GetType() == typeof(MergeStation)) {
            openMergeMenu((MergeStation)thisStation);
        } else if (thisStation.GetType() == typeof(Storage)) {
            openStorageMenu((Storage)thisStation);
        } else if (thisStation.GetType() == typeof(TestingStation)) {
            openTestingMenu((TestingStation)thisStation);
        } else if (thisStation.GetType() == typeof(IdentifyStation)) {
            openIdentifyMenu((IdentifyStation)thisStation);
        }
        thisStation.updateObj();
    }

    public void openTestingMenu(TestingStation thisStation) {

    }

    public void openIdentifyMenu(IdentifyStation thisStation) {
        identifyMenu.SetActive(true);
        activeMenu = "identify";
        currentStation = thisStation;
        for (int i = 0; i < thisStation.inputs.Length; i++) {
            ItemObject thisInput = thisStation.inputs[i];
            identifyInputs[i].GetComponent<ItemSlot>().updateSlot(thisInput, 1);
            identifyInputs[i].transform.parent.gameObject.GetComponent<TextMeshProUGUI>().text = getAttributes((IngredientObject)thisInput);
        }
    }

    public void openStorageMenu(Storage thisStation) {
        storageMenu.SetActive(true);
        activeMenu = "storage";
        currentStation = thisStation;
        if (previousStorage != thisStation.gameObject) {
            foreach (Transform child in storageMenu.transform) {
                GameObject.Destroy(child.gameObject);
            }

            foreach (var slot in thisStation.items) {
                GameObject obj;
                if (slot.item.GetType() == typeof(Potion)) {
                    obj = Instantiate(potionSlotTemplate, Vector3.zero, Quaternion.identity, storageMenu.transform);
                } else {
                    obj = Instantiate(slotTemplate, Vector3.zero, Quaternion.identity, storageMenu.transform);
                }
                storageSlots.Add(obj);
                obj.GetComponent<ItemSlot>().updateSlot(slot.item, slot.amount);
            }

            previousStorage = thisStation.gameObject;
        }
    }
    public void addToStorage(ItemObject newItem, int amount) {
        for (int i = 0; i < storageSlots.Count; i++) {
            if (storageSlots[i] == null) {
                storageSlots.RemoveAt(i);
                i--;
                continue;
            }
            ItemSlot thisSlot = storageSlots[i].GetComponent<ItemSlot>();
            if (thisSlot.item.Equals(newItem)) {
                thisSlot.amount += amount;
                storageSlots[i].GetComponentInChildren<TextMeshProUGUI>().text = thisSlot.amount.ToString("n0");
                return;
            }
        }
        GameObject obj;
        if (newItem.GetType() == typeof(Potion)) {
            obj = Instantiate(potionSlotTemplate, Vector3.zero, Quaternion.identity, storageMenu.transform);
        } else {
            obj = Instantiate(slotTemplate, Vector3.zero, Quaternion.identity, storageMenu.transform);
        }
        storageSlots.Add(obj);
        obj.GetComponent<ItemSlot>().updateSlot(newItem, amount);
    }

    public void openExtractionMenu(ExtractionStation thisStation) {
        //Dictionary<ItemObject, int> inventory = player.GetComponent<Character>().backpack.Container;
        /* toggleMenu(true);
        itemSlots.SetActive(true); */
        extractionMenu.SetActive(true);
        activeMenu = "extraction";
        currentStation = thisStation;

        for (int i = 0; i < 3; i++) {
            ItemObject thisInput = thisStation.inputs[i];
            extractionInputs[i].GetComponent<ItemSlot>().updateSlot(thisInput, 1);
            extractionInputs[i].transform.parent.gameObject.GetComponent<TextMeshProUGUI>().text = thisInput.getInfo(); //getAttributes((IngredientObject)thisInput);
        }

        ItemObject thisOutput = thisStation.output;
        extractionOutput.GetComponent<ItemSlot>().updateSlot(thisOutput, 1);

    }


    public void openMergeMenu(MergeStation thisStation) {
        mergeMenu.SetActive(true);
        activeMenu = "merge";
        currentStation = thisStation;

        ItemObject areaInput = thisStation.areaInput;
        mergeArea.GetComponent<ItemSlot>().item = areaInput;
        mergeArea.GetComponent<ItemSlot>().updateObject();
        mergeArea.transform.parent.gameObject.GetComponent<TextMeshProUGUI>().text =
                    getAttributes((IngredientObject)areaInput);

        ItemObject elementInput = thisStation.elementInput;
        mergeElement.GetComponent<ItemSlot>().item = elementInput;
        mergeElement.GetComponent<ItemSlot>().updateObject();
        mergeElement.transform.parent.gameObject.GetComponent<TextMeshProUGUI>().text =
                    getAttributes((IngredientObject)elementInput);


        ItemObject thisOutput = thisStation.output;
        extractionOutput.GetComponent<ItemSlot>().item = thisOutput;
        extractionOutput.GetComponent<ItemSlot>().updateObject();
    }
    public void openMixMenu(MixStation thisStation) {
        /* toggleMenu(true);
        itemSlots.SetActive(true); */
        mixMenu.SetActive(true);
        activeMenu = "mix";
        currentStation = thisStation;

        ItemObject thisInput = thisStation.ingredientInput;
        mixInput.GetComponent<ItemSlot>().item = thisInput;
        mixInput.GetComponent<ItemSlot>().updateObject();
        mixInput.transform.parent.gameObject.GetComponent<TextMeshProUGUI>().text =
                    getAttributes((IngredientObject)thisInput);


        /* ItemObject thisOutput = thisStation.output;
        mixOutput.GetComponent<ItemSlot>().item = thisOutput;
        mixOutput.GetComponent<ItemSlot>().updateObject();
        mixInput.transform.parent.gameObject.GetComponent<TextMeshProUGUI>().text =
                    getAttributes((IngredientObject)thisOutput); */

        Potion thisContainer = thisStation.container;
        if (thisContainer.id == -1) {
            mixContainer.GetComponent<ItemSlot>().updateSlot(thisContainer, 0);

        } else {
            mixContainer.GetComponent<ItemSlot>().updateSlot(thisContainer, 1);

        }

        mixContainer.transform.parent.gameObject.GetComponent<TextMeshProUGUI>().text = "output container";
    }



    public void pickupItem(ItemObject newItem, int amount) {

        for (int i = 0; i < itemSlots.Count; i++) {
            if (itemSlots[i] == null) {
                itemSlots.RemoveAt(i);
                i--;
                continue;
            }
            ItemSlot thisSlot = itemSlots[i].GetComponent<ItemSlot>();
            if (thisSlot.item.Equals(newItem)) {
                thisSlot.amount += amount;
                itemSlots[i].GetComponentInChildren<TextMeshProUGUI>().text = thisSlot.amount.ToString("n0");
                return;
            }

        }
        displayNewItem(newItem, amount);
    }

    public void onCloseMenu(InputAction.CallbackContext context) {
        closeAllMenus();
    }

    public void closeAllMenus() {
        // Debug.Log("Closing all menus");
        inventoryMenu.SetActive(false);
        storageMenu.SetActive(false);
        focusedItem.SetActive(false);
        extractionMenu.SetActive(false);
        identifyMenu.SetActive(false);
        mixMenu.SetActive(false);
        mergeMenu.SetActive(false);
        toggleMenu(false);
        currentStation = null;
        activeMenu = "";
    }

    public void onToggleInventory(InputAction.CallbackContext context) {
        if (!context.started) {
            return;
        }
        if (currentStation != null) {
            closeAllMenus();
            return;
        }

        extractionMenu.SetActive(false);
        mixMenu.SetActive(false);
        mergeMenu.SetActive(false);
        storageMenu.SetActive(false);
        identifyMenu.SetActive(false);


        if (activeMenu == "inventory") {
            inventoryMenu.SetActive(false);
            focusedItem.SetActive(false);
            toggleMenu(false);
            activeMenu = "";
        } else {
            toggleMenu(true);
            inventoryMenu.SetActive(true);
            focusedItem.SetActive(true);
            activeMenu = "inventory";
        }

    }

    public void toggleMenu(bool newState) {
        if (newState == true) {
            Time.timeScale = 0;
            Cursor.lockState = CursorLockMode.None;
            background.SetActive(true);
        } else {
            Time.timeScale = 1;
            Cursor.lockState = CursorLockMode.Locked;
            background.SetActive(false);
        }

    }

    public void displayNewItem(ItemObject newItem, int amount) {
        GameObject obj;
        if (newItem.GetType() == typeof(Potion)) {
            obj = Instantiate(potionSlotTemplate, Vector3.zero, Quaternion.identity, inventoryMenu.transform);
        } else {
            obj = Instantiate(slotTemplate, Vector3.zero, Quaternion.identity, inventoryMenu.transform);
        }
        itemSlots.Add(obj);
        obj.GetComponent<ItemSlot>().updateSlot(newItem, amount);
    }

    public void slotSelected(ItemSlot selection) {
        if (selection.item.id == -1) {
            return;
        }
        if (activeMenu == "inventory") {
            setFocusItem(selection.item);
            Debug.Log("item selected in inventory");
            return;
        }
        if (selection.transform.parent.gameObject == inventoryMenu) {
            ItemSlot targetSlot = findAvailableSlots(selection.item);
            if (targetSlot == null) {
                return;
            } else {
                itemDropped(selection, targetSlot);
            }
        } else {
            itemDropped(selection, null, inventoryMenu.GetComponent<RectTransform>().position);
        }
    }


    public ItemSlot findAvailableSlots(ItemObject newItem) {
        /* if (currentStation) {

        } */
        /* FieldInfo[] fields = GetType().GetFields();
        for (int i=0; i<fields.Length; i++) {
            Debug.Log("fields["+i+"] = "+fields[i].Name);
        } */

        if (currentStation.GetType() == typeof(ExtractionStation)) {
            for (int i = 0; i < 3; i++) {
                if (extractionInputs[i].GetComponent<ItemSlot>().item.id == -1) {
                    return extractionInputs[i].GetComponent<ItemSlot>();
                }
            }

        } else if (currentStation.GetType() == typeof(MixStation)) {
            if (mixContainer.GetComponent<ItemSlot>().item.id == -1 && newItem.GetType() == typeof(Potion)) {
                return mixContainer.GetComponent<ItemSlot>();
            } else if (mixInput.GetComponent<ItemSlot>().item.id == -1 && newItem.GetType() == typeof(IngredientObject)) {
                return mixInput.GetComponent<ItemSlot>();
            }

        } else if (currentStation.GetType() == typeof(MergeStation) && newItem.GetType() == typeof(IngredientObject)) {

            IngredientObject newIngredient = (IngredientObject)newItem;
            if (mergeElement.GetComponent<ItemSlot>().item.id == -1 && newIngredient.type == "extract" && newIngredient.validElement()) {
                return mergeElement.GetComponent<ItemSlot>();
            } else if (mergeArea.GetComponent<ItemSlot>().item.id == -1 && newIngredient.type == "extract" && newIngredient.validArea()) {
                return mergeArea.GetComponent<ItemSlot>();
            }
        } else if (currentStation.GetType() == typeof(IdentifyStation)) {
            Debug.Log("checking for space in identify station");
            int index = Array.FindIndex(identifyInputs, x => x.GetComponent<ItemSlot>().item == newItem);
            if (index != -1) {
                Debug.Log("already in station");
                return null;
            }
            for (int i = 0; i < identifyInputs.Length; i++) {
                if (identifyInputs[i].GetComponent<ItemSlot>().item.id == -1) {
                    return identifyInputs[i].GetComponent<ItemSlot>();
                }
            }
        }
        return null;
    }

    public void itemDropped(ItemSlot draggedSlot, ItemSlot target) {
        itemDropped(draggedSlot, target, new Vector2(-1, -1));
    }


    public void itemDropped(ItemSlot draggedSlot, ItemSlot target, Vector2 pos) {
        if (currentStation == null || draggedSlot == target) {
            Debug.Log("canceling drag, currentStation: " + (currentStation == null) + ", dragged slot: " + (draggedSlot == target));
            draggedSlot.cancelDrag();
            return;
        }
        int amountDropped = 0;

        bool isInventory = RectTransformUtility.RectangleContainsScreenPoint(inventoryMenu.GetComponent<RectTransform>(), pos);
        bool isStorage = RectTransformUtility.RectangleContainsScreenPoint(storageMenu.GetComponent<RectTransform>(), pos) && currentStation.GetType() == typeof(Storage);
        if (isInventory && draggedSlot.transform.parent.gameObject != inventoryMenu) {
            Debug.Log("dropping into inventory");
            player.GetComponent<Character>().getItem(draggedSlot.item, draggedSlot.amount);//???
            draggedSlot.resetSlot();
            amountDropped = draggedSlot.amount;
        } else if (isStorage && draggedSlot.transform.parent.gameObject != storageMenu) {
            Debug.Log("dropping into storage");
            addToStorage(draggedSlot.item, draggedSlot.amount);
            Storage thisStorage = (Storage)currentStation;
            thisStorage.addItem(draggedSlot);
            amountDropped = draggedSlot.amount;
            draggedSlot.resetSlot();
        } else if (target == null) {
            Debug.Log("canceling drag, target: " + (target == null));
            draggedSlot.cancelDrag();
            return;
        } else {
            Debug.Log("dropping " + draggedSlot.item.name + " onto " + target.gameObject.name + ", target id: " + target.item.id + ", droppable type: " + target.droppableType);
            //Debug.Log(currentStation.GetType());
            if (target.item.id == -1 && target.droppableType != "") { // is empty and allowed
                amountDropped = 1;
                Debug.Log(draggedSlot.GetType() + "=?" + target.GetType());
                //if (target.droppableType == "inventory") {
                if (target.droppableType == "potion") {
                    if (draggedSlot.item.GetType() != typeof(Potion)) {
                        draggedSlot.cancelDrag();
                        return;
                    }
                    target.updateSlot(draggedSlot.item, 1);
                    mixContainer.transform.Find("Liquid").gameObject.SetActive(true);
                    // mixContainer.transform.Find("Liquid").gameObject.SetActive(false);
                    // mixContainer.transform.GetChild(0).gameObject.GetComponent<Image>().sprite = null;
                } else if (target.droppableType == "ingredient") {
                    if (draggedSlot.item.GetType() != typeof(IngredientObject)) {
                        draggedSlot.cancelDrag();
                        return;
                    }
                    IngredientObject droppedItem = (IngredientObject)draggedSlot.item;
                    if (droppedItem.element != "" && droppedItem.area != "") {
                        target.updateSlot(droppedItem, 1);
                    } else {
                        draggedSlot.cancelDrag();
                        return;
                    }
                } else if (target.droppableType == "element") {
                    if (draggedSlot.item.GetType() != typeof(IngredientObject)) {
                        draggedSlot.cancelDrag();
                        return;
                    }
                    IngredientObject droppedItem = (IngredientObject)draggedSlot.item;
                    if (droppedItem.element != "" && droppedItem.type == "extract") {
                        target.updateSlot(droppedItem, 1);
                    } else {
                        draggedSlot.cancelDrag();
                        return;
                    }
                } else if (target.droppableType == "area") {
                    if (draggedSlot.item.GetType() != typeof(IngredientObject)) {
                        draggedSlot.cancelDrag();
                        return;
                    }
                    IngredientObject droppedItem = (IngredientObject)draggedSlot.item;
                    if (droppedItem.area != "" && droppedItem.type == "extract") {
                        target.updateSlot(droppedItem, 1);
                    } else {
                        draggedSlot.cancelDrag();
                        return;
                    }
                } else {
                    Debug.Log("unknown drop target");
                    draggedSlot.cancelDrag();
                    return;
                }
                /* if (draggedSlot.dropItem()) {
                    removeItem(draggedSlot);
                } else {
                    draggedSlot.updateObject();
                } */
            } else {
                Debug.Log("invalid drop target: id=" + target.item.id + ", type = " + target.droppableType);
            }
        }



        for (int i = 0; i < 3; i++) {
            if (target == extractionInputs[i].GetComponent<ItemSlot>()) {
                ExtractionStation thisStation = (ExtractionStation)currentStation;
                thisStation.inputs[i] = (IngredientObject)target.item;
                break;
            }
        }
        for (int i = 0; i < identifyInputs.Length; i++) {
            if (target == identifyInputs[i].GetComponent<ItemSlot>()) {
                IdentifyStation thisStation = (IdentifyStation)currentStation;
                thisStation.inputs[i] = (IngredientObject)target.item;
                break;
            }
        }
        if (target == mergeArea.GetComponent<ItemSlot>()) {
            MergeStation thisStation = (MergeStation)currentStation;
            thisStation.areaInput = (IngredientObject)target.item;
        } else if (target == mergeElement.GetComponent<ItemSlot>()) {
            MergeStation thisStation = (MergeStation)currentStation;
            thisStation.elementInput = (IngredientObject)target.item;
        } else if (target == mixInput.GetComponent<ItemSlot>()) {
            MixStation thisStation = (MixStation)currentStation;
            thisStation.ingredientInput = (IngredientObject)target.item;
        } else if (target == mixContainer.GetComponent<ItemSlot>()) {
            MixStation thisStation = (MixStation)currentStation;
            thisStation.container = (Potion)target.item;
        } else {

        }

        for (int i = 0; i < 3; i++) {
            if (draggedSlot == extractionInputs[i].GetComponent<ItemSlot>()) {
                ExtractionStation thisStation = (ExtractionStation)currentStation;
                thisStation.inputs[i] = new IngredientObject();
                break;
            }
        }
        for (int i = 0; i < identifyInputs.Length; i++) {
            if (draggedSlot == identifyInputs[i].GetComponent<ItemSlot>()) {
                IdentifyStation thisStation = (IdentifyStation)currentStation;
                thisStation.inputs[i] = new IngredientObject();
                break;
            }
        }
        if (draggedSlot == extractionOutput.GetComponent<ItemSlot>()) {
            ExtractionStation thisStation = (ExtractionStation)currentStation;
            thisStation.output = new IngredientObject();
            Debug.Log("dragged slot is merge area: " + draggedSlot.gameObject.name);
        } else if (draggedSlot == mergeArea.GetComponent<ItemSlot>()) {
            MergeStation thisStation = (MergeStation)currentStation;
            thisStation.areaInput = new IngredientObject();
            Debug.Log("dragged slot is merge area: " + draggedSlot.gameObject.name);
        } else if (draggedSlot == mergeElement.GetComponent<ItemSlot>()) {
            MergeStation thisStation = (MergeStation)currentStation;
            thisStation.elementInput = new IngredientObject();
            Debug.Log("dragged slot is merge element: " + draggedSlot.gameObject.name);
        } else if (draggedSlot == mergeOutput.GetComponent<ItemSlot>()) {
            MergeStation thisStation = (MergeStation)currentStation;
            thisStation.output = new IngredientObject();
            Debug.Log("dragged slot is merge element: " + draggedSlot.gameObject.name);
        } else if (draggedSlot == mixInput.GetComponent<ItemSlot>()) {
            MixStation thisStation = (MixStation)currentStation;
            thisStation.ingredientInput = new IngredientObject();
            Debug.Log("dragged slot is mix input: " + draggedSlot.gameObject.name);
        } else if (draggedSlot == mixContainer.GetComponent<ItemSlot>()) {
            MixStation thisStation = (MixStation)currentStation;
            thisStation.container = new Potion();
            Debug.Log("dragged slot is mixed container: " + draggedSlot.gameObject.name);
        }

        draggedSlot.amount -= amountDropped;
        if (draggedSlot.amount <= 0) {
            if (draggedSlot.isFixed) {
                draggedSlot.resetSlot();
            } else {
                removeItem(draggedSlot);
            }
        }
        if (draggedSlot != null) {
            draggedSlot.updateObject();
            if (draggedSlot.hasLabel) {
                draggedSlot.GetComponentInParent<TextMeshProUGUI>().text = draggedSlot.item.getInfo();
            }
        }
        if (target != null) {
            target.updateObject();
            if (target.hasLabel) {
                target.GetComponentInParent<TextMeshProUGUI>().text = target.item.getInfo();
            }
        }
    }

    public void removeItem(ItemSlot slot) {
        bool canDestroy = false;
        if (slot.gameObject.transform.parent.gameObject == inventoryMenu) {
            Debug.Log("parent is inventory");
            for (int i = 0; i < itemSlots.Count; i++) {
                if (itemSlots[i].GetComponent<ItemSlot>().item == slot.item) {
                    itemSlots.RemoveAt(i);
                    canDestroy = true;
                    break;
                }
            }
        } else if (slot.gameObject.transform.parent.gameObject == storageMenu) {
            // storageSlots.RemoveAt(storageSlots.FindIndex(x => x.GetComponent<ItemSlot>().item == slot.item));
            Debug.Log("parent is storage");
            for (int i = 0; i < storageSlots.Count; i++) {
                if (storageSlots[i].GetComponent<ItemSlot>().item == slot.item) {
                    storageSlots.RemoveAt(i);
                    canDestroy = true;
                    break;
                }
            }
        } else {
            Debug.Log(slot.gameObject.transform.parent.name + " is not " + inventoryMenu.name + " or " + storageMenu.name);
        }
        if (canDestroy) {
            DestroyImmediate(slot.gameObject);
        } else {
            Debug.Log("slot not found in " + slot.gameObject.transform.parent.name);

        }
    }

    /* public void addItemToStation(ItemSlot thisItem) {
        int emptySlot = -1;
        for (int i = 0; i < currentStation.inputs.Length; i++) {
            if (currentStation.inputs[i].id == -1) {
                emptySlot = i;
                break;
            }
            //            Debug.Log("station slot " + i + ": " + currentStation.inputs[i]);
        }
        if (emptySlot == -1) {
            //            Debug.Log("station is full");
            return;
        }
        // currentStation.inputs[emptySlot] = (IngredientObject)thisItem.item;

        // thisItem.amount--;
        // if (thisItem.amount <= 0) {
        //     removeItem(thisItem);
        // } else {
        //     thisItem.updateObject();
        // }
        UpdateSlot(extractionInputs[emptySlot], thisItem);
        extractionInputs[emptySlot].GetComponent<ItemSlot>().amount = -1;
        extractionInputs[emptySlot].GetComponentInChildren<TextMeshProUGUI>().text = "";
        extractionInputs[emptySlot].transform.parent.gameObject.GetComponent<TextMeshProUGUI>().text = getAttributes((IngredientObject)thisItem.item);

    } */

    public string getAttributes(IngredientObject item) {
        if (!item.isValid() || !item.identified) {
            return "";
        }
        string info = "";
        if (item.element != "") {
            info += "element: " + item.element;
        }
        if (item.area != "") {
            info += "\narea: " + item.area;
        }
        return info;
    }

    public void checkExtraction(string type) {
        ExtractionStation station = (ExtractionStation)currentStation;
        if (currentStation == null) {
            return;
        }
        IngredientObject output = null;
        Debug.Log("checking extraction for " + type);

        for (int i = 0; i < 3; i++) {
            Debug.Log(station.inputs[i].id + ": " + station.inputs[i].name);
        }
        if (station.inputs[0].id == -1 || station.inputs[1].id == -1 || station.inputs[2].id == -1) {
            Debug.Log("empty slots - can't extract");
            return;
        }
        if (station.output.id != -1) {
            Debug.Log("no room for output - can't extract");
            return;
        }
        if (db.ingredients == null || db.ingredients.Count <= 0) {
            Debug.Log("db ingredients is empty");
            return;
        }
        if (type == "element") {
            string elementA = station.inputs[0].element;
            if (station.inputs[1].element == elementA && station.inputs[2].element == elementA) {
                Debug.Log("extracting element: " + elementA);

                int polarityA = station.inputs[0].polarity;
                if (station.inputs[1].polarity == polarityA && station.inputs[2].polarity == polarityA) {
                    //output = (IngredientObject)db.ingredients["extract_element"];
                    // output = new IngredientObject("element extract", db.getImage("extract_element")) { type = "extract", id = 3 };
                    output = new IngredientObject("element extract", db.getImage("jar")) { type = "extract", id = 2 };
                    output.extraThumbnail = db.getImage("lid");
                    IngredientObject output2;
                    if (!db.ingredients.TryGetValue("extract_element", out output2)) {
                        Debug.Log("items fail");
                        return;
                    }

                    /* if (elementA == "fire") {
                        if (polarityA == 1) {
                            output.color = Color.lightPink;
                        } else if (polarityA == -1) {
                            output.color = Color.darkRed;
                        }
                    } else if (elementA == "earth") {
                        if (polarityA == 1) {
                            output.color = Color.springGreen;
                        } else if (polarityA == -1) {
                            output.color = Color.darkGreen;
                        }
                    } else if (elementA == "water") {
                        if (polarityA == 1) {
                            output.color = Color.lightSkyBlue;
                        } else if (polarityA == -1) {
                            output.color = Color.steelBlue;
                        }
                    } else if (elementA == "air") {
                        if (polarityA == 1) {
                            output.color = Color.yellow;
                        } else if (polarityA == -1) {
                            output.color = Color.goldenRod;
                        }
                    } else {

                    } */
                    output.element = elementA;
                    output.polarity = polarityA;
                    output.color = db.GetElementColor(output);
                    // output.color = output.GetColor();
                } else {
                    Debug.Log("polarity mismatch");
                }
            }
        } else if (type == "area") {
            string areaA = station.inputs[0].area;
            if (station.inputs[1].area == areaA && station.inputs[2].area == areaA) {
                /* Debug.Log("extracting area: " + areaA);
                Debug.Log(db.ingredients["extract_" + areaA]);
                Debug.Log("type =" + db.ingredients["extract_" + areaA].GetType()); */
                //output = (IngredientObject)db.ingredients["extract_" + areaA];
                output = new IngredientObject(areaA + " extract", db.getImage("extract_" + areaA)) { area = areaA, type = "extract", id = 3, identified = true };
                // output.color = new Color(0.45f, 0.17f, 0.07f);
                output.color = Color.white;
            }
        }

        if (output != null) {
            output.description = output.getInfo();
            station.output = output;

            /* extractionOutput.GetComponent<ItemSlot>().item = output;
            extractionOutput.GetComponent<ItemSlot>().amount = -1;
            extractionOutput.GetComponent<ItemSlot>().updateObject(); */
            extractionOutput.GetComponent<ItemSlot>().updateSlot(output, 1);
            extractionOutput.transform.parent.gameObject.GetComponent<TextMeshProUGUI>().text = "";

            for (int i = 0; i < 3; i++) {
                station.inputs[i] = new IngredientObject() { id = -1 };
                /* extractionInputs[i].GetComponent<ItemSlot>().item = new ItemObject();
                extractionInputs[i].GetComponent<ItemSlot>().updateObject(); */
                extractionInputs[i].GetComponent<ItemSlot>().resetSlot();
                extractionInputs[i].transform.parent.gameObject.GetComponent<TextMeshProUGUI>().text = "";
            }
            //extractionOutput.transform.parent.gameObject.GetComponent<TextMeshProUGUI>().text = getAttributes((IngredientObject)thisOutput);
        }

    }

    public void checkMerging() {

        if (currentStation == null) {
            return;
        }
        MergeStation station = (MergeStation)currentStation;

        IngredientObject eInput = station.elementInput;
        IngredientObject aInput = station.areaInput;

        if (eInput.id == -1 || aInput.id == -1) {
            Debug.Log("empty slots - can't merge");
            return;
        }

        IngredientObject output = new IngredientObject("merged extract", db.getImage("merged_bottle")) {
            area = aInput.area,
            element = eInput.element,
            polarity = eInput.polarity,
            type = "extract",
            id = 4,
            identified = true
        };
        output.extraThumbnail = db.getImage("merged_" + aInput.area);
        Debug.Log("Extra thumbnail set to: " + output.extraThumbnail);
        output.color = output.GetColor();
        output.color = db.GetElementColor(output);
        Debug.Log("merged color: " + output.color);
        output.description = output.getInfo();
        station.output = output;
        mergeOutput.GetComponent<ItemSlot>().updateSlot(output, 1);
        // extractionOutput.transform.parent.gameObject.GetComponent<TextMeshProUGUI>().text = "";

        station.areaInput = new IngredientObject() { id = -1 };
        station.elementInput = new IngredientObject() { id = -1 };
        mergeElement.GetComponent<ItemSlot>().resetSlot();
        mergeElement.transform.parent.gameObject.GetComponent<TextMeshProUGUI>().text = "";
        mergeArea.GetComponent<ItemSlot>().resetSlot();
        mergeArea.transform.parent.gameObject.GetComponent<TextMeshProUGUI>().text = "";

    }


    public void checkMixing() {
        if (currentStation == null) {
            return;
        }
        MixStation station = (MixStation)currentStation;

        IngredientObject input = station.ingredientInput;

        if (input == null || input.id == -1) {
            Debug.Log("nothing to add");
            return;
        }
        if (station.container == null || station.container.id == -1) {
            Debug.Log("no container");
            return;
        }
        int emptyLayer = -1;
        for (int i = 0; i < station.container.layers.Length; i++) {
            Debug.Log("layer " + i + ": " + station.container.layers[i].ToString());
            if (!station.container.layers[i].isValid()) {
                emptyLayer = i;
                break;
            }
        }
        if (emptyLayer == -1) {
            Debug.Log("container is full");
            return;
        }
        if (input.element != "fire" && input.element != "earth" && input.element != "air" && input.element != "water") {
            Debug.Log("Input has invalid element");
            return;
        }
        if (input.area != "body" && input.area != "head" && input.area != "limbs" && input.area != "mind") {
            Debug.Log("Input has invalid area");
            return;
        }

        PotionLayer p = new PotionLayer(input.element, input.polarity, input.area);
        Potion newPotion = new Potion(station.container);
        station.container = newPotion;
        station.container.layers[emptyLayer] = p;
        station.container.description = station.container.getInfo();


        //station.container.setSprite(mixContainer.transform.Find("Liquid").gameObject);
        mixContainer.GetComponent<ItemSlot>().item = newPotion;
        mixContainer.GetComponent<ItemSlot>().updateObject();
        /* station.ingredientInput = new IngredientObject() { id = -1 };
        mixInput.GetComponent<ItemSlot>().item = new ItemObject();
        mixInput.GetComponent<ItemSlot>().updateObject(); */
        mixInput.GetComponent<ItemSlot>().resetSlot();
        station.ingredientInput = new IngredientObject();

        mixInput.transform.parent.gameObject.GetComponent<TextMeshProUGUI>().text = "";
        // station.container.setSprite(mixContainer.transform.Find("Liquid").gameObject);
        station.container.setSprite(mixContainer);
    }

    public void onIdentify() {
        IdentifyStation thisStation = (IdentifyStation)currentStation;
        for (int i = 0; i < thisStation.inputs.Length; i++) {
            thisStation.inputs[i].identified = true;
            identifyInputs[i].GetComponentInParent<TextMeshProUGUI>().text = thisStation.inputs[i].getInfo();
        }
    }
    public void setFocusItem(ItemObject item) {
        focusedItemImage.SetActive(true);
        focusedItemName.GetComponent<TextMeshProUGUI>().text = item.name;
        if (item.description == "") {
            item.description = item.getInfo();
        }
        focusedItemDesc.GetComponent<TextMeshProUGUI>().text = item.description;  //getInfo();
        if (item.GetType() == typeof(Potion)) {
            Potion thisPotion = (Potion)item;
            thisPotion.setSprite(focusedPotionLayers);
            focusedPotionLayers.SetActive(true);
            focusedItemImage.GetComponent<Image>().sprite = (Sprite)Resources.Load("InventorySprites/potionBack", typeof(Sprite));
            focusedItemImage.GetComponent<Image>().color = Color.white;
        } else {
            focusedPotionLayers.SetActive(false);
            focusedItemImage.GetComponent<Image>().sprite = item.thumbnail;
            focusedItemImage.GetComponent<Image>().color = item.color;
        }
    }


}

/*  public void getOutputFromStation(ItemSlot thisItem) {
     player.GetComponent<Character>().getItem(thisItem.item);
     currentStation.output = new IngredientObject();
     //UpdateSlot(extractionInputs[i], extractionInputs[i]);
     extractionOutput.GetComponent<ItemSlot>().item = new IngredientObject();
     extractionOutput.GetComponent<ItemSlot>().updateObject();
     extractionOutput.transform.parent.gameObject.GetComponent<TextMeshProUGUI>().text = "";


     currentStation.inputs[emptySlot] = thisItem.item;

     thisItem.amount--;
     if (thisItem.amount <= 0) {
         removeItem(thisItem);
     } else {
         thisItem.updateObject();
     }
     UpdateSlot(extractionInputs[emptySlot], thisItem);
     extractionInputs[emptySlot].GetComponent<ItemSlot>().amount = -1;
     /extractionInputs[emptySlot].GetComponentInChildren<TextMeshProUGUI>().text = "";
 } */


/* public void UpdateSlot(GameObject slot, ItemSlot newItem) {
    slot.GetComponentInChildren<TextMeshProUGUI>().text = newItem.amount.ToString("n0");
    slot.GetComponent<Image>().sprite = newItem.item.thumbnail;
    slot.GetComponent<Image>().color = newItem.item.color;
    slot.GetComponent<ItemSlot>().item = newItem.item;
    slot.GetComponent<ItemSlot>().amount = newItem.amount;
} */