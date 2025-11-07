using UnityEngine;
using System.Collections.Generic;
using UnityEngine.UIElements;
using UnityEngine.Splines;
using TreeTutorial;
using static coneMaker;

public class BigTree : PlantSpecies {
    public PlantPart flower;
    public PlantPart leaf;
    public PlantPart bark;
    public PlantPart fruit;

    public int branchAmount = 1;
    public float leafSize = 1f;

    //float leafAngle = 10;
    //float radius = 1f;
    //float bigBranchAngle = 70;

    public float height = 1f;
    public float trunkThickness = 0.1f;
    public int iterations = 4;

    public BigTree() {
        
    }
    public BigTree(SpeciesLoader template) {
        base.loadFromTemplate(template);

        height = template.parameterA;
        trunkThickness = template.parameterB;
        iterations = (int)template.parameterC;
    }

    /* public string toJson() {
        SpeciesLoader template = new SpeciesLoader(this);
        return JsonUtility.ToJson(template);
    } */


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
        fruit = parts["fruit"];

        resourcePart = parts["flower"];
        if (Random.Range(0, 1) == 0) {
            resourcePart = parts["fruit"];
        }
        leaf = parts["leaf"];
        bark = parts["bark"];
        base.addParts(parts);
    }
    public override void setParameters() {
        type = "tree";
        speciesName = makeName();
        resource = getItem(flower);

        //radius = Random.Range(6f, 10f);
        height = Random.Range(8f, 12f);
        trunkThickness = Random.Range(1f, 2f);
        //branchAmount = Random.Range(8, 16);

        iterations = Random.Range(3, 6);
        length = height / iterations;


    }

    public override GameObject getInstance() {
        return base.getInstance();

        /* GameObject newObject = Resources.Load<GameObject>("plantPrefab");
        newObject.name = "tree";
        Plant p = newObject.GetComponent<Plant>();

        Mesh GeneratedFruit;
        Mesh baseMesh = makeMesh(out GeneratedFruit);

        newObject.GetComponent<MeshFilter>().mesh = baseMesh;

        //GeneratedFruit.uv = setMeshColor(GeneratedFruit, fruit.colorPos);
        newObject.transform.GetChild(0).GetComponent<MeshFilter>().mesh = GeneratedFruit;

        setColliders(newObject);

        if (resourcePart == null) {
            Debug.LogError("no resource");
        }
        return newObject; */
    }

    public string tree;
    [SerializeField] private string axiom = "FB";
    [SerializeField][Range(0, 2)] private float length = 1;
    [SerializeField] private float angleMin = 15;
    [SerializeField] private float angleMax = 25;
    [SerializeField] private float angleYMin = 90;
    [SerializeField] private float angleYMax = 110;
    [SerializeField] private Material treeMaterial;
    Stack<TransformHelper> stack = new Stack<TransformHelper>();
    private TransformHelper helper;
    public int branchesPer = 20;


    void expandTreeString() {
        string newTree;
        for (int i = 0; i < iterations; i++) {
            newTree = "";
            foreach (char j in tree) {
                string newChars = j.ToString();
                if (j == 'F') {
                    newChars = "F";
                } else if (j == 'B') {
                    if (Random.Range(0f, 100f) < 30f) {
                        newChars = "[llFB][rFB]";
                    } else if (Random.Range(0f, 100f) < 60f) {
                        newChars = "[lFB][rrFB]";
                    } else {
                        newChars = "[lFB][rFB]";
                    }
                }
                newTree += newChars;
            }
            tree = newTree;
        }
    }

    public override Mesh makeMesh(out Mesh fruitMesh) {
        tree = axiom;
        expandTreeString();

        Branch b = new Branch() {
            length = length / 2,
            leaf = leaf.model,/* 
            leafScale = 0.5f, */
            leafPairs = 3,
            thickness = 0.2f / 2,
            endThickness = 0.2f / 4,
            stickResolution = 4,
            leafAngle = 90,
            woodColorPos = bark.colorPos,
            leafColorPos = leaf.colorPos,
        };
        Mesh branch = b.GetMesh();
        Debug.Log(leaf.colorPos);
        int distanceAlong = 1;
        distanceAlong = 0;
        GameObject cursor = new GameObject("BigTree cursor");
        Transform t = cursor.transform;
        List<CombineInstance> instances = new List<CombineInstance>();
        List<CombineInstance> fruitInstances = new List<CombineInstance>();

        t.position = new Vector3(0, 0, 0);
        t.eulerAngles = new Vector3(0, 0, 0);

        t.Rotate(new Vector3(0, 90f, 0));
        Vector3 currentStart = t.position;

        /* Mesh testFruitMesh = (Mesh)Resources.Load("fruitTest_001", typeof(Mesh));
        Debug.Log(testFruitMesh);
        fruitInstances.Add(newInstance(testFruitMesh, t)); */
        foreach (char j in tree) {
            switch (j) {
                case 'F':
                    //                    Debug.Log("distanceAlong: " + distanceAlong + ", iterations: " + iterations + ", depth: " + (iterations + 1 - distanceAlong));
                    currentStart = t.position;
                    t.Translate(Vector3.up * length);

                    distanceAlong++;
                    float startRadius = (iterations + 1) / (float)(distanceAlong + 1) / 10f;
                    float endRadius = (iterations + 1) / (float)(distanceAlong) / 10f;
                    Mesh thisLimb = createCone(8, startRadius, endRadius, new Vector3(0, 0, 0), new Vector3(0, -length, 0), t);
                    thisLimb.uv = setMeshColor(thisLimb, bark.colorPos);
                    checkAddLeaves(instances, iterations, distanceAlong, t, currentStart, branch);
                    instances.Add(newInstance(thisLimb, t));

                    if (iterations + 1 - distanceAlong == 0) {
                        //fruitInstances.Add(newInstance(resourcePart.model, t));
                        //fruitInstances.Add(newInstance(testFruitMesh, t));
                    }

                    //currentBranch++;
                    break;
                case 'B':// do nothing
                    break;
                case '[': // creating new spline branch
                    stack.Push(new TransformHelper(t.position, t.rotation, distanceAlong));
                    break;
                case ']':

                    TransformHelper helper = stack.Pop();
                    t.position = helper.position;
                    t.rotation = helper.rotation;
                    distanceAlong = helper.distance;
                    currentStart = t.position;
                    break;
                case 'l':
                    t.Rotate(Vector3.back, Random.Range(angleMin, angleMax));
                    t.Rotate(Vector3.up, Random.Range(angleYMin, angleYMax));
                    break;
                case 'r':
                    t.Rotate(Vector3.forward, Random.Range(angleMin, angleMax));
                    t.Rotate(Vector3.up, Random.Range(angleYMin, angleYMax));
                    break;
            }

        }
        Object.DestroyImmediate(cursor);

        Mesh newMesh = new Mesh { name = "tree mesh" };
        newMesh.indexFormat = UnityEngine.Rendering.IndexFormat.UInt32;
        newMesh.CombineMeshes(instances.ToArray(), true, true);
        fruitMesh = new Mesh { name = "tree fruit mesh" }; ;
        fruitMesh.CombineMeshes(fruitInstances.ToArray(), true, true);
        return newMesh;
    }


    public void checkAddLeaves(List<CombineInstance> instances, int iterations, int distanceAlong, Transform t, Vector3 branchStart, Mesh branch) {
        //        Debug.Log(t.position);
        Vector3 branchEnd = t.position;
        int depth = iterations + 1 - distanceAlong;
        //        Debug.Log("distanceAlong: " + distanceAlong + ", depth: " + depth);
        int branchesToMake = 0;

        Vector3 originalPos = t.position;
        Quaternion originalRot = t.rotation;


        if (depth == 0) {
            branchesToMake = branchesPer;
        } else if (depth == 1) {
            branchesToMake = branchesPer / 2;
        } else if (depth == 2) {
            branchesToMake = branchesPer / 3;
        }

        if (branchesToMake == 0) {
            return;
        }

        for (int j = 0; j < branchesToMake; j++) {
            t.LookAt(branchStart);
            coneMaker.rotateTo(t, j * 137.5f);
            float factor = j / (float)branchesToMake;
            t.position = Vector3.Lerp(branchEnd, branchStart, factor);
            instances.Add(newInstance(branch, t, false));
        }

        t.position = originalPos;
        t.rotation = originalRot;
    }


}
