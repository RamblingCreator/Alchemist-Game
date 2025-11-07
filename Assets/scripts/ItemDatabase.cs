using UnityEngine;

using UnityEngine.UI;

using UnityEditor;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "ItemDatabase", menuName = "Scriptable Objects/ItemDatabase")]
public class ItemDatabase : ScriptableObject, ISerializationCallbackReceiver {

    public Dictionary<string, Color[]> partColors;
    [Header("Colors")]
    public Color[] leafColors;
    public Color[] flowerColors;
    public Color[] barkColors;
    public Color[] fruitColors;
    public Color[] mushroomColors;

    public Color[] elementColors;

    public Dictionary<string, Mesh[]> partModels;
    [Header("Models")]
    public Mesh[] flowerModels;
    public Mesh[] leafModels;
    public Mesh[] barkModels;
    public Mesh[] fruitModels;
    public Mesh[] mushroomModels;


    public Dictionary<string, Sprite[]> partImages;
    [Header("Images")]
    public Sprite[] flowerImages;
    public Sprite[] leafImages;
    public Sprite[] barkImages;
    public Sprite[] fruitImages;
    public Sprite[] mushroomImages;

    [Header("Items")]
    public List<ItemObject> itemsList;
    public List<Sprite> itemImages;
    public Dictionary<string, ItemObject> items;


    public List<IngredientObject> ingredientsList;
    public Dictionary<string, IngredientObject> ingredients;

    // public List<Material> elementMats;
    public Material[] elementMats;

    [InspectorButton("remakePartDicts")] public bool RefreshDictionaries;
    public void remakePartDicts() {
        partModels = new Dictionary<string, Mesh[]> {
            { "leaf", leafModels },
            { "flower", flowerModels },
            { "bark", barkModels },
            { "fruit", fruitModels },
            { "mushroom", mushroomModels }
        };

        partImages = new Dictionary<string, Sprite[]> {
            { "leaf", leafImages },
            { "flower", flowerImages },
            { "bark", barkImages },
            { "fruit", fruitImages },
            { "mushroom", mushroomImages }
        };

        partColors = new Dictionary<string, Color[]> {
            { "leaf", leafColors },
            { "flower", flowerColors },
            { "bark", barkColors },
            { "fruit", fruitColors },
            { "mushroom", mushroomColors }
        };

    }

    public void test() {

        Debug.Log("Models: " + partModels.Count);
        foreach (var model in partModels) {
            Debug.Log(model.Key + ": " + model.Value.ToString());
        }
    }

    public Color GetElementColor(IngredientObject ing) {
        int index = 0;

        if (ing.element == "fire") {
            index = 0;
        } else if (ing.element == "earth") {
            index = 2;
        } else if (ing.element == "water") {
            index = 4;
        } else if (ing.element == "air") {
            index = 6;
        } else {
            return Color.white;
        }

        if (ing.polarity == -1) {
            index++;
        }
        return elementColors[index];
    }

    
    public Material GetElementMat(IngredientObject ing) {
        int index = 0;

        if (ing.element == "fire") {
            index = 0;
        } else if (ing.element == "earth") {
            index = 2;
        } else if (ing.element == "water") {
            index = 4;
        } else if (ing.element == "air") {
            index = 6;
        }

        if (ing.polarity == -1) {
            index++;
        }
        return elementMats[index];
    }


    [InspectorButton("loadItems")] public bool ReloadItems;
    public void loadItems() {
        /* items = new Dictionary<string, ItemObject> {
            { "extract_head", new IngredientObject("head extract", (Sprite)Resources.Load("InventorySprites/extract_head", typeof(Sprite))) { area = "head", type = "extract", id = 2 } },
            { "extract_body", new IngredientObject("body extract", (Sprite)Resources.Load("InventorySprites/extract_body", typeof(Sprite))) { area = "body", type = "extract", id = 2 } },
            { "extract_mind", new IngredientObject("mind extract", (Sprite)Resources.Load("InventorySprites/extract_mind", typeof(Sprite))) { area = "mind", type = "extract", id = 2 } },
            { "extract_limbs", new IngredientObject("limbs extract", (Sprite)Resources.Load("InventorySprites/extract_limbs", typeof(Sprite))) { area = "limbs", type = "extract", id = 2 } },
            { "extract_element", new IngredientObject("element extract", (Sprite)Resources.Load("InventorySprites/extract_element", typeof(Sprite))) { type = "extract", id = 3 } }
        }; */

        /* itemsList.Add(new IngredientObject("head extract", (Sprite)Resources.Load("InventorySprites/extract_head", typeof(Sprite))) { area = "head", type = "extract", id = 2 });
            itemsList.Add(new IngredientObject("body extract", (Sprite)Resources.Load("InventorySprites/extract_body", typeof(Sprite))) { area = "body", type = "extract", id = 2 });
            itemsList.Add(new IngredientObject("mind extract", (Sprite)Resources.Load("InventorySprites/extract_mind", typeof(Sprite))) { area = "mind", type = "extract", id = 2 });
            itemsList.Add(new IngredientObject("limbs extract", (Sprite)Resources.Load("InventorySprites/extract_limbs", typeof(Sprite))) { area = "limbs", type = "extract", id = 2 });
            itemsList.Add(new IngredientObject("element extract", (Sprite)Resources.Load("InventorySprites/extract_element", typeof(Sprite))) { type = "extract", id = 3 }); */
        loadItemImages();
        itemsList = new List<ItemObject> {
            /* new IngredientObject("head extract", itemImages.Find(x => x.name == "extract_head")) { area = "head", type = "extract", id = 2 },
            new IngredientObject("body extract", itemImages.Find(x => x.name == "extract_body")) { area = "body", type = "extract", id = 2 },
            new IngredientObject("mind extract", itemImages.Find(x => x.name == "extract_mind")) { area = "mind", type = "extract", id = 2 },
            new IngredientObject("limbs extract", itemImages.Find(x => x.name == "extract_limbs")) { area = "limbs", type = "extract", id = 2 },
            new IngredientObject("element extract", itemImages.Find(x => x.name == "extract_element")) { type = "extract", id = 3 } */
        };
        ingredientsList = new List<IngredientObject> {
            new IngredientObject("head extract", itemImages.Find(x => x.name == "extract_head")) { area = "head", type = "extract", id = 2 },
            new IngredientObject("body extract", itemImages.Find(x => x.name == "extract_body")) { area = "body", type = "extract", id = 2 },
            new IngredientObject("mind extract", itemImages.Find(x => x.name == "extract_mind")) { area = "mind", type = "extract", id = 2 },
            new IngredientObject("limbs extract", itemImages.Find(x => x.name == "extract_limbs")) { area = "limbs", type = "extract", id = 2 },
            new IngredientObject("element extract", itemImages.Find(x => x.name == "extract_element")) { type = "extract", id = 3 }
        };
    }

