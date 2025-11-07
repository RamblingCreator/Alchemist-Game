using UnityEngine;
using System.Collections.Generic;
using Unity.VisualScripting;
using System.IO;
using UnityEditor;
using System.Linq;

public class worldGenerator : MonoBehaviour, ISaveable {
    /* public Dictionary<string, Color[]> partColors = new Dictionary<string, Color[]>();
    public Dictionary<string, Mesh[]> partModels = new Dictionary<string, Mesh[]>();
    public Dictionary<string, Sprite[]> partImages = new Dictionary<string, Sprite[]>(); */

    
    public ItemDatabase db;

    public GameObject worldPlane;
    public List<PlantSpecies> species = new List<PlantSpecies>();
    [TextAreaAttribute(20, 30)] public string savedSpecies;
    [TextAreaAttribute(20, 30)] public string savedInstances;


    List<GameObject> plantInstances = new List<GameObject>();

    int elementIndex = 0;
    string[] elements = new string[] { "water", "air", "fire", "earth" };
    string[] areas = new string[] { "mind", "head", "body", "limbs" };
    List<string> areaOptions = new List<string>();

    public Dictionary<string, ItemObject> items = new Dictionary<string, ItemObject>();

    public int speciesToMake = 1;
    public int amountPerSpecies = 1;

    void Start() {
        //loadItems();
        /* loadColors(); */
        /* loadModels(); */
        /* loadImages(); */


        //savedSpecies = Resources.Load()
        /* string path = "Assets/Resources/SavedSpecies.txt";
        //Read the text from directly from the test.txt file
        StreamReader reader = new StreamReader(path);
        savedSpecies = reader.ReadToEnd();
        reader.Close();
        reader = new StreamReader("Assets/Resources/SavedInstances.txt");
        savedInstances = reader.ReadToEnd();
        reader.Close(); */
        loadFromFile();
        // if (savedInstances != "" && savedSpecies != "") {
        if (JsonReader.IsValidJson(savedInstances) && JsonReader.IsValidJson(savedSpecies)) {
            loadFromJson(savedSpecies);
            loadInstances(savedInstances);
        } else {
            generateSpecies(speciesToMake, amountPerSpecies);

        }


        /* string json = species[0].toJson();
        //Debug.Log(json);
        // Debug.Log(species[0].toJson());
        // Dictionary<string, string> inputDict = JsonReader.jsonToDict(json);

        // json = JsonUtility.ToJson(species[0]);
        // Debug.Log(JsonUtility.ToJson(species[0].numbers));
        Debug.Log(JsonUtility.ToJson(species.ToArray()));
        Debug.Log(species[0].toJson());
        SpeciesLoader inputClass = new SpeciesLoader();
        JsonUtility.FromJsonOverwrite(json, inputClass);
        inputClass.printInfo(); */
        /* int[] numbers = new int[] { 1, 3, 5, 8, 13 };

        string json = saveToJson();
        Debug.Log(JsonUtility.ToJson(numbers));
        Debug.Log(json); */
    }

    public void loadFromFile() {
        string path = "Assets/Resources/SavedSpecies.txt";
        //Read the text from directly from the test.txt file
        StreamReader reader = new StreamReader(path);
        savedSpecies = reader.ReadToEnd();
        reader.Close();
        reader = new StreamReader("Assets/Resources/SavedInstances.txt");
        savedInstances = reader.ReadToEnd();
        reader.Close();
    }

    public void saveToFile() {
        saveToJson();
        saveInstances();

        string path = "Assets/Resources/SavedInstances.txt";
        //Write some text to the test.txt file
        StreamWriter writer = new StreamWriter(path, false);
        writer.WriteLine(savedInstances);
        writer.Close();
        writer = new StreamWriter("Assets/Resources/SavedSpecies.txt", false);
        writer.WriteLine(savedSpecies);
        writer.Close();
        //Re-import the file to update the reference in the editor
        AssetDatabase.ImportAsset(path);
        TextAsset asset = (TextAsset)Resources.Load("test");
    }

