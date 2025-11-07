using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using TreeTutorial;
using UnityEngine.Splines;

public class SimplifiedTreeGenerator : MonoBehaviour {
    private string tree;
    [SerializeField] private string axiom = "FB";
    [SerializeField] private int iterations = 4;
    [SerializeField] private float length = 1;
    [SerializeField] private float angleMin = 15;
    [SerializeField] private float angleMax = 25;
    [SerializeField] private float angleYMin = 90;
    [SerializeField] private float angleYMax = 110;
    [SerializeField] private Material treeMaterial;
    private List<List<Vector3>> LineList = new List<List<Vector3>>();
    Stack<TransformHelper> stack = new Stack<TransformHelper>();
    Stack<int> splineIndexes = new Stack<int>();
    private TransformHelper helper;
    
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
        TangentMode orientation = TangentMode.Continuous;
        GameObject treeObject = new GameObject("Tree");

        var meshFilter = treeObject.AddComponent<MeshFilter>();
        meshFilter.mesh = new Mesh();

        var meshRenderer = treeObject.AddComponent<MeshRenderer>();
        meshRenderer.material = treeMaterial;
        var container = treeObject.AddComponent<SplineContainer>();
        /* container.RemoveSplineAt(0); */

        /* var extrude = treeObject.AddComponent<SplineExtrude>();
        extrude.Container = container; */
        int distanceAlong = 1;


        var currentSpline = container[0];
        SplineData<float> radiusData2 = new SplineData<float>();
        radiusData2.Add(1, (iterations + 1) / (float)(distanceAlong + 1) / 10f);
        radiusData2.Add(0, (iterations + 1) / (float)(distanceAlong) / 10f);
        currentSpline.SetFloatData("radius", radiusData2);
        var splineIndex = container.Splines.FindIndex(currentSpline);
        currentSpline.Add(new BezierKnot(transform.position), orientation);
        


        foreach (char j in tree) {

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
    }

}
