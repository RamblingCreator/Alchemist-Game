using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using TreeTutorial;
using UnityEngine.Splines;
using Mono.Cecil.Cil;
using JetBrains.Annotations;
using static coneMaker;
/* using Unity.Mathematics; */
/* using System; */
/* using coneMaker; */


public class TreeGenerator2 : MonoBehaviour {
    public string tree;
    [SerializeField] private string axiom = "FB";
    [SerializeField] private int iterations = 4;
    [SerializeField][Range(0, 2)] private float length = 1;
    [SerializeField] private float angleMin = 15;
    [SerializeField] private float angleMax = 25;
    [SerializeField] private float angleYMin = 90;
    [SerializeField] private float angleYMax = 110;
    [SerializeField] private Material treeMaterial;
    [Range(0, 2)] public int randomLength;
    //private List<List<Vector3>> LineList = new List<List<Vector3>>();
    Stack<TransformHelper> stack = new Stack<TransformHelper>();
    Stack<int> splineIndexes = new Stack<int>();
    private TransformHelper helper;
    public GameObject instance;
    Mesh skeleton;
    public Mesh leafModel;
    public Mesh tester;
    public int branchesPer = 20;



    Mesh branch;


    void Start() {
        /* tree = axiom;
        expandTreeString();
        createMesh(); */
    }
    void Update() { }

    /*  void OnDrawGizmos() {
         Debug.Log("drawing gizmos");
         foreach (List<Vector3> line in LineList) {
             Gizmos.DrawLine(line[0], line[1]);
             Debug.Log(line[0]+ ", " + line[1]);
         }
     } */