    [InspectorButton("regenerateSpecies")] public bool RemakeSpecies;

    public void regenerateSpecies() {
        foreach (GameObject thisInstance in plantInstances) {
            GameObject.Destroy(thisInstance);
        }
        plantInstances = new List<GameObject>();
        species = new List<PlantSpecies>();

        generateSpecies(speciesToMake, amountPerSpecies);
    }

    void generateSpecies(int speciesAmount, int instancesPer) {
        for (int i = 0; i < speciesAmount; i++) {
            PlantSpecies newSpecies = NewSpecies();
            int attempts = 0;
            while (!checkUnique(newSpecies)) {
                newSpecies = NewSpecies();
                attempts++;
                if (attempts >= 10) {
                    Debug.Log("couldn't fix duplicate species");
                    break;
                }
            }
            species.Add(newSpecies);
        }
        for (int i = 0; i < species.Count; i++) {
            instanceOnPlane(species[i], instancesPer);
        }
    }

    [InspectorButton("saveSpeciesJson")] public bool saveSpecies;
    [InspectorButton("loadSpeciesJson")] public bool loadSpecies;

    public void saveSpeciesJson() {
        /* saveToJson();
        saveInstances(); */
        saveToFile();
    }

    public void loadSpeciesJson() {
        loadFromJson(savedSpecies);
        loadInstances(savedInstances);
    }


    public string saveToJson() {
        string[] speciesJson = new string[species.Count];
        SpeciesLoader[] templates = new SpeciesLoader[species.Count];

        for (int i = 0; i < species.Count; i++) {
            speciesJson[i] = species[i].toJson();
            templates[i] = new SpeciesLoader(species[i]);
        }
        savedSpecies = JsonReader.ArrayToJson(speciesJson);
        return JsonReader.ArrayToJson(speciesJson);
    }

    public string saveInstances() {
        string[] instancesJson = new string[plantInstances.Count];
        PlantTemplate[] templates = new PlantTemplate[plantInstances.Count];

        for (int i = 0; i < plantInstances.Count; i++) {
            templates[i] = new PlantTemplate(plantInstances[i].GetComponent<Plant>());
            instancesJson[i] = JsonUtility.ToJson(templates[i]);
        }

        savedInstances = JsonReader.ArrayToJson(instancesJson);
        return savedInstances;
    }


    public void loadFromJson(string json) {

        foreach (GameObject thisInstance in plantInstances) {
            GameObject.Destroy(thisInstance);
        }
        plantInstances = new List<GameObject>();
        species = new List<PlantSpecies>();

        string[] speciesJson = JsonReader.ArrayFromJson<string>(json);
        SpeciesLoader[] templates = new SpeciesLoader[speciesJson.Length];
        for (int i = 0; i < templates.Length; i++) {
            templates[i] = JsonUtility.FromJson<SpeciesLoader>(speciesJson[i]);
        }
        // SpeciesLoader[] templates = JsonReader.ArrayFromJson<SpeciesLoader>(json);
        for (int i = 0; i < templates.Length; i++) {
            PlantSpecies thisSpecies = new PlantSpecies();
            Dictionary<string, PlantPart> partsDict = new Dictionary<string, PlantPart>();

            if (templates[i].type == "flower") {
                thisSpecies = new Flower(templates[i]);
                partsDict.Add("leaf", loadPartTemplate(templates[i].leafPart));
                partsDict.Add("flower", loadPartTemplate(templates[i].flowerPart));
            } else if (templates[i].type == "herb") {
                thisSpecies = new Herb(templates[i]);
                partsDict.Add("leaf", loadPartTemplate(templates[i].leafPart));
            } else if (templates[i].type == "bush") {
                thisSpecies = new Bush(templates[i]);
                partsDict.Add("leaf", loadPartTemplate(templates[i].leafPart));
                partsDict.Add("fruit", loadPartTemplate(templates[i].fruitPart));
                partsDict.Add("flower", loadPartTemplate(templates[i].flowerPart));
            } else if (templates[i].type == "tree") {
                thisSpecies = new BigTree(templates[i]);
                partsDict.Add("flower", loadPartTemplate(templates[i].flowerPart));
                partsDict.Add("fruit", loadPartTemplate(templates[i].fruitPart));
                partsDict.Add("bark", loadPartTemplate(templates[i].barkPart));
                partsDict.Add("leaf", loadPartTemplate(templates[i].leafPart));
            } else if (templates[i].type == "mushroom") {
                thisSpecies = new Mushroom(templates[i]);
                partsDict.Add("mushroom", loadPartTemplate(templates[i].mushroomPart));
            }
            /* thisSpecies.loadFromTemplate(templates[i]); */
            thisSpecies.addParts(partsDict);
            /* thisSpecies.resource = JsonUtility.FromJson<IngredientObject>(templates[i].resource);
            thisSpecies.resource = JsonUtility.FromJson<IngredientObject>(templates[i].resource); */
            /* thisSpecies.setResource(templates[i].element, templates[i].polarity, templates[i].area);
            thisSpecies.resource.id = templates[i].speciesID+20; */
            thisSpecies.resource = thisSpecies.getItem(thisSpecies.resourcePart);
            thisSpecies.setResource(templates[i]);
            species.Add(thisSpecies);
            Debug.Log(templates[i]);
        }
    }

