using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using TreeTutorial;
using UnityEngine.Splines;

public class TreeGenerator : MonoBehaviour {
    public string tree;
    [SerializeField] private string axiom = "FB";
    [SerializeField] private int iterations = 4;
    [SerializeField] private float length = 1;
    [SerializeField] private float angleMin = 15;
    [SerializeField] private float angleMax = 25;
    [SerializeField] private float angleYMin = 90;
    [SerializeField] private float angleYMax = 110;
    [SerializeField] private Material treeMaterial;
    //private List<List<Vector3>> LineList = new List<List<Vector3>>();
    Stack<TransformHelper> stack = new Stack<TransformHelper>();
    Stack<int> splineIndexes = new Stack<int>();
    private TransformHelper helper;

    public GameObject treeObject;

    Mesh branch;

    void Start() {
        tree = axiom;
        /* Debug.Log("Initial tree: " + tree); */
        expandTreeString();
        createMesh();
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
                    if (Random.Range(0f, 100f) < 50f) {
                        newChars = "F";
                    } else {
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

                    //newChars = "[lFB][rFB]";
                }
                newTree += newChars;

            }
            tree = newTree;

            /* Debug.Log("Tree at iteration " + i + ": " + tree); */

        }
    }

    void createMesh() {
        /* Vector3 initialPosition; */
        transform.position = new Vector3(0, 0, 0);
        transform.eulerAngles = new Vector3(0, 0, 0);
        
        TangentMode orientation = TangentMode.Continuous;
        GameObject treeObject = new GameObject("Tree");

        var meshFilter = treeObject.AddComponent<MeshFilter>();
        meshFilter.mesh = new Mesh();

        var meshRenderer = treeObject.AddComponent<MeshRenderer>();
        meshRenderer.material = treeMaterial;
        var container = treeObject.AddComponent<SplineContainer>();
        for (int i = 0; i < container.Splines.Count; i++) {
            container.RemoveSplineAt(i);

        }

        /* var extrude = treeObject.AddComponent<SplineExtrude>();
        extrude.Container = container; */
        int distanceAlong = 1;


        var currentSpline = container.AddSpline();
        SplineData<float> radiusData2 = new SplineData<float>();
        radiusData2.Add(1, (iterations + 1) / (float)(distanceAlong + 1) / 10f);
        radiusData2.Add(0, (iterations + 1) / (float)(distanceAlong) / 10f);
        currentSpline.SetFloatData("radius", radiusData2);
        var splineIndex = container.Splines.FindIndex(currentSpline);
        currentSpline.Add(new BezierKnot(transform.position), orientation);

        //transform.Rotate(new Vector3(16.46f, 107.72f, 4.87f));
        transform.Rotate(new Vector3(0, 90f, 0));

        foreach (char j in tree) {
            //Debug.Log(transform.rotation.eulerAngles);
            switch (j) {
                case 'F':
                    //initialPosition = transform.position;
                    transform.Translate(Vector3.up * length);

                    /*  */
                    if (currentSpline.Count > 1) {
                        currentSpline[currentSpline.Count - 1] = new BezierKnot(transform.position);
                    } else {
                        currentSpline.Add(new BezierKnot(transform.position), orientation);
                    }

                    /* LineList.Add(new List<Vector3>(){initialPosition, transform.position}); */
                    //initialPosition = transform.position;

                    break;
                case 'B':
                    // do nothing
                    //currentSpline.Add(new BezierKnot(transform.position), orientation);
                    break;
                case '[': // creating new spline branch
                    distanceAlong++;
                    stack.Push(new TransformHelper(transform.position, transform.rotation, distanceAlong));
                    splineIndexes.Push(splineIndex);
                    int splineCount = currentSpline.Count;
                    int prevSplineIndex = splineIndex;

                    currentSpline = container.AddSpline();
                    //float radius = (iterations + 1) / (float)distanceAlong/10f;
                    /* Debug.Log("radius: " + radius); */
                    SplineData<float> radiusData = new SplineData<float>();
                    radiusData.Add(1, (iterations + 1) / (float)(distanceAlong + 1) / 10f);
                    radiusData.Add(0, (iterations + 1) / (float)(distanceAlong) / 10f);
                    currentSpline.SetFloatData("radius", radiusData);
                    splineIndex = container.Splines.FindIndex(currentSpline);
                    currentSpline.Add(new BezierKnot(transform.position), orientation);
                    container.LinkKnots(new SplineKnotIndex(prevSplineIndex, splineCount - 1), new SplineKnotIndex(splineIndex, 0));
                    break;
                case ']':
                    //currentSpline.Add(new BezierKnot(transform.position), orientation);
                    TransformHelper helper = stack.Pop();
                    transform.position = helper.position;
                    transform.rotation = helper.rotation;
                    distanceAlong = helper.distance;
                    splineIndex = splineIndexes.Pop();
                    currentSpline = container.Splines[splineIndex];
                    break;
                case 'l':
                    transform.Rotate(Vector3.back, Random.Range(angleMin, angleMax));
                    transform.Rotate(Vector3.up, Random.Range(angleYMin, angleYMax));
                    break;
                case 'r':
                    transform.Rotate(Vector3.forward, Random.Range(angleMin, angleMax));
                    transform.Rotate(Vector3.up, Random.Range(angleYMin, angleYMax));
                    break;
            }
        }
        /* Debug.Log("printing linelist:");
        foreach (List<Vector3> line in LineList) {
            Debug.Log(line[0]+ ", " + line[1]);
        } */
        var extrude = treeObject.AddComponent<radiusControl>();
        extrude.m_Container = container;
        extrude.Rebuild();
        /* var extrude = instance.GetComponent<radiusControl>();
        
        return instance; */
        /* var extrude = treeObject.AddComponent<SplineExtrude>();
        extrude.Container = container; */
        //Debug.Log(tree);
    }

    /* public void addLeaves() {
        SplineContainer m_Container = instance.GetComponent<SplineContainer>();
        float thickness = 0.2f;
        Branch b = new Branch() {
            length = length,
            leaf = leafModel,
            leafPairs = 4,
            thickness = thickness / 2,
            endThickness = thickness / 4
        };
        Mesh branch = b.GetMesh();
        IReadOnlyList<Spline> splines = m_Container.Splines;



        List<CombineInstance> instances = new List<CombineInstance>();
        //foreach (Spline s in splines) {
        GameObject cursor = new GameObject("tree 2 cursor");
        Transform t = cursor.transform;

        for (int i = 0; i < splines.Count; i++) {
            Spline s = splines[i];
            SplineData<int> dataObject;
            if (!s.TryGetIntData("iteration", out dataObject)) {
                Debug.Log("no iteraion data");
                return;
            }
            Debug.Log("iteraion: " + dataObject[0].Value);
            int branchesToMake = 0;
            if (dataObject[0].Value == 0) {
                branchesToMake = branchesPer;
            }/*  else if (dataObject[0].Value == 1) {
                branchesToMake = branchesPer/2;
            } else if (dataObject[0].Value == 2) {
                branchesToMake = branchesPer/3;
            } */


            /* t.localScale = new Vector3(0.1f, 0.1f, 0.1f);
            t.position =  Vector3.Lerp(s[0].Position, s[s.Count - 1].Position, 0.5f);
            t.eulerAngles = SplineUtility.EvaluateTangent(s, factor);
            CombineInstance newInstance = new CombineInstance() {
                mesh = tester,
                transform = t.localToWorldMatrix
            };
            instances.Add(newInstance); 
            t.position = s[0].Position;
            for (int j = 0; j < branchesToMake; j++) {
                //Vector3 up = new Vector3(Random.Range(-1f, 1f), Random.Range(-1f, 1f), Random.Range(-1f, 1f));
                t.LookAt(s[s.Count - 1].Position);
                rotateTo(t, j * 137.5f);
                float factor = j / (float)branchesToMake;
                //                Debug.Log(SplineUtility.EvaluateUpVector(s, factor));
                /* Debug.Log(factor); 
                t.position = Vector3.Lerp(s[0].Position, s[s.Count - 1].Position, factor);
                /* t.eulerAngles = SplineUtility.EvaluateTangent(s, 0); 
                CombineInstance newInstance = new CombineInstance() {
                    mesh = branch,
                    transform = t.localToWorldMatrix
                };
                instances.Add(newInstance);
            }
        }

        if (skeleton == null) {
            skeleton = instance.GetComponent<MeshFilter>().sharedMesh;
        }
        instances.Add(new CombineInstance() {
            mesh = skeleton,
            transform = instance.transform.localToWorldMatrix
        });
        Mesh newMesh = new Mesh { name = "leaves added" };
        newMesh.CombineMeshes(instances.ToArray(), true, true);
        DestroyImmediate(cursor);
        instance.GetComponent<MeshFilter>().mesh = newMesh;

    } */

    [InspectorButton("Reset")] public bool RemakeTree;
    void Reset() {
        tree = axiom;
        expandTreeString();
        /* instance =  */
        createMesh();
    }
}

public static class TreeGeneratorExtension {
    public static int FindIndex(this IReadOnlyList<Spline> splines, Spline spline) {
        for (int i = 0; i < splines.Count; i++) {
            if (splines[i] == spline) {
                return i;
            }
        }
        return -1;
    }
}