    void expandTreeString() {
        string newTree;
        for (int i = 0; i < iterations; i++) {
            newTree = "";
            foreach (char j in tree) {
                string newChars = j.ToString();
                if (j == 'F') {
                    if (randomLength == 0) {
                        if (Random.Range(0f, 100f) < 50f) {
                            newChars = "F";
                        } else {
                            newChars = "FF";
                        }
                    } else if (randomLength == 1) {
                        newChars = "F";
                    } else if (randomLength == 2) {
                        newChars = "FF";
                    }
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


    public Mesh createFullMesh() {

        Branch b = new Branch() {
            length = length,
            leaf = leafModel,/* 
            leafScale = 0.5f, */
            leafPairs = 4,
            thickness = 0.2f / 2,
            endThickness = 0.2f / 4,
            stickResolution = 4
        };
        branch = b.GetMesh();
        int distanceAlong = 1;
        distanceAlong = 0;
        GameObject cursor = new GameObject("tree gen cursor");
        Transform t = cursor.transform;
        List<CombineInstance> instances = new List<CombineInstance>();

        t.position = new Vector3(0, 0, 0);
        t.eulerAngles = new Vector3(0, 0, 0);

        t.Rotate(new Vector3(0, 90f, 0));
        Vector3 currentStart = t.position;

        int totalBranches = tree.Length - tree.Replace("[", "").Length;
        int currentBranch = 0;

        foreach (char j in tree) {
            switch (j) {
                case 'F':
                    currentStart = t.position;
                    t.Translate(Vector3.up * length);

                    distanceAlong++;
                    float startRadius = (iterations + 1) / (float)(distanceAlong + 1) / 10f;
                    float endRadius = (iterations + 1) / (float)(distanceAlong) / 10f;
                    Mesh thisBranch = createCone(8, startRadius, endRadius, new Vector3(0, 0, 0), new Vector3(0, -length, 0), t);
                    thisBranch.uv = setMeshColor(thisBranch, new Vector2(currentBranch / (float)totalBranches, 0.99f));
                    checkAddLeaves(instances, iterations, distanceAlong, t, currentStart);
                    Vector3 endpos = t.position;
                    instances.Add(newInstance(thisBranch, t));
                    t.position = endpos;

                    currentBranch++;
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

        Mesh newMesh = new Mesh { name = "tree mesh" };
        newMesh.CombineMeshes(instances.ToArray(), true, true);
        DestroyImmediate(cursor);
        instance.GetComponent<MeshFilter>().mesh = newMesh;
        return newMesh;
    }


    public void checkAddLeaves(List<CombineInstance> instances, int iterations, int distanceAlong, Transform t, Vector3 branchStart) {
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
            rotateTo(t, j * 137.5f);
            float factor = j / (float)branchesToMake;
            t.position = Vector3.Lerp(branchEnd, branchStart, factor);
            instances.Add(newInstance(branch, t, false));
        }

        t.position = originalPos;
        t.rotation = originalRot;
    }

    public Vector3 rotateTo(Transform t, float angle) {
        Vector3 originalPos = t.position;
        t.Rotate(Vector3.forward, angle);
        t.Translate(Vector3.up * 0.4f);
        Vector3 sidePos = t.position;
        Instantiate(tester, sidePos, t.rotation);
        t.position = originalPos;
        t.LookAt(sidePos);
        return sidePos;
    }

    [InspectorButton("RemakeTree")] public bool redoTree;
    void RemakeTree() {
        tree = axiom;
        expandTreeString();
        createFullMesh();
    }

    [InspectorButton("Test")] public bool test;

    public GameObject target;
    void Test() {
        GameObject cursor = new GameObject("tree gen cursor");
        Transform t = cursor.transform;
        List<CombineInstance> instances = new List<CombineInstance>();
        t.position = new Vector3(0, 2, 1);
        Vector3 startPos = target.transform.position;
        Mesh thisBranch = createCone(8, 0.2f, 0.2f, t.position - startPos, new Vector3(0, 0, 0), t);
        //t.position = currentStart;

        Vector3 endpos = t.position;
        t.position = startPos;
        //instances.Add(newInstance(tester, t));
        instances.Add(newInstance(thisBranch, t));

        Mesh newMesh = new Mesh { name = "tree mesh" };
        newMesh.CombineMeshes(instances.ToArray(), true, true);
        DestroyImmediate(cursor);
        gameObject.GetComponent<MeshFilter>().mesh = newMesh;
    }


    void Test2() {
        List<Vector2> uvList = new List<Vector2>();
        tester.GetUVs(0, uvList);
        //        Debug.Log(uvList.Count);
        Vector3 a = new Vector3(0, 0, 1);
        Vector3 b = new Vector3(0, 0, 0);
        GameObject cursor = new GameObject("test cursor");
        Transform t = cursor.transform;
        createCone(4, 0.1f, 0.1f, a, b, t);
        //Debug.Log(Vector3.Lerp(a, b, 0.5f));

        List<CombineInstance> instances = new List<CombineInstance>();
        instances.Add(newInstance(createCone(4, 0.02f, 0.02f, a, b, t), t));

        t.position = Vector3.Lerp(a, b, 0.3f);
        t.LookAt(a);

        /* Mesh shroomA = copyMesh(tester);
        shroomA.uv = setMeshColor(shroomA, Color.red);
        instances.Add(newInstance(shroomA, t)); */


        for (int i = 0; i < 10; i++) {
            t.position = Vector3.Lerp(a, b, 0.1f * i);
            t.LookAt(a);
            Vector3 sidepos = rotateTo(t, i * 36);
            tester.uv = setMeshColor(tester, new Vector2(0.0384615384615f + (2 * i * 0.0384615384615f), 0.1f));
            instances.Add(newInstance(tester, t, 0.5f));
            t.position = sidepos;
            instances.Add(newInstance(tester, t, 0.1f));
        }



        //tester.uv = setMeshColor(tester, Color.green);
        /*  t.position = Vector3.Lerp(a, b, 0.6f);
         t.LookAt(a);
         rotateTo(t, 180);
         Mesh shroomB = copyMesh(tester);
         shroomB.uv = setMeshColor(shroomB, new Vector2(0.26f, 0.90f));
         instances.Add(newInstance(shroomB, t)); */


        Mesh newMesh = new Mesh();
        newMesh.CombineMeshes(instances.ToArray(), true, true);
        /* newMesh.uv = setMeshColor(newMesh, Color.blue); */
        //        Debug.Log(newMesh.uv.Length);
        gameObject.GetComponent<MeshFilter>().mesh = newMesh;
    }
}