    public void loadInstances(string json) {
        string[] instancesJson = JsonReader.ArrayFromJson<string>(json);
        PlantTemplate[] templates = new PlantTemplate[instancesJson.Length];
        for (int i = 0; i < templates.Length; i++) {
            templates[i] = JsonUtility.FromJson<PlantTemplate>(instancesJson[i]);
        }

        for (int i = 0; i < templates.Length; i++) {
            PlantSpecies p = species.Find(x => x.speciesID == templates[i].parentSpeciesID);
            GameObject newPlant = p.getInstance();/* 
            newPlant.GetComponent<Plant>().parentSpecies = p;
            newPlant.GetComponent<Plant>().parentSpeciesID = p.speciesID; */

            GameObject plantInstance = Instantiate(newPlant, templates[i].position, new Quaternion());
            /* plantInstance.GetComponent<Plant>().setItem(p.resource);
            plantInstance.name = p.speciesName; */
            if (!templates[i].hasResource) {
                plantInstance.GetComponent<Plant>().removeResource();
            }
            plantInstances.Add(plantInstance);
        }
    }


    public PlantPart loadPartTemplate(string partJson) {
        db.test();
        PartTemplate template = JsonUtility.FromJson<PartTemplate>(partJson);
        Mesh model = db.partModels[template.type][template.shapeIndex];
        Sprite image = db.partImages[template.type][template.shapeIndex];
        PlantPart p = new PlantPart(template, model, image);
        return p;
    }




    public void instanceOnPlane(PlantSpecies p, int amount) {
        Mesh plane = worldPlane.GetComponent<MeshFilter>().mesh;
        Vector3 bounds = plane.bounds.size * worldPlane.transform.localScale.x;
        //Debug.Log(bounds);
        GameObject newPlant;
        Vector3 pos = worldPlane.transform.position;
        for (int i = 0; i < amount; i++) {
            float x = pos.x + (bounds.x / -2) + Random.Range(0, bounds.x);
            float z = pos.z + (bounds.z / -2) + Random.Range(0, bounds.z);
            /* Debug.Log(p);
            Debug.Log(p.fruit); */
            newPlant = p.getInstance();
            //newPlant.GetComponent<Plant>().setItem(p.getItem());
            newPlant.GetComponent<Plant>().parentSpecies = p;
            newPlant.GetComponent<Plant>().parentSpeciesID = p.speciesID;
            GameObject plantInstance = Instantiate(newPlant, new Vector3(x, 0, z), new Quaternion());
            plantInstance.GetComponent<Plant>().setItem(p.resource);
            //plantInstance.name = p.speciesName;
            plantInstances.Add(plantInstance);
            //            Debug.Log(plantInstance.GetComponent<Plant>().item);
        }

    }

