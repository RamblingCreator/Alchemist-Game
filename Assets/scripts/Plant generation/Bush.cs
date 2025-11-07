using UnityEngine;
using System.Collections.Generic;
using UnityEditor;
//using System;
using UnityEngine.UIElements;
using static coneMaker;

public class Bush : PlantSpecies {
    public PlantPart fruit;
    public PlantPart leaf;

    public float height = 1f;
    public int branchAmount = 30;
    public float radius = 1f;


    /* public override IngredientObject getItem() {
        return fruit.getItem();
    } */
    public Bush() {
        
    }
    public Bush(SpeciesLoader template) {
        base.loadFromTemplate(template);

        height = template.parameterA;
        branchAmount = (int)template.parameterB;
        radius = template.parameterC;
    }
    public override PlantPart getLeaf() {
        return leaf;
    }

    public override PlantPart getResourcePart() {
        return fruit;
    }


    public override void addParts(Dictionary<string, PlantPart> parts) {
        fruit = parts["fruit"];
        leaf = parts["leaf"];
        resourcePart = parts["fruit"];

        if (Random.Range(0, 1) == 0) {
            resourcePart = parts["flower"];
        }
        base.addParts(parts);
    }

    public override void setParameters() {
        type = "bush";
        speciesName = makeName();
        resource = getItem(resourcePart);
        radius = Random.Range(0.75f, 1.5f);
        height = Random.Range(1f, 2f);
    }


    public override GameObject getInstance() {
        return base.getInstance();
        /* GameObject newObject = Resources.Load<GameObject>("plantPrefab");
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
        return newObject; */
    }

    public override Mesh makeMesh(out Mesh resourceMesh) {
        float angleDown = 10;
        float angle = 137.5f;
        float fruitDensity;
        float fruitAmount = 6;
        float leafRatio = 0;
        float fruitScale = UnityEngine.Random.Range(1.25f, 1.75f);

        float currentHeight = height + UnityEngine.Random.Range(0, 0.5f);
        float currentRadius = radius + UnityEngine.Random.Range(0, 0.5f);

        float nextFruitAngle = 0;
        float fruitAngle = 263;


        GameObject cursor = new GameObject("cursor");
        Transform t = cursor.transform;

        fruitDensity = currentHeight / fruitAmount;
        float density = currentHeight / branchAmount;
        Mesh bush = new Mesh();
        Vector3 center = t.position;
        float nextFruit = fruitDensity * 2; //currentHeight/5;
        List<CombineInstance> instances = new List<CombineInstance>();
        List<CombineInstance> fruitInstances = new List<CombineInstance>();
        float currentLength = currentRadius - leafRatio + UnityEngine.Random.Range(-0.25f, 0.25f);

        Branch b = new Branch() {
            length = currentLength,
            leaf = leaf.model,/* 
            leafScale = 0.5f, */
            leafPairs = 4,
            thickness = 0.05f,
            endThickness = 0.05f,
            stickResolution = 6,
            extendLength = leafRatio,
            leafColorPos = leaf.colorPos
        };
        Mesh branch = b.GetMesh();

        int branches = 0;
        for (float i = 0; i < currentHeight; i += density) {

            t.eulerAngles = new Vector3(0, (angle * branches) % 360, 0);
            t.position = new Vector3(0, i, 0);
            //t.Rotate(0, angle /* + Random.Range(-20, 20) */, 0);

            //Debug.Log("rotation = "+t.rotation.eulerAngles+", pos = "+t.position);         
            t.Rotate(Vector3.right, angleDown);

            currentLength = currentRadius - leafRatio + UnityEngine.Random.Range(-0.25f, 0.25f);
            branch = branchMaker.makeBranch(currentLength, leaf.model, 4, leafRatio);
            instances.Add(branchMaker.newInstance(branch, t));
            t.localScale = Vector3.one;
            //t.Rotate(Vector3.right, -angleDown);

            //if (i >= nextFruit) {
            float fruitDistance = Mathf.Abs((nextFruitAngle % 360) - ((angle * branches) % 360));
            //Debug.Log("dist to next fruit: " + fruitDistance+", nextAngle: "+(nextFruitAngle%360)+", currentAngle: "+(angle * branches)%360);
            //Debug.Log("i = " + i + ", nextFruit = " + nextFruit);
            if (fruitDistance < 30 && i >= nextFruit) {
                //t.Rotate(Vector3.right, angleDown);
                t.Translate(Vector3.forward * (currentLength + leafRatio * 2));
                t.Rotate(Vector3.right, -angleDown);
                t.localScale = new Vector3(fruitScale, fruitScale, fruitScale);
                fruitInstances.Add(branchMaker.newInstance(resourcePart.model, t));
                //t.Translate(Vector3.back * (currentRadius + leafRatio) * 2 / 3);
                nextFruit += fruitDensity;
                nextFruitAngle += fruitAngle;

                /* t.position = center;
                t.Translate(0, i, 0); */
            }
            //transform.Rotate(0, 0, -angleDown);


            //transform.Translate(Vector3.forward * Random.Range(-0.1f, 0.1f));

            //float branchScale = UnityEngine.Random.Range(0.25f, 2f); //UnityEngine.Random.Range(0.75f, 1.25f);
            //t.localScale = new Vector3(1, 1, branchScale);
            //b.length = currentRadius + UnityEngine.Random.Range(-0.25f, 0.25f);

            branches++;
        }
        bush.CombineMeshes(instances.ToArray(), true, true);
        //Debug.Log(instances.Count);
        //gameObject.GetComponent<MeshFilter>().mesh = bush;
        /* transform.position = initialPosition;
        transform.rotation = initialRotation; */
        Object.DestroyImmediate(cursor);
        resourceMesh = new Mesh();
        resourceMesh.CombineMeshes(fruitInstances.ToArray(), true, true);
        return bush;


    }
}
