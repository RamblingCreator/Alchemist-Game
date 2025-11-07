using UnityEngine;
using System.Collections.Generic;
using UnityEngine.UIElements;
using static coneMaker;

public class Mushroom : PlantSpecies {
    public PlantPart mushroom;

    public float height = 1f;

    public Mushroom() {
        /* speciesName = makeName();
        resource = getItem(mushroom);
        setParameters(); */
    }

    public Mushroom(SpeciesLoader template) {
        base.loadFromTemplate(template);
        
        height = template.parameterA;
    }

    public override void loadFromTemplate(SpeciesLoader template) {
        base.loadFromTemplate(template);
        height = template.parameterA;
    }



    /* public override IngredientObject getItem() {
        return mushroom.getItem();
    } */
    public override PlantPart getResourcePart() {
        return mushroom;
    }

    public override void addParts(Dictionary<string, PlantPart> parts) {
        mushroom = parts["mushroom"];
        resourcePart = parts["mushroom"];
        base.addParts(parts);
    }

    public override void setParameters() {
        type = "mushroom";
        speciesName = makeName();
        resource = getItem(mushroom);
        //leafSize = leafSizeIn;
        height = Random.Range(2.9f, 4f);
        //leafAmount = Random.Range(3, 6);
    }

    public override GameObject getInstance() {
        return base.getInstance();
        /* GameObject newObject = Resources.Load<GameObject>("plantPrefab");
        newObject.name = "mushroom";
        Plant p = newObject.GetComponent<Plant>();

        Mesh mushMesh;
        newObject.GetComponent<MeshFilter>().mesh = makeMesh(out mushMesh);
        newObject.transform.GetChild(0).GetComponent<MeshFilter>().mesh = mushMesh;


        setColliders(newObject);
        return newObject; */
    }

    public override Mesh makeMesh(out Mesh mushMesh) {
        Mesh newMushroom = copyMesh(mushroom.model);
        scaleMesh(newMushroom, height);
        mushMesh = newMushroom;
        return new Mesh();
    }

}