    int speciesIndex = 0;
    public string typeOverride;
    public PlantSpecies NewSpecies() {
        string[] types = { "flower", "herb", "bush"/* , "tree" */, "mushroom" };
        string type = types[Random.Range(0, types.Length)];
        type = types[speciesIndex%types.Length];
        // type = "bush";
        if (typeOverride != "" && types.Contains(typeOverride)) {
            type = typeOverride;
            
        }
        //type = types[speciesIndex];
        // type = "tree";
        speciesIndex++;
        //List<string> partNames = new List<string>();

        Dictionary<string, PlantPart> parts = new Dictionary<string, PlantPart>();
        PlantSpecies s = new PlantSpecies();
        string[] partNames = new string[0];

        if (type == "flower") {
            partNames = new string[] { "flower", "leaf" };
            s = new Flower();
            //s.setParameters();

        } else if (type == "herb") {
            partNames = new string[] { "leaf" };

            s = new Herb();
        } else if (type == "bush") {
            partNames = new string[] { "fruit", "leaf", "flower" };
            s = new Bush();
            //s.setParameters();
        } else if (type == "tree") {
            partNames = new string[] { "flower", "fruit", "leaf", "bark" };
            //partNames = new List<string>(partsArray);
            s = new BigTree();
            //s.setParameters();
        } else if (type == "mushroom") {
            partNames = new string[] { "mushroom" };
            //partNames = new List<string>(partsArray);
            s = new Mushroom();
            //
        } else {
            Debug.Log("invalid type");
        }

        //for (int i = 0; i < partNames.Count; i++) {
        for (int i = 0; i < partNames.Length; i++) {
            int colorIndex = Random.Range(0, db.partColors.Count);
            Color color = db.partColors[partNames[i]][colorIndex];

            int shape = Random.Range(0, db.partModels[partNames[i]].Length);
            //Debug.Log(partNames[i]);

            //            Debug.Log(partModels[partNames[i]].Length);
            Mesh model = db.partModels[partNames[i]][shape];
            //Debug.Log(partImages[partNames[i]].Length+"["+shape+"] = ");
            //Debug.Log(partImages[partNames[i]][shape]);
            Sprite image = db.partImages[partNames[i]][shape];


            parts.Add(partNames[i], new PlantPart(partNames[i], color, model, image, colorIndex) { shapeIndex = shape });

        }
        s.speciesID = speciesIndex;
        s.addParts(parts);
        // Debug.Log("parts: " + s.parts.Count + ", original parts: " + parts.Count);
        s.setParameters();
        if (areaOptions.Count <= 0) {
            areaOptions = new List<string>(areas);
        }
        int thisArea = Random.Range(0, areaOptions.Count);
        s.setResource(elements[(elementIndex / 2) % elements.Length], 1 + (-2 * (elementIndex % 2)), areaOptions[thisArea]);
        areaOptions.RemoveAt(thisArea);
        // Debug.Log(s.speciesName + ": " + s.resource.element + "= " + s.resource.polarity + ", id = " + speciesIndex);
        s.resource.id = speciesIndex + 20;
        s.resource.description = s.resource.getInfo();
        elementIndex++;
        return s;
    }

