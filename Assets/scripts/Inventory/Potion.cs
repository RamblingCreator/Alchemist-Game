using UnityEngine;
using System;
using UnityEngine.InputSystem;
using System.Collections.Generic;
using TMPro;
using UnityEngine.UI;
using UnityEditor;

[Serializable]
public class Potion : ItemObject {
    //List<IngredientObject> layers = new List<IngredientObject>();
    //public IngredientObject[] layers = new IngredientObject[5];
    public PotionLayer[] layers = new PotionLayer[5];
    //public GameObject layer;

    public Potion() {
        name = "potion";
        layers = new PotionLayer[5] { new PotionLayer(), new PotionLayer(), new PotionLayer(), new PotionLayer(), new PotionLayer() };
        id = 1;
    }

    public Potion(PotionLayer[] layersIn) {
        name = "potion";
        for (int i = 0; i < layers.Length; i++) {
            layers[i] = new PotionLayer(layersIn[i]);
        }
    }

    public Potion(Potion original) {
        for (int i = 0; i < layers.Length; i++) {
            layers[i] = new PotionLayer(original.layers[i]);
        }
        name = original.name;
        id = 1;
        description = getInfo();
    }

    /* public void setSprite(GameObject slot) {
        slot.transform.parent.gameObject.GetComponent<Image>().sprite = (Sprite)Resources.Load("InventorySprites/potionBack", typeof(Sprite));
        slot.transform.parent.gameObject.GetComponent<Image>().color = Color.white;
        Transform potionLayer = slot.transform;//.GetChild(0);
        for (int i = 0; i < layers.Length; i++) {
            //GameObject thisLayer =UnityEngine.Object.Instantiate(layer, Vector3.zero, Quaternion.identity, slot.transform);
            //            Debug.Log("getting child: " + (layers.Length - i - 1));
            //            Debug.Log(slot.name + ": " + potionLayer.childCount);
            GameObject thisLayer = potionLayer.GetChild(layers.Length - i - 1).gameObject;
            if (layers[i] == null) {
                //                Debug.Log("null layer");

                thisLayer.SetActive(false);
                continue;
            } else if (!layers[i].isValid()) {
                //                Debug.Log("invalid layer");
                thisLayer.SetActive(false);
                continue;
            }
            //            Debug.Log("layer position: "+ thisLayer.transform.position);
            Image thisImage = thisLayer.GetComponent<Image>();
            //            Debug.Log("layer " + i + ": " + layers[i].element + ", " + layers[i].area);
            if (layers[i].element == "fire") {
                if (layers[i].polarity == 1) {
                    thisImage.color = Color.lightPink;
                } else if (layers[i].polarity == -1) {
                    thisImage.color = Color.darkRed;
                }
            } else if (layers[i].element == "earth") {
                if (layers[i].polarity == 1) {
                    thisImage.color = Color.springGreen;
                } else if (layers[i].polarity == -1) {
                    thisImage.color = Color.darkGreen;
                }
            } else if (layers[i].element == "water") {
                if (layers[i].polarity == 1) {
                    thisImage.color = Color.lightSkyBlue;
                } else if (layers[i].polarity == -1) {
                    thisImage.color = Color.steelBlue;
                }
            } else if (layers[i].element == "air") {
                if (layers[i].polarity == 1) {
                    thisImage.color = Color.yellow;
                } else if (layers[i].polarity == -1) {
                    thisImage.color = Color.goldenRod;
                }
            } else {
                
            }
            Sprite layerImage = (Sprite)Resources.Load("InventorySprites/potionLayer_" + layers[i].area, typeof(Sprite));
            if (layerImage != null) {
                thisImage.sprite = layerImage;
            } else {
                //Debug.Log("potion layer is null: " + "potionLayer_" + layers[i].area);
                Debug.Log("invalid image (area): " + "InventorySprites/potionLayer_" + layers[i].area);

                thisLayer.SetActive(false);
            }
            thisLayer.SetActive(true);
        }

    } */
    public void setSprite(GameObject slot) {
        Transform item = slot.transform.Find("Item");
        Transform liquid = slot.transform.Find("Liquid");
        if (item == null) {
            Debug.Log("item is null at: "+slot.name+" in "+slot.transform.parent.name);
        } else if (liquid == null) {
            Debug.Log("liquid is null at: "+slot.name+" in "+slot.transform.parent.name);
        }
        setSprite(item.gameObject, liquid.gameObject);
    }
    public void setSprite(GameObject item, GameObject liquid) {

        item.GetComponent<Image>().sprite = (Sprite)Resources.Load("InventorySprites/potionBack", typeof(Sprite));
        item.GetComponent<Image>().color = Color.white;
        Transform potionLayer = liquid.transform; //slot.transform.Find("Liquid");//.GetChild(0);
        for (int i = 0; i < layers.Length; i++) {
            //GameObject thisLayer =UnityEngine.Object.Instantiate(layer, Vector3.zero, Quaternion.identity, slot.transform);
            //            Debug.Log("getting child: " + (layers.Length - i - 1));
            //            Debug.Log(slot.name + ": " + potionLayer.childCount);
            GameObject thisLayer = potionLayer.GetChild(layers.Length - i - 1).gameObject;
            if (layers[i] == null) {
                //                Debug.Log("null layer");

                thisLayer.SetActive(false);
                continue;
            } else if (!layers[i].isValid()) {
                //                Debug.Log("invalid layer");
                thisLayer.SetActive(false);
                continue;
            }
            //            Debug.Log("layer position: "+ thisLayer.transform.position);
            Image thisImage = thisLayer.GetComponent<Image>();
            //            Debug.Log("layer " + i + ": " + layers[i].element + ", " + layers[i].area);
            if (layers[i].element == "fire") {
                if (layers[i].polarity == 1) {
                    thisImage.color = Color.lightPink;
                } else if (layers[i].polarity == -1) {
                    thisImage.color = Color.darkRed;
                }
            } else if (layers[i].element == "earth") {
                if (layers[i].polarity == 1) {
                    thisImage.color = Color.springGreen;
                } else if (layers[i].polarity == -1) {
                    thisImage.color = Color.darkGreen;
                }
            } else if (layers[i].element == "water") {
                if (layers[i].polarity == 1) {
                    thisImage.color = Color.lightSkyBlue;
                } else if (layers[i].polarity == -1) {
                    thisImage.color = Color.steelBlue;
                }
            } else if (layers[i].element == "air") {
                if (layers[i].polarity == 1) {
                    thisImage.color = Color.yellow;
                } else if (layers[i].polarity == -1) {
                    thisImage.color = Color.goldenRod;
                }
            } else {

            }
            Sprite layerImage = (Sprite)Resources.Load("InventorySprites/potionLayer_" + layers[i].area, typeof(Sprite));
            if (layerImage != null) {
                thisImage.sprite = layerImage;
            } else {
                //Debug.Log("potion layer is null: " + "potionLayer_" + layers[i].area);
                Debug.Log("invalid image (area): " + "InventorySprites/potionLayer_" + layers[i].area);

                thisLayer.SetActive(false);
            }
            thisLayer.SetActive(true);
        }

    }

