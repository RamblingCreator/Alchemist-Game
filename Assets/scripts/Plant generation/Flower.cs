using UnityEngine;
using System.Collections.Generic;
using UnityEngine.UIElements;
using static coneMaker;

public class Flower : PlantSpecies {
    public PlantPart flower;
    public PlantPart leaf;

    public float leafSize = 1f;
    public float height = 1f;
    public int leafAmount = 30;

    float leafAngle = 10;
    public Flower() {
        
    }
    public Flower(SpeciesLoader template) {
        base.loadFromTemplate(template);
        leafSize = template.parameterA;
        height = template.parameterB;
        leafAmount = (int)template.parameterC;
    }

    /* public override IngredientObject getItem() {
        return flower.getItem();
    } */
    public override PlantPart getLeaf() {
        return leaf;
    }
    public override PlantPart getResourcePart() {
        return flower;
    }
    public override void addParts(Dictionary<string, PlantPart> parts) {
        flower = parts["flower"];
        resourcePart = parts["flower"];
        leaf = parts["leaf"];
        base.addParts(parts);
    }

    public override void setParameters() {
        type = "flower";
        speciesName = makeName();
        resource = getItem(flower);

        leafSize = Random.Range(0.75f, 1.5f);
        height = Random.Range(1f, 2f);
        leafAmount = Random.Range(3, 6);
    }

    public override GameObject getInstance() {
        return base.getInstance();
        /* GameObject newObject = Resources.Load<GameObject>("plantPrefab");
        Plant p = newObject.GetComponent<Plant>();
        newObject.name = "flower";  

        Mesh flowerMesh = new Mesh();
        Mesh baseMesh = makeMesh(out flowerMesh);
        newObject.GetComponent<MeshFilter>().mesh = baseMesh;

        newObject.transform.GetChild(0).GetComponent<MeshFilter>().mesh = flowerMesh; //Resources.Load<Mesh>("testFruit");
        setColliders(newObject);
        return newObject; */
    }

    public override Mesh makeMesh(out Mesh flowerMesh) {
        GameObject cursor = new GameObject("flower cursor");
        Transform t = cursor.transform;
        Vector3 endPos = t.position;
        endPos.y += height;
        Mesh final = new Mesh();
        List<CombineInstance> instances = new List<CombineInstance>();
        List<CombineInstance> flowerInstances = new List<CombineInstance>();

        float thickness = 0.05f;
        instances.Add(newInstance(createCone(8, thickness / 2f, thickness / 2f, t.position, endPos, t), t));

        for (int i = 0; i < leafAmount; i++) {
            t.eulerAngles = new Vector3(0, (i % 2) * 180, 0);
            t.position = new Vector3(0, (height/3)+(i * height*2/3 / leafAmount), 0);
            t.Rotate(Vector3.right, leafAngle);
            t.Translate(0, thickness / 2, 0);
            instances.Add(newInstance(leaf.model, t));
        }

        t.position = new Vector3(0, height, 0);
        t.eulerAngles = new Vector3(90+180, 0, 0);
        float flowerScale = Random.Range(1.25f, 1.75f);
        t.localScale = new Vector3(flowerScale, flowerScale, flowerScale);

        flowerInstances.Add(newInstance(resourcePart.model, t));
        flowerMesh = new Mesh();
        flowerMesh.CombineMeshes(flowerInstances.ToArray(), true, true);
        final.CombineMeshes(instances.ToArray(), true, true);
        setMeshColor(final, leaf.colorPos);
        Object.DestroyImmediate(cursor);
        return final;
    }
}
