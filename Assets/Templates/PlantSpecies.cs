using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using JetBrains.Annotations;
using UnityEngine.Video;
using static coneMaker;


public class PlantSpecies /* : ScriptableObject */ {
    /*  string[] potentialSymptomsList = { "Pain", "Nausea", "Congestion", "Fever", "Poison", "Rash", "Aches", "Spasms", "Confusion", "Swelling", "Itching", "Fatigue" };

     public List<string> symptomsTreated = new List<string>();
     public List<string> waysProcessed = new List<string>(); */
    public List<PlantPart> parts = new List<PlantPart>();

    public IngredientObject resource;
    public PlantPart resourcePart;
    public string type;

    public string speciesName;
    public int speciesID;

    // string partsJson;
    // public PlantPart[] partsArray;
    /* 
        public string part0;
        public string part1;
        public string part2;
        public string part3; */


    /* public string leafPart;
    public string fruitPart;
    public string flowerPart;
    public string barkPart;
    public string mushroomPart; */

    /* public int[] numbers = new int[] { 1, 3, 5, 8, 13 }; */

    /* public float height = 1f;
    public float density = 1f; */

    /* public virtual void setParameters(float a, float b) {

    }
 */

    public virtual void loadFromTemplate(SpeciesLoader template) {
        type = template.type;
        speciesName = template.speciesName;
        speciesID = template.speciesID;
    }

    public virtual string toJson() {

        // partsArray = new PlantPart[parts.Count];
        SpeciesLoader template = new SpeciesLoader(this);
        return JsonUtility.ToJson(template);
    }

    public SpeciesLoader toTemplate() {

        // partsArray = new PlantPart[parts.Count];
        SpeciesLoader template = new SpeciesLoader(this);
        return template;
    }

    public string toJsonManual() {

        Debug.Log("parts: " + parts.Count);

        string json = "{";
        json += "\"type\": \"" + type + "\", ";
        json += "\"speciesName\": \"" + speciesName + "\", ";
        json += "\"speciesID\": " + speciesID + ", ";
        json += "\"parts\": [";

        for (int i = 0; i < parts.Count; i++) {
            // json += "\"parts[" + i + "]\": " + parts[i].toJson() + ", ";
            json += parts[i].toJson();
        }
        json += "], ";

        /* json += "\"type\": \"" + type + "\", ";
        json += "\"type\": \"" + type + "\", ";
        json += "\"type\": \"" + type + "\", "; */
        json += "}";
        return json;

    }

    public virtual void setParameters() {

    }

    public virtual void setResource(SpeciesLoader template) {
        if (resource == null) {
            resource = new IngredientObject();
        }
        resource.element = template.element;
        resource.polarity = template.polarity;
        resource.area = template.area;
        resource.id = template.resourceID; //probably will cause problems
    }

    public virtual void setResource(string element, int polarity, string area) {
        resource.element = element;
        resource.polarity = polarity;
        resource.area = area;
        //        Debug.Log(resource.getInfo());
    }

    public virtual PlantPart getResourcePart() {
        return null;
    }
    public virtual PlantPart getLeaf() {
        return null;
    }

    public IngredientObject getItem(PlantPart resourcePart) {
        if (resourcePart == null) {
            Debug.Log("getting item from bad part");
            return null;
        }
        IngredientObject item = new IngredientObject(resourcePart.color, resourcePart.model);
        item.type = resourcePart.type;
        item.name = /* describeColor(resourcePart.color) + " " + */ speciesName + " " + resourcePart.type;
        item.thumbnail = resourcePart.image;
        item.colorPos = resourcePart.colorPos;
        //thumbnailIndex = resourcePart.shapeIndex;
        return item;
    }

    public virtual GameObject getInstance() {

        GameObject newObject = Resources.Load<GameObject>("plantPrefab");
        Plant p = newObject.GetComponent<Plant>();
        p.parentSpecies = this;
        p.parentSpeciesID = speciesID;
        newObject.name = speciesName;

        Mesh resourceMesh;
        Mesh baseMesh = makeMesh(out resourceMesh);

        newObject.GetComponent<MeshFilter>().mesh = baseMesh;
        newObject.transform.GetChild(0).GetComponent<MeshFilter>().mesh = resourceMesh;

        setColliders(newObject);
        p.setItem(resource);
        return newObject;

        /* GameObject newObject = Resources.Load<GameObject>("plantPrefab");
        newObject.name = speciesName;
        //PrefabUtility.UnpackPrefabInstance(newObject, PrefabUnpackMode.Completely, InteractionMode.AutomatedAction);
        Plant p = newObject.GetComponent<Plant>();

        Mesh GeneratedFruit = new Mesh();


        newObject.GetComponent<MeshFilter>().mesh = makeMesh(out GeneratedFruit);
        newObject.transform.GetChild(0).GetComponent<MeshFilter>().mesh = GeneratedFruit; //Resources.Load<Mesh>("testFruit");

        setColliders(newObject);

        if (resourcePart == null) {
            Debug.LogError("no fruit");
        }
        return newObject; */
    }