    public override string getInfo() {
        string output = "";
        for (int i = 0; i < layers.Length; i++) {
            if (layers[i].isEmpty) {
                continue;
            }
            if (layers[i].polarity == 1) {
                output += "increases ";
            } else if (layers[i].polarity == -1) {
                output += "decreases ";
            }
            output += layers[i].element + " in the " + layers[i].area + "\n";

        }
        return output;
    }

    public void copyOther(Potion other) {
        for (int i = 0; i < layers.Length; i++) {
            layers[i] = other.layers[i];
        }
        description = getInfo();
    }


    public override bool Equals(ItemObject otherItem) {
        if (otherItem.GetType() != typeof(Potion)) {
            return false;
        }
        Potion other = (Potion)otherItem;
        for (int i = 0; i < layers.Length; i++) {
            //if (other.layers[i] != layers[i]) {
            if (layers[i] == null && other.layers[i] == null) {

            } else if ((layers[i] == null || other.layers[i] == null) && layers[i] != other.layers[i]) {
                return false;
            } else if (!layers[i].Equals(other.layers[i])) {
                return false;
            }
        }
        //        Debug.Log("comparing potions");
        return true;

    }
}

[Serializable]
public class PotionLayer {
    public string element;
    public int polarity;
    public string area;
    public bool isEmpty = true;

    public bool isValid() {
        if (isEmpty) {
            return false;
        }
        if (element == "" || area == "") {
            isEmpty = true;
            return false;
        }
        if (element != "fire" && element != "earth" && element != "air" && element != "water") {
            return false;
        }
        if (area != "mind" && area != "head" && area != "body" && area != "limbs") {
            Debug.Log("invalid area: " + area);
            return false;
        }
        if (polarity != 1 && polarity != -1) {
            Debug.Log("invalid polarity: " + area);
            return false;
        }
        return true;
    }

    public PotionLayer() {
        isEmpty = true;
    }

    public PotionLayer(string elementIn, int polarityIn, string areaIn) {
        element = elementIn;
        polarity = polarityIn;
        area = areaIn;
        isEmpty = false;
    }

    public PotionLayer(PotionLayer other) {
        element = other.element;
        polarity = other.polarity;
        area = other.area;
        isEmpty = other.isEmpty;
    }
    public string getInfo() {
        string description = element + "\n";
        if (polarity == 1) {
            description = "increases " + description;
        } else if (polarity == -1) {
            description = "decreases " + description;
        }
        if (area == "mind" || area == "head" || area == "body" || area == "limbs" || area == "skin") {
            description += "affects the " + area;
        }
        return description;
    }

