using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System;

public class JsonReader {
    public static T[] ArrayFromJson<T>(string json) {
        Wrapper<T> wrapper = new Wrapper<T>();
        try {
            wrapper = UnityEngine.JsonUtility.FromJson<Wrapper<T>>(json);
        } catch (System.Exception) {
            Debug.Log("string is not valid json: " + json);
            throw;
        }

        return wrapper.Items;
    }

    public static string ArrayToJson<T>(T[] array) {
        Wrapper<T> wrapper = new Wrapper<T>();
        wrapper.Items = array;
        return UnityEngine.JsonUtility.ToJson(wrapper);
    }

    [Serializable]
    private class Wrapper<T> {
        public T[] Items;
    }

    public static bool IsValidJson(string jsonString) {
        try {
            JsonUtility.FromJsonOverwrite(jsonString, new object());
            return true;
        } catch (System.Exception) {
            return false;
        }
    }
}




public class ItemTemplate {
    public int id;
    public string name;
    public string description;

}


public class IngredientTemplate : ItemTemplate {
    public string type;
    public Color color;
    public Vector2 colorPos;
    public int shapeIndex;
    public IngredientTemplate() { }
    public IngredientTemplate(IngredientObject original) {

    }
}

public class PartTemplate {
    public string type;
    public Color color;
    public Vector2 colorPos;
    public int shapeIndex;
    public PartTemplate() { }
    public PartTemplate(PlantPart original) {
        if (original == null) {
            return;
        }
        type = original.type;
        color = original.color;
        colorPos = original.colorPos;
        shapeIndex = original.shapeIndex;
    }
}

public class SpeciesLoader {

    public string type;
    public List<PartTemplate> parts = new List<PartTemplate>();
    public PlantPart[] partsArray;
    public string speciesName;
    public int speciesID;


    // public string resource;
    public string element;
    public string area;
    public int polarity;
    public int resourceID;

    public string leafPart;
    public string fruitPart;
    public string flowerPart;
    public string barkPart;
    public string mushroomPart;

    public float parameterA;
    public float parameterB;
    public float parameterC;

    public SpeciesLoader() { }
    public SpeciesLoader(PlantSpecies original) {

        resourceID = original.resource.id;
        element = original.resource.element;
        area = original.resource.area;
        polarity = original.resource.polarity;


        //resource = JsonUtility.ToJson(original.resource);
        type = original.type;
        speciesName = original.speciesName;
        speciesID = original.speciesID;

        PlantPart tempPart;

        tempPart = original.parts.Find(x => x.type == "leaf");
        leafPart = JsonUtility.ToJson(new PartTemplate(tempPart));
        tempPart = original.parts.Find(x => x.type == "fruit");
        fruitPart = JsonUtility.ToJson(new PartTemplate(tempPart));
        tempPart = original.parts.Find(x => x.type == "flower");
        flowerPart = JsonUtility.ToJson(new PartTemplate(tempPart));
        tempPart = original.parts.Find(x => x.type == "bark");
        barkPart = JsonUtility.ToJson(new PartTemplate(tempPart));
        tempPart = original.parts.Find(x => x.type == "mushroom");
        mushroomPart = JsonUtility.ToJson(new PartTemplate(tempPart));


        if (original.GetType() == typeof(Bush)) {
            Bush converted = (Bush)original;
            parameterA = converted.height;
            parameterB = converted.branchAmount;
            parameterC = converted.radius;
        } else if (original.GetType() == typeof(Flower)) {
            Flower converted = (Flower)original;
            parameterA = converted.leafSize;
            parameterB = converted.height;
            parameterC = converted.leafAmount;
        } else if (original.GetType() == typeof(Herb)) {
            Herb converted = (Herb)original;
            parameterA = converted.leafSize;
            parameterB = converted.stemLength;
            parameterC = converted.leafAmount;
        } else if (original.GetType() == typeof(BigTree)) {
            BigTree converted = (BigTree)original;
            parameterA = converted.height;
            parameterB = converted.trunkThickness;
            parameterC = converted.iterations;
        } else if (original.GetType() == typeof(Mushroom)) {
            Mushroom converted = (Mushroom)original;
            parameterA = converted.height;
        }
        /* Debug.Log("mushroom part original: "+tempPart); */
    }


    public void printInfo() {
        Debug.Log("type: " + type);
        //        Debug.Log("parts: " + parts + ", length: " + parts.Count);
        foreach (var part in parts) {

            Debug.Log(part);
        }
        Debug.Log("leafPart: " + leafPart);/* 
        Debug.Log("fruitPart: " + fruitPart);
        Debug.Log("flowerPart: " + flowerPart);
        Debug.Log("barkPart: " + barkPart);
        Debug.Log("mushroomPart: " + mushroomPart); */
        /* for (int i=0; i<partsArray.Length; i++) {
            Debug.Log("partsArray["+i+"] = "+partsArray[i]);
        } */
        Debug.Log("speciesName: " + speciesName);
        Debug.Log("speciesID: " + speciesID);
    }
}
public class PlantTemplate {
    public Vector3 position;
    public bool hasResource;
    public int parentSpeciesID;
    public PlantTemplate(Plant original) {
        position = original.transform.position;
        hasResource = original.hasResource;
        parentSpeciesID = original.parentSpeciesID;
    }
}