    public bool checkUnique(PlantSpecies newSpecies) {
        bool isUnique = true;
        for (int i = 0; i < species.Count; i++) {
            if (species[i].type != newSpecies.type) { continue; }
            //Debug.Log(species[i]+" =? "+newSpecies);
            //Debug.Log(species[i].resourcePart+" =? "+newSpecies.resourcePart);
            /* Debug.Log(species[i].resourcePart.model+" =? "+newSpecies.resourcePart.model);
            Debug.Log(species[i].resourcePart.color+" =? "+newSpecies.resourcePart.color); */
            if (species[i].resourcePart.model == newSpecies.resourcePart.model &&
            species[i].resourcePart.color == newSpecies.resourcePart.color) {
                isUnique = false;
            }
        }
        if (newSpecies.type == "mushroom" || newSpecies.type == "herb") {
            return isUnique;
        }
        for (int i = 0; i < species.Count; i++) {
            if (species[i].type != newSpecies.type) {
                continue;
            }
            bool sameResourceShape = species[i].resourcePart.model == newSpecies.resourcePart.model;
            bool sameResourceColor = species[i].resourcePart.color == newSpecies.resourcePart.color;
            bool sameLeafShape = species[i].getLeaf().model == newSpecies.getLeaf().model;
            bool sameLeafColor = species[i].getLeaf().color == newSpecies.getLeaf().color;
            bool isSimilar = compareAmount(3, sameResourceShape, sameResourceColor, sameLeafShape, sameLeafColor);
            if (isSimilar) {
                isUnique = false;
            }
        }
        return isUnique;
    }


    public bool compareAmount(int threshold, params bool[] statements) {
        int amount = 0;
        for (int i = 0; i < statements.Length; i++) {
            if (statements[i]) {
                amount++;
            }
        }
        if (amount >= threshold) {
            return true;
        }
        return false;
    }

