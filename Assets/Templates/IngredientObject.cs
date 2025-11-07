using UnityEngine;

using System;
//[CreateAssetMenu(fileName = "IngredientObject", menuName = "New Item/ingredient")]
[Serializable]
public class IngredientObject : ItemObject {

    public string element;
    public int polarity;
    public string area; // mind, internal, limbs
    public string type;
    public bool identified = false;

    public void Awake() {

    }

    public Color GetColor() {
        if (element == "fire") {
            if (polarity == 1) {
                return Color.lightPink;
            } else if (polarity == -1) {
                return Color.darkRed;
            }
        } else if (element == "earth") {
            if (polarity == 1) {
                return Color.springGreen;
            } else if (polarity == -1) {
                return Color.darkGreen;
            }
        } else if (element == "water") {
            if (polarity == 1) {
                return Color.lightSkyBlue;
            } else if (polarity == -1) {
                return Color.steelBlue;
            }
        } else if (element == "air") {
            if (polarity == 1) {
                return Color.yellow;
            } else if (polarity == -1) {
                return Color.goldenRod;
            }
        }
        return Color.white;
    }
    public Vector2 GetColorPos() {
        Vector2 output = new Vector2(0.25f, 0.25f);
        if (!isValid()) {
            return new Vector2(0.75f, 0.75f);
        } else if (type == "extract" && validArea()) {
            return new Vector2(0.25f, 0.75f);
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

    public bool validElement() {
        return (element == "fire" || element == "earth" || element == "air" || element == "water") && (polarity == -1 || polarity == 1);
    }

    public bool validArea() {
        return area == "mind" || area == "head" || area == "body" || area == "limbs";
    }

    public bool isValid() {
        bool validElement = element == "fire" || element == "earth" || element == "air" || element == "water";
        bool validArea = area == "mind" || area == "head" || area == "body" || area == "limbs";
        bool validPolarity = polarity == -1 || polarity == 1;
        if (type == "extract") {
            if (validArea) {
                return true;
            } else if (validElement && validPolarity) {
                return true;
            }
        } else if (validArea && validElement && validPolarity) {
            return true;
        }
        return false;

        /* if (element != "fire" && element != "earth" && element != "air" && element != "water") {
            return false;
        }
        if (area != "mind" && area != "head" && area != "body" && area != "limbs") {
            Debug.Log("invalid area: " + area);
            return false;
        } */
        /* if (polarity != 1 && polarity != -1) {
            Debug.Log("invalid polarity: " + area);
            return false;
        }
        return true; */
    }

    public override string getInfo() {
        // Debug.Log("element = (" + element+"), area= ("+area+")");
        if (!isValid()) {
            description = "";
            return description;
        }
        if (identified) {
            description = element + "\n" /* + description */;
            if (polarity == 1) {
                description = "increases " + description;
            } else if (polarity == -1) {
                description = "decreases " + description;
            }
            if (area == "mind" || area == "head" || area == "body" || area == "limbs" || area == "skin") {
                description += "affects the " + area;
            }
        } else {
            description = "effects unknown";
        }

        return description;
    }

    public IngredientObject(Color c, Mesh m) {
        // material = new Material(Shader.Find("Universal Render Pipeline/Lit"));
        // material.color = c;
        color = c;
        model = m;
    }

    public IngredientObject(string nameIn, Sprite icon) {
        // material = new Material(Shader.Find("Universal Render Pipeline/Lit"));
        // material.color = c;
        color = Color.white;
        name = nameIn;
        thumbnail = icon;
    }

    public IngredientObject() {
        description = "empty ingredient";
    }

}
