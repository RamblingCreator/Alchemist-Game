using UnityEngine;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine.Rendering.Universal;

public class BushMaker : MonoBehaviour {
    public float radius;
    public float height;
    public float density;
    [Range(1, 50)] public int branchAmount;
    public float fruitDensity;
    public float fruitAmount;
    public float leafRatio;

    public float angleDown;
    float angle = 137.5f;

    public Mesh leaf;
    public Mesh fruit;

    public bool hasFruit;

    void Start() {
        gameObject.GetComponent<MeshFilter>().mesh = makeBush();
    }

    void OnEnable() {
        gameObject.GetComponent<MeshFilter>().mesh = makeBush();

    }

    public Mesh makeBush() {
        Vector3 initialPosition = transform.position;
        Quaternion initialRotation = transform.rotation;
        fruitDensity = height / fruitAmount;
        density = height / branchAmount;
        Mesh bush = new Mesh();
        Vector3 center = transform.position;
        float nextFruit = fruitDensity;
        List<CombineInstance> instances = new List<CombineInstance>();

        Mesh branch = branchMaker.makeBranch(radius - leafRatio, leaf, 4, leafRatio);
        Branch b = new Branch {
            length = radius - leafRatio,
            leaf = leaf,
            leafPairs = 4,
            extendLength = leafRatio,
        };
        //return branch;
        for (float i = 0; i < height; i += density) {
            transform.position = center;
            transform.Translate(0, i, 0);
            if (i >= nextFruit) {

            }
            //transform.Rotate(0, 0, -angleDown);

            transform.Rotate(0, angle /* + Random.Range(-20, 20) */, 0);
            //transform.Translate(Vector3.forward * Random.Range(-0.1f, 0.1f));
            transform.Rotate(Vector3.right, angleDown);
            instances.Add(branchMaker.newInstance(branch, transform));
            transform.Rotate(Vector3.right, -angleDown);

        }
        bush.CombineMeshes(instances.ToArray(), true, true);
        Debug.Log(instances.Count);
        //gameObject.GetComponent<MeshFilter>().mesh = bush;
        transform.position = initialPosition;
        transform.rotation = initialRotation;
        return bush;

    }
    float rebuildFrequency = 1f;
    float nextRebuild = 0;
    void Update() {
        if (Time.time >= nextRebuild) {
            gameObject.GetComponent<MeshFilter>().mesh = makeBush();
            nextRebuild = Time.time + rebuildFrequency;
        }
    }
    
    [InspectorButton("Reset")] public bool Rebuild;
    internal void Reset() {
        gameObject.GetComponent<MeshFilter>().mesh = makeBush();
    }
}