    public override string ToString() {
        string description = element + "";
        if (polarity == 1) {
            description += "++ ";
        } else if (polarity == -1) {
            description += "-- ";
        }
        if (area == "mind" || area == "head" || area == "body" || area == "limbs" || area == "skin") {
            description += " " + area;
        }
        if (isEmpty) {
            description += " empty";
        } else {
            description += " not empty";
        }
        return description;
    }

    public Vector2 GetColorPos() {
        Vector2 output = new Vector2(0.25f, 0.25f);
        if (!isValid()) {
            return new Vector2(0.75f, 0.75f);
        }
        if (element == "fire") {
            output.x = 0.0625f;
        } else if (element == "earth") {
            output.x = 0.3125f;
        } else if (element == "water") {
            output.x = 0.5625f;
        } else if (element == "air") {
            output.x = 0.8125f;
        }
        if (polarity == -1) {
            output.x += 0.125f;
        }
        return output;
    }

    public override bool Equals(object obj) {
        if (obj == null || GetType() != obj.GetType()) {
            return false;
        }
        PotionLayer other = (PotionLayer)obj;
        if (other.element != element) {
            return false;
        } else if (other.area != area) {
            return false;
        } else if (other.polarity != polarity) {
            return false;
        } else if (other.isEmpty != isEmpty) {
            return false;
        }
        //        Debug.Log(other.element + "!=?" + element + ", " + other.area + "!=?" + area + ", " + other.polarity + "!=?" + polarity + ", " + other.isEmpty + "!=?" + isEmpty);

        return true;
    }

    // override object.GetHashCode
    public override int GetHashCode() {
        // TODO: write your implementation of GetHashCode() here
        //throw new System.NotImplementedException();
        string hashCode = "";
        if (element == "fire") {
            hashCode += '1';
        } else if (element == "earth") {
            hashCode += '2';
        } else if (element == "air") {
            hashCode += '3';
        } else if (element == "water") {
            hashCode += '4';
        } else {
            hashCode += '0';
        }


        if (area == "mind") {
            hashCode += '1';
        } else if (area == "head") {
            hashCode += '2';
        } else if (area == "body") {
            hashCode += '3';
        } else if (area == "limbs") {
            hashCode += '4';
        } else {
            hashCode += '0';
        }

        int hash = int.Parse(hashCode);
        if (polarity == 1) {
            hash *= 1;
        } else if (polarity == -1) {
            hash *= -1;
        } else {
            hash *= 10;
        }
        return hash;
        //return base.GetHashCode();
    }
}


// potion layer drawer
[CustomPropertyDrawer(typeof(PotionLayer))]
public class PotionLayerDrawer : PropertyDrawer {
    public override void OnGUI(Rect position, SerializedProperty property, GUIContent label) {
        // Using BeginProperty / EndProperty on the parent property means that prefab override logic works on the entire property.
        EditorGUI.BeginProperty(position, label, property);

        // Draw label
        position = EditorGUI.PrefixLabel(position, GUIUtility.GetControlID(FocusType.Passive), label);

        // Don't make child fields be indented
        var indent = EditorGUI.indentLevel;
        EditorGUI.indentLevel = 0;

        // Calculate rects
        //        Debug.Log("width: " + position.width);

        var elementRect = new Rect(position.x, position.y, position.width / 3, position.height);
        var polarityRect = new Rect(position.x + elementRect.width, position.y, 25, position.height);
        var areaRect = new Rect(position.x + elementRect.width + polarityRect.width, position.y, position.width / 3, position.height);
        var isEmptyRect = new Rect(position.x + elementRect.width + polarityRect.width + areaRect.width + 10, position.y, 25, position.height);
        // var nameRect = new Rect(position.x + 90, position.y, position.width - 90, position.height);

        // Draw fields - passs GUIContent.none to each so they are drawn without labels

        EditorGUIUtility.labelWidth = 40;
        EditorGUI.PropertyField(elementRect, property.FindPropertyRelative("element"), new GUIContent("Elem: "));

        EditorGUI.PropertyField(polarityRect, property.FindPropertyRelative("polarity"), GUIContent.none);

        //EditorGUIUtility.labelWidth = 15;
        EditorGUI.PropertyField(areaRect, property.FindPropertyRelative("area"), new GUIContent(" Area: "));
        EditorGUI.PropertyField(isEmptyRect, property.FindPropertyRelative("isEmpty"), GUIContent.none);
        // EditorGUI.PropertyField(nameRect, property.FindPropertyRelative("name"), GUIContent.none);

        // Set indent back to what it was
        EditorGUI.indentLevel = indent;

        EditorGUI.EndProperty();
    }
}