    public Sprite getImage(string imgName) {
        return itemImages.Find(x => x.name == imgName);
    }

    [InspectorButton("loadItemImages")] public bool ReloadItemImages;
    public void loadItemImages() {
        itemImages = new List<Sprite>();
        itemImages.Add((Sprite)Resources.Load("InventorySprites/extract_head", typeof(Sprite)));
        itemImages.Add((Sprite)Resources.Load("InventorySprites/extract_body", typeof(Sprite)));
        itemImages.Add((Sprite)Resources.Load("InventorySprites/extract_mind", typeof(Sprite)));
        itemImages.Add((Sprite)Resources.Load("InventorySprites/extract_limbs", typeof(Sprite)));
        itemImages.Add((Sprite)Resources.Load("InventorySprites/extract_element", typeof(Sprite)));

    }

    public void loadItemsToDict() {
        items = new Dictionary<string, ItemObject> {
            /* { "extract_head", (IngredientObject)itemsList.Find(x => x.name == "head extract") },
            { "extract_body", (IngredientObject)itemsList.Find(x => x.name == "body extract") },
            { "extract_mind", (IngredientObject)itemsList.Find(x => x.name == "mind extract")  },
            { "extract_limbs", (IngredientObject)itemsList.Find(x => x.name == "limbs extract")  },
            { "extract_element", (IngredientObject)itemsList.Find(x => x.name == "element extract") } */
        };
        //        Debug.Log(itemsList.Find(x => x.name == "head extract"));
        ingredients = new Dictionary<string, IngredientObject> {
            { "extract_head", (IngredientObject)ingredientsList.Find(x => x.name == "head extract") },
            { "extract_body", (IngredientObject)ingredientsList.Find(x => x.name == "body extract") },
            { "extract_mind", (IngredientObject)ingredientsList.Find(x => x.name == "mind extract")  },
            { "extract_limbs", (IngredientObject)ingredientsList.Find(x => x.name == "limbs extract")  },
            { "extract_element", (IngredientObject)ingredientsList.Find(x => x.name == "element extract") }
        };
    }


    public void OnBeforeSerialize() {
        // throw new System.NotImplementedException();
    }

    public void OnAfterDeserialize() {
        remakePartDicts();
        loadItemsToDict();
        //loadItems();
    }

    [InspectorButton("loadColors")] public bool ReloadColors;

    public void loadColors() {
        leafColors = new Color[] { Color.olive, Color.darkOliveGreen, Color.greenYellow, Color.green, Color.forestGreen, Color.limeGreen, Color.seaGreen, Color.darkGreen, Color.oliveDrab };
        flowerColors = new Color[] { Color.orange, Color.tomato, Color.hotPink, Color.magenta, Color.red, Color.purple, Color.cornflowerBlue, Color.turquoise, Color.yellow, Color.gold };
        barkColors = new Color[] { Color.saddleBrown, Color.sienna, Color.burlywood, Color.darkGoldenRod, Color.peru, Color.tan, Color.brown };
        fruitColors = new Color[] { Color.blue, Color.crimson, Color.darkViolet, Color.indigo, Color.lightSalmon, Color.gold, Color.firebrick, Color.orange, Color.mediumSlateBlue };
        mushroomColors = new Color[] { Color.chocolate, Color.coral, Color.brown, Color.darkRed, Color.gold, Color.goldenRod, Color.indianRed, Color.mediumSlateBlue, Color.paleTurquoise, Color.rebeccaPurple, Color.saddleBrown, Color.seaGreen, Color.navyBlue };
        /* partColors.Add("leaf", leaf);
        partColors.Add("flower", flower);
        partColors.Add("bark", bark);
        partColors.Add("fruit", fruit);
        partColors.Add("mushroom", mushroom); */
        elementColors = new Color[] { Color.lightPink, Color.darkRed, Color.springGreen, Color.darkGreen, Color.lightSkyBlue, Color.steelBlue, Color.yellow, Color.goldenRod };
    }

    public void loadModels() {

        var flowers = Resources.LoadAll("models/flowers", typeof(Mesh));
        Mesh[] flower = new Mesh[flowers.Length];
        for (int i = 0; i < flowers.Length; i++) {
            flower[i] = (Mesh)flowers[i];
        }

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
    }
}