    public Dictionary<string, ItemObject> loadItems() {
        items = new Dictionary<string, ItemObject>();
        /* Object[] loads = Resources.LoadAll("InventorySprites/area_head");
        Debug.Log(loads.Length+", "+loads[1]); */
        //        Debug.Log(Resources.Load("InventorySprites/area_head")+", "+Resources.Load("InventorySprites/area_head").GetType());
        items.Add("extract_head", new IngredientObject("head extract", (Sprite)Resources.Load("InventorySprites/extract_head", typeof(Sprite))) { area = "head", type = "potion", id = 0 });
        items.Add("extract_body", new IngredientObject("body extract", (Sprite)Resources.Load("InventorySprites/extract_torso", typeof(Sprite))) { area = "body", type = "potion", id = 1 });
        items.Add("extract_mind", new IngredientObject("mind extract", (Sprite)Resources.Load("InventorySprites/extract_mind", typeof(Sprite))) { area = "mind", type = "potion", id = 2 });
        items.Add("extract_limbs", new IngredientObject("limbs extract", (Sprite)Resources.Load("InventorySprites/extract_limbs", typeof(Sprite))) { area = "limbs", type = "potion", id = 3 });
        items.Add("element_extract", new IngredientObject("element extract", (Sprite)Resources.Load("InventorySprites/extract_element", typeof(Sprite))) { type = "potion", id = 4 });
        //items.Add("area_head", new IngredientObject("head extract", (Sprite)Resources.Load("area_head")){area = "head", type="potion", id=5});
        return items;
    }
/* 
    public void loadColors() {
        Color[] leaf = { Color.olive, Color.darkOliveGreen, Color.greenYellow, Color.green, Color.forestGreen, Color.limeGreen, Color.seaGreen, Color.darkGreen, Color.oliveDrab };
        Color[] flower = { Color.orange, Color.tomato, Color.hotPink, Color.magenta, Color.red, Color.purple, Color.cornflowerBlue, Color.turquoise, Color.yellow, Color.gold };
        Color[] bark = { Color.saddleBrown, Color.sienna, Color.burlywood, Color.darkGoldenRod, Color.peru, Color.tan, Color.brown };
        Color[] fruit = { Color.blue, Color.crimson, Color.darkViolet, Color.indigo, Color.lightSalmon, Color.gold, Color.firebrick, Color.orange, Color.mediumSlateBlue };
        Color[] mushroom = { Color.chocolate, Color.coral, Color.brown, Color.darkRed, Color.gold, Color.goldenRod, Color.indianRed, Color.mediumSlateBlue, Color.paleTurquoise, Color.rebeccaPurple, Color.saddleBrown, Color.seaGreen, Color.navyBlue };
        partColors.Add("leaf", leaf);
        partColors.Add("flower", flower);
        partColors.Add("bark", bark);
        partColors.Add("fruit", fruit);
        partColors.Add("mushroom", mushroom);
    }

    public string getRGBstring(Color[] colors) {
        string colorString = "";
        foreach (Color c in colors) {
            int red = (int)(c.r * 255);
            int green = (int)(c.g * 255);
            int blue = (int)(c.b * 255);
            colorString += red + " " + green + " " + blue + "|";
        }
        return colorString;
    }

    public void loadModels() {

        
        var flowers = Resources.LoadAll("models/flowers", typeof(Mesh));

        Debug.Log(flowers.GetType());
        Mesh[] flower = (Mesh[])flowers.Select((thisFlower) => (Mesh)thisFlower);

        // Mesh[] flower = new Mesh[flowers.Length];
        // for (int i = 0; i < flowers.Length; i++) {
        //     flower[i] = (Mesh)flowers[i];
        // }

        var leaves = Resources.LoadAll("models/tree leaves", typeof(Mesh));
        Mesh[] leaf = new Mesh[leaves.Length];
        for (int i = 0; i < leaves.Length; i++) {
            leaf[i] = (Mesh)leaves[i];
        }

        var fruits = Resources.LoadAll("models/fruit", typeof(Mesh));
        Mesh[] fruit = new Mesh[fruits.Length];
        for (int i = 0; i < fruits.Length; i++) {
            fruit[i] = (Mesh)fruits[i];
        }

        var mushrooms = Resources.LoadAll("models/mushrooms", typeof(Mesh));
        Mesh[] mushroom = new Mesh[mushrooms.Length];
        for (int i = 0; i < mushrooms.Length; i++) {
            mushroom[i] = (Mesh)mushrooms[i];
        }

        var barks = Resources.LoadAll("models/bark", typeof(Mesh));
        Mesh[] bark = new Mesh[barks.Length];
        for (int i = 0; i < barks.Length; i++) {
            bark[i] = (Mesh)barks[i];
        }


        partModels.Add("leaf", leaf);
        partModels.Add("flower", flower);
        partModels.Add("bark", bark);
        partModels.Add("fruit", fruit);
        partModels.Add("mushroom", mushroom);
    }

    public void loadImages() {
        var flowers = Resources.LoadAll("images/flowers", typeof(Sprite));
        Sprite[] flower = new Sprite[flowers.Length];
        for (int i = 0; i < flowers.Length; i++) {
            flower[i] = (Sprite)flowers[i];
        }

        var leaves = Resources.LoadAll("images/leaves", typeof(Sprite));
        Sprite[] leaf = new Sprite[leaves.Length];
        for (int i = 0; i < leaves.Length; i++) {
            leaf[i] = (Sprite)leaves[i];
        }

        var fruits = Resources.LoadAll("images/fruit", typeof(Sprite));
        Sprite[] fruit = new Sprite[fruits.Length];
        for (int i = 0; i < fruits.Length; i++) {
            fruit[i] = (Sprite)fruits[i];
        }


        var mushrooms = Resources.LoadAll("images/mushrooms", typeof(Sprite));
        Sprite[] mushroom = new Sprite[mushrooms.Length];
        for (int i = 0; i < mushrooms.Length; i++) {
            mushroom[i] = (Sprite)mushrooms[i];
        }

        var barks = Resources.LoadAll("images/bark", typeof(Sprite));
        Sprite[] bark = new Sprite[barks.Length];
        for (int i = 0; i < barks.Length; i++) {
            bark[i] = (Sprite)barks[i];
        }


        partImages.Add("leaf", leaf);
        partImages.Add("flower", flower);
        partImages.Add("bark", bark);
        partImages.Add("fruit", fruit);
        partImages.Add("mushroom", mushroom);
    } */

}