    /* public void updateInstance(GameObject instance) {
        GameObject newObject = Resources.Load<GameObject>("plantPrefab");
        newObject.name = "bush";
        //PrefabUtility.UnpackPrefabInstance(newObject, PrefabUnpackMode.Completely, InteractionMode.AutomatedAction);
        Plant p = newObject.GetComponent<Plant>();

        Mesh GeneratedFruit = new Mesh();
        newObject.GetComponent<MeshFilter>().mesh = makeMesh(out GeneratedFruit);

        newObject.transform.GetChild(0).GetComponent<MeshFilter>().mesh = GeneratedFruit; //Resources.Load<Mesh>("testFruit");

        setColliders(newObject);

        if (resourcePart == null) {
            Debug.LogError("no fruit");
        }
        return newObject;
    } */



    public void setColliders(GameObject newObject) {

        float padding = 0.05f;

        Mesh mainMesh = newObject.GetComponent<MeshFilter>().sharedMesh;
        Mesh subMesh = newObject.transform.GetChild(0).GetComponent<MeshFilter>().sharedMesh;
        CombineInstance[] parts = new CombineInstance[2];
        Mesh fullMesh = new Mesh();
        fullMesh.indexFormat = UnityEngine.Rendering.IndexFormat.UInt32;
        if (mainMesh != null) {
            parts[0] = newInstance(mainMesh, newObject.transform);
        }
        if (subMesh != null) {
            parts[1] = newInstance(subMesh, newObject.transform.GetChild(0).transform);
        }
        if (mainMesh == null && subMesh == null) {
            return;
        }
        fullMesh.CombineMeshes(parts, true, true);
        if (fullMesh == null) { return; }
        float avgWidth = (fullMesh.bounds.extents.x + fullMesh.bounds.extents.z) / 2;
        newObject.GetComponent<CapsuleCollider>().radius = avgWidth+padding;
        newObject.GetComponent<CapsuleCollider>().height = fullMesh.bounds.size.y+(padding*2);
        newObject.GetComponent<CapsuleCollider>().center = new Vector3(0, fullMesh.bounds.extents.y, 0);
        newObject.GetComponent<CapsuleCollider>().isTrigger = true;
    }



    public virtual void addParts(Dictionary<string, PlantPart> partsDict) {
        foreach (var part in partsDict) {
            parts.Add(part.Value);
        }
        
        /* PlantPart tempPart;
        if (partsDict.TryGetValue("leaf", out tempPart)) {
            leafPart = JsonUtility.ToJson(tempPart);
        }
        if (partsDict.TryGetValue("fruit", out tempPart)) {
            fruitPart = JsonUtility.ToJson(tempPart);
        }
        if (partsDict.TryGetValue("flower", out tempPart)) {
            flowerPart = JsonUtility.ToJson(tempPart);
        }
        if (partsDict.TryGetValue("bark", out tempPart)) {
            barkPart = JsonUtility.ToJson(tempPart);
        }
        if (partsDict.TryGetValue("mushroom", out tempPart)) {
            mushroomPart = JsonUtility.ToJson(tempPart);
        } */
    }

    public virtual void nameGenerator() {

    }

    public virtual Mesh makeMesh(out Mesh resourceMesh) {
        resourceMesh = new Mesh();
        Debug.Log("attempting to make generic mesh");
        return null;
    }

    /* public string getAdjective() {

    } */

    public virtual IngredientObject getItem() {
        return null;
    }

    /* public void generateName() {
        name = describeColor(color) + " " + makeName() + " " + type;

    } */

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
    }

    /* public string getAdjective() {
        int mode = UnityEngine.Random.Range(0, 3);
        if (mode == 0) {
            return describeColor(color);
        }
        return "";
    } */

    public string describeColor(Color c) {
        string description = "";
        //string[] options = new string[] { };
        int mode = UnityEngine.Random.Range(0, 3);

        if ((c.grayscale > 0.7 || c.grayscale < 0.2) && mode == 0) {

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