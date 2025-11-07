using UnityEngine;
using System.Collections.Generic;
using UnityEngine.UIElements;
using static coneMaker;

public class Herb : PlantSpecies {
    public PlantPart leaf;

    public float leafSize = 1f;
    public float stemLength = 1f;
    public int leafAmount = 3;


    float angleDown = 20;
    float stemThickness = 0.05f;
    // float leafAngle = 10;

    public Herb() {
        
    }
    public Herb(SpeciesLoader template) {
        base.loadFromTemplate(template);
        leafSize = template.parameterA;
        stemLength = template.parameterB;
        leafAmount = (int)template.parameterC;
    }

    /* public override IngredientObject getItem() {
        return leaf.getItem();
    } */
    public override PlantPart getLeaf() {
        return leaf;
    }
    public override PlantPart getResourcePart() {
        return leaf;
    }
    public override void addParts(Dictionary<string, PlantPart> parts) {
        leaf = parts["leaf"];
        resourcePart = parts["leaf"];
        base.addParts(parts);
    }
    public override void setParameters() {
        type = "herb";
        speciesName = makeName();
        resource = getItem(leaf);

        leafSize = Random.Range(0.75f, 1.5f);
        stemLength = Random.Range(0.5f, 1f);
        leafAmount = Random.Range(5, 8);
    }

    public override GameObject getInstance() {
        return base.getInstance();
        /* GameObject newObject = Resources.Load<GameObject>("plantPrefab");
        newObject.name = "herb";
        Plant p = newObject.GetComponent<Plant>();

        Mesh leafMesh = new Mesh();
        Mesh stemMesh = makeMesh(out leafMesh);
        newObject.GetComponent<MeshFilter>().mesh = stemMesh;

        newObject.transform.GetChild(0).GetComponent<MeshFilter>().mesh = leafMesh;

        setColliders(newObject);

        if (leaf == null) {
            Debug.LogError("no flower");
        }
        return newObject; */
    }



    public override Mesh makeMesh(out Mesh leafMesh) {
        GameObject cursor = new GameObject("herb cursor");
        Transform t = cursor.transform;

        List<CombineInstance> instances = new List<CombineInstance>();
        List<CombineInstance> leafInstances = new List<CombineInstance>();
        for (int i = 0; i < leafAmount; i++) {
            t.position = new Vector3(0, 0, 0);
            t.eulerAngles = Vector3.up;
            t.Rotate(Vector3.up, i * 360f / leafAmount);
            t.Rotate(Vector3.right, angleDown+Random.Range(-5f, 5f));
            instances.Add(newInstance(createCone(3, stemThickness, stemThickness / 4f, stemLength, t), t));
            t.Translate(new Vector3(0, stemLength, 0));
            t.Rotate(Vector3.right, Random.Range(-5f, 5f));
            leafInstances.Add(newInstance(leaf.model, t));
        }


        leafMesh = new Mesh();
        leafMesh.CombineMeshes(leafInstances.ToArray(), true, true);
        leafMesh.uv = setMeshColor(leafMesh, leaf.colorPos);
        Mesh stemMesh = new Mesh();
        stemMesh.CombineMeshes(instances.ToArray(), true, true);
        stemMesh.uv = setMeshColor(stemMesh, leaf.colorPos);
//        Debug.Log(leaf.colorPos);
        Object.DestroyImmediate(cursor);
        return stemMesh;
    }
}
