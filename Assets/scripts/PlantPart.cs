using System;
using UnityEngine;

public class PlantPart {
    public string type;
    public Color color;
    public Vector2 colorPos;
    public Mesh model;
    // public string name;
    public Sprite image;
    public int shapeIndex;

    public PlantPart(string typeIn, Color colorIn, Mesh modelIn, Sprite imageIn, int colorIndex) {
        type = typeIn;
        color = colorIn;
        model = modelIn;
        image = imageIn;
        colorPos = getColorPos(colorIndex);
        model.uv = coneMaker.setMeshColor(model, colorPos);
    }

    public PlantPart(PartTemplate template, Mesh modelIn, Sprite imageIn) {
        type = template.type;
        color = template.color;
        shapeIndex = template.shapeIndex;
        colorPos = template.colorPos;
        model = modelIn;
        image = imageIn;
        model.uv = coneMaker.setMeshColor(model, colorPos);
    }

    public string toJson() {
        string json = "{";
        // json += "\"name\": \"" + name + "\", ";
        json += "\"type\": \"" + type + "\", ";
        json += "\"color\": " + JsonUtility.ToJson(color) + ", ";
        json += "\"shapeIndex\": " + shapeIndex + ", ";
        json += "\"colorPos\": " + JsonUtility.ToJson(colorPos) + ", ";
        json += "}";
        return json;
    }

    public override string ToString() {
        string outputName = "";
        // outputName += "\"name\": \"" + name + "\", ";
        outputName += "\"type\": \"" + type + "\", ";
        outputName += "\"color\": " + JsonUtility.ToJson(color) + ", ";
        outputName += "\"shapeIndex\": " + shapeIndex + ", ";
        outputName += "\"colorPos\": " + JsonUtility.ToJson(colorPos) + ", ";
        return outputName;

    }

    /*  public Mesh GetMesh() {
           model.uv = coneMaker.setMeshColor(model, colorPos);
           return model;
       } */

    /*  public PlantPart(string typeIn, Color colorIn, Mesh modelIn, Sprite imageIn) {
           type = typeIn;
           color = colorIn;
           model = modelIn;
           image = imageIn;
           generateName();
       } */

    public Vector2 getColorPos(int index) {
        float row = 0;
        if (type == "leaf") { row = 4; } else if (type == "flower") { row = 3; } else if (type == "bark") { row = 2; } else if (type == "fruit") { row = 1; } else if (type == "mushroom") { row = 0; }

        row = (50 + (105 * row)) / 520f;
        float col = (50 + (105 * index)) / 1360f;
        Vector2 pos = new Vector2(col, row);
        return pos;
    }

    public Vector2[] getUVs(int length) {
        Vector2[] newUV = new Vector2[length];
        for (int i = 0; i < length; i++) {
            newUV[i] = colorPos;
        }
        return newUV;
    }

    public Vector2[] getUVs() {
        int length = model.uv.Length;
        Vector2[] newUV = new Vector2[length];
        for (int i = 0; i < length; i++) {
            newUV[i] = colorPos;
        }
        return newUV;
    }




    /* public IngredientObject getItem() {
        IngredientObject item = new IngredientObject(color, model);
        // item.name = name;
        item.thumbnail = image;
        return item;
    } */

    public IngredientObject getItem(string speciesName) {
        IngredientObject item = new IngredientObject(color, model);
        item.name = speciesName;
        item.thumbnail = image;
        return item;
    }

    /* public void generateName() {
        name = describeColor(color) + " " + makeName() + " " + type;
    }

    public string makeName() {
        string[] alphabet = new string[] { "a", "b", "c", "d", "e", "f", "g", "h", "i", "j", "k", "l", "m", "n", "o", "p", "r", "s", "t", "u", "v", "w", "x", "y", "z" };
        string[] vowels = new string[] { "a", "e", "i", "o", "u" };
        string[] consonants = new string[] { "b", "c", "d", "f", "g", "h", "k", "l", "m", "n", "p", "r", "s", "t", "v", "w", "z" };
        int length = UnityEngine.Random.Range(3, 10);
        string name = "";

        for (int i = 0; i < length; i++) {
            if (i % 3 == 0) {
                name += consonants[UnityEngine.Random.Range(0, consonants.Length)];
            } else if (i % 3 == 1) {
                char letter = (char)(UnityEngine.Random.Range(97, 113));
                name += letter;
            } else if (i % 3 == 2) {
                name += vowels[UnityEngine.Random.Range(0, vowels.Length)];
            }

        }
        return name;
    } */

    public string getAdjective() {
        int mode = UnityEngine.Random.Range(0, 3);
        if (mode == 0) {
            return describeColor(color);
        }
        return "";
    }

    public string describeColor(Color c) {
        string description = "";
        //string[] options = new string[] { };
        int mode = UnityEngine.Random.Range(0, 3);

        if ((color.grayscale > 0.7 || color.grayscale < 0.2) && mode == 0) {

        } else {
            if (c == Color.blue) {
                description = "blue";
            } else if (c == Color.cornflowerBlue) {
                description = "blue";
            } else if (c == Color.crimson) {
                description = "red";
            } else if (c == Color.darkGreen) {
                description = "green";
            } else if (c == Color.darkOliveGreen) {
                description = "green";
            } else if (c == Color.darkViolet) {
                description = "purple";
            } else if (c == Color.firebrick) {
                description = "red";
            } else if (c == Color.forestGreen) {
                description = "green";
            } else if (c == Color.gold) {
                description = "yellow";
            } else if (c == Color.green) {
                description = "green";
            } else if (c == Color.greenYellow) {
                description = "green";
            } else if (c == Color.hotPink) {
                description = "pink";
            } else if (c == Color.indigo) {
                description = "purple";
            } else if (c == Color.lightSalmon) {
                description = "pink";
            } else if (c == Color.limeGreen) {
                description = "green";
            } else if (c == Color.magenta) {
                description = "pink";
            } else if (c == Color.mediumSlateBlue) {
                description = "blue";
            } else if (c == Color.olive) {
                description = "green";
            } else if (c == Color.oliveDrab) {
                description = "green";
            } else if (c == Color.orange) {
                description = "orange";
            } else if (c == Color.purple) {
                description = "purple";
            } else if (c == Color.red) {
                description = "red";
            } else if (c == Color.seaGreen) {
                description = "green";
            } else if (c == Color.tomato) {
                description = "red";
            } else if (c == Color.turquoise) {
                description = "blue";
            } else if (c == Color.yellow) {
                description = "yellow";
            } else if (c == Color.saddleBrown) {
                description = "brown";
            } else if (c == Color.sienna) {
                description = "brown";
            } else if (c == Color.burlywood) {
                description = "brown";
            } else if (c == Color.darkGoldenRod) {
                description = "brown";
            } else if (c == Color.peru) {
                description = "brown";
            } else if (c == Color.tan) {
                description = "brown";
            } else if (c == Color.brown) {
                description = "brown";
            } else if (c == Color.chocolate) {
                description = "brown";
            } else if (c == Color.coral) {
                description = "orange";
            } else if (c == Color.brown) {
                description = "brown";
            } else if (c == Color.darkRed) {
                description = "red";
            } else if (c == Color.goldenRod) {
                description = "yellow";
            } else if (c == Color.indianRed) {
                description = "red";
            } else if (c == Color.paleTurquoise) {
                description = "blue";
            } else if (c == Color.rebeccaPurple) {
                description = "purple";
            } else if (c == Color.navyBlue) {
                description = "blue";
            } else {
                description = "mysterious";
            }
        }
        return description;
    }

}




