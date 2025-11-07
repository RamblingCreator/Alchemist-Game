using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using TreeTutorial;
using static Unity.Mathematics.math;
/* using System; */

public class PathMaker : MonoBehaviour {


    [SerializeField] int nextBranch = 10;
    public int branchFrequency;
    public int length = 30;
    public int distanceAlong = 0;

    public float pathWidth = 0.1f;
    public float segmentLength = 0.4f;

    public GameObject worldPlane;

    int centerBranches = 0;


    public List<Vector3> vertices = new List<Vector3>();
    public List<int[]> triangles = new List<int[]>();
    public Stack<TransformHelper> branches = new Stack<TransformHelper>();

    public List<TransformHelper> pathPoints = new List<TransformHelper>();

    public GameObject pathObject;


    [InspectorButton("makePath2")] public bool RemakePath;
    void makePath2() {
        transform.position = new Vector3(0, 0, 0);
        transform.eulerAngles = new Vector3(0, 0, 0);
        vertices = new List<Vector3>();
        triangles = new List<int[]>();
        branches = new Stack<TransformHelper>();
        pathPoints = new List<TransformHelper>();
        pathObject.GetComponent<MeshFilter>().mesh = new Mesh();
        nextBranch = branchFrequency;

        branches.Push(new TransformHelper(transform.position, transform.rotation, 0));
        int timeout = 0;
        while (branches.Count > 0) {
            TransformHelper helper = branches.Pop();
            transform.position = helper.position;
            transform.rotation = helper.rotation;
            distanceAlong = helper.distance;
            //            Debug.Log("growing new branch at " + timeout);
            //pathPoints.Add(new TransformHelper(transform.position, transform.rotation));

            pathPoints.Add(new TransformHelper(transform.position, transform.rotation, true));

            while (distanceAlong <= length) {
                /* if (checkCollision()) {
                    pathPoints.Add(new TransformHelper(transform.position, transform.rotation));
                    transform.position = new Vector3(0, 0, 0);
                    transform.eulerAngles = new Vector3(0, centerBranches * 90, 0);
                    branches.Push(new TransformHelper(transform.position, transform.rotation, distanceAlong));
                    centerBranches++;
                    break;
                } else */
                if (checkOutOfBounds()) {
                    transform.position = new Vector3(0, 0, 0);
                    transform.eulerAngles = new Vector3(0, centerBranches * 90, 0);
                    branches.Push(new TransformHelper(transform.position, transform.rotation, distanceAlong));
                    centerBranches++;
                    break;
                }
                transform.Translate(Vector3.forward * segmentLength);
                transform.Rotate(Vector3.up, Random.Range(-15, 15));
                distanceAlong++;
                pathPoints.Add(new TransformHelper(transform.position, transform.rotation));

                if (distanceAlong >= nextBranch) {

                    /* Vector3 rot = transform.eulerAngles;
                    rot.z += 90; */
                    int angle = Random.Range(70, 110) * (1 + (-2 * Random.Range(0, 2)));
                    transform.Rotate(Vector3.up, angle);
                    branches.Push(new TransformHelper(transform.position, transform.rotation, distanceAlong));
                    transform.Rotate(Vector3.up, -angle);
                    nextBranch += branchFrequency;
                    Debug.Log("adding branch point at " + timeout);
                }

                timeout++;
                if (timeout > 1000) {
                    Debug.Log("timeout");
                    break;
                }

            }
        }
        Debug.Log("making mesh");
        pointsToMesh();
    }
    public bool checkCollision() {
        bool isClose = false;
        foreach (TransformHelper node in pathPoints) {
            float distance = Vector3.Distance(node.position, transform.position);
            isClose = (distance < (pathWidth / 2f) - 0.01);
        }
        return isClose;
    }
    public bool checkOutOfBounds() {
        Mesh plane = worldPlane.GetComponent<MeshFilter>().sharedMesh;
        //Vector3 bounds = plane.bounds.extents * worldPlane.transform.localScale;
        Vector2 bounds = new Vector2(plane.bounds.extents.x * worldPlane.transform.localScale.x, plane.bounds.extents.z * worldPlane.transform.localScale.z);
        Vector3 pos = worldPlane.transform.position;
        if (Mathf.Abs(transform.position.x) > pos.x + bounds.x) {
            return true;
        } else if (Mathf.Abs(transform.position.z) > pos.z + bounds.y) {
            return true;
        }
        return false;
    }


    [InspectorButton("pointsToMesh")] public bool makeMesh;
    public void pointsToMesh() {
        vertices = new List<Vector3>();
        triangles = new List<int[]>();
        TransformHelper original = new TransformHelper(transform.position, transform.rotation);
        for (int i = 0; i < pathPoints.Count; i++) {
            TransformHelper cur = pathPoints[i];
            transform.position = cur.position;
            transform.rotation = cur.rotation;


            transform.Translate(Vector3.right * pathWidth / 2f);
            vertices.Add(transform.position);

            transform.Translate(Vector3.right * -pathWidth);

            vertices.Add(transform.position);
            transform.Translate(Vector3.right * pathWidth / 2f);

            int l = vertices.Count;
            //        Debug.Log("verts #: " + vertices.Count);
            /* if (pathPoints[i-1].isStart) */
            if (vertices.Count < 4) {
                continue;
            }
            if (pathPoints[i].isStart) {
                continue;
            }

            triangles.Add(new int[] { l - 4, l - 3, l - 2 });
            triangles.Add(new int[] { l - 3, l - 1, l - 2 });

        }
        original.transferData(transform);
        pathObject.GetComponent<MeshFilter>().mesh = updateMesh();
    }



    public Mesh updateMesh() {
        if (vertices.Count < 4) {
            Debug.Log("not enough verts in path");
            return new Mesh();
        }
        Mesh m = new Mesh();
        m.vertices = vertices.ToArray();

        List<int> tris = new List<int>();
        foreach (int[] tri in triangles) {
            tris.AddRange(tri);
        }

        m.triangles = tris.ToArray();
        m.RecalculateNormals();
        /* if (pathObject == null || pathObject.GetComponent<MeshFilter>() == null) {
            gameObject.GetComponent<MeshFilter>().mesh = m;
        } else {
            pathObject.GetComponent<MeshFilter>().mesh = m;
        } */
        return m;
    }

    void OnDrawGizmos() {
        Color[] colors = new Color[] { Color.red, Color.orange, Color.yellow, Color.green, Color.blue, Color.purple };
        int i = 0;
        /* foreach (Vector3 vert in vertices) {
            Gizmos.color = colors[i % colors.Length];
            Gizmos.DrawSphere(vert, 0.01f);
            Debug.Log(vert);
            i++;
        } */
        foreach (TransformHelper pos in pathPoints) {
            Gizmos.color = colors[i % colors.Length];
            Gizmos.DrawSphere(pos.position, 0.01f);
            i++;
            if (pos.isStart) {
                Gizmos.DrawSphere(pos.position, 0.1f);
            }
        }
    }

    public class PathNode {
        public Vector3 position;
        public Quaternion rotation;
        public int distanceFromBranch;
        public bool isStart;
        public PathNode(Vector3 p, Quaternion r, int d) {
            position = p;
            rotation = r;
            distanceFromBranch = d;
        }
        public PathNode(Vector3 p, Quaternion r, bool start = false) {
            position = p;
            rotation = r;
            isStart = start;
        }

}

    /* [InspectorButton("stepThroughPath")] public bool RemakePathSteps;
    private IEnumerator stepThroughPath() {

        branches = new Stack<TransformHelper>();
        vertices = new List<Vector3>();
        triangles = new List<int[]>();

        branches.Push(new TransformHelper(transform.position, transform.rotation, 0));

        while (branches.Count > 0) {
            TransformHelper helper = branches.Pop();
            transform.position = helper.position;
            transform.rotation = helper.rotation;
            distanceAlong = helper.distance;
            while (distanceAlong <= length) {
                transform.Translate(Vector3.forward * segmentLength);
                addSegment();
                if (distanceAlong >= nextBranch) {

                    Vector3 rot = transform.eulerAngles;
                    rot.z += 90;
                    branches.Push(new TransformHelper(transform.position, rot, distanceAlong));
                    nextBranch += branchFrequency;
                }
                while (!nextStep) {
                    yield return new WaitForSeconds(2.0f);
                }
                nextStep = false;
            }
        }
        updateMesh();
    } */


    /* void makePath() {
        transform.position = new Vector3(0, 0, 0);
        transform.eulerAngles = new Vector3(0, 0, 0);
        vertices = new List<Vector3>();
        triangles = new List<int[]>();
        branches = new Stack<TransformHelper>();
        pathPoints = new List<TransformHelper>();
        pathObject.GetComponent<MeshFilter>().mesh = new Mesh();
        nextBranch = branchFrequency;

        branches.Push(new TransformHelper(transform.position, transform.rotation, 0));
        pathPoints.Add(new TransformHelper(transform.position, transform.rotation));

        bool pathDone = false;
        int timeout = 0;
        while (!pathDone) {
            pathDone = Advance();
            timeout++;
            if (timeout > 1000) {
                Debug.Log("timeout");
                break;
            }
        }
        pointsToMesh();
    } */

    /* 
    [InspectorButton("resetPath")] public bool ResetPath;
    void resetPath() {
        pathObject.GetComponent<MeshFilter>().mesh = new Mesh();
        branches = new Stack<TransformHelper>();
        transform.position = new Vector3(0, 0, 0);
        transform.eulerAngles = new Vector3(0, 0, 0);
        vertices = new List<Vector3>();
        triangles = new List<int[]>();
    }


    [InspectorButton("Advance")] public bool advance;
    bool Advance() {
        if (distanceAlong > length) {
            if (branches.Count <= 0) {
                Debug.Log("path is complete");
                return true;
            }
            TransformHelper helper = branches.Pop();
            transform.position = helper.position;
            transform.rotation = helper.rotation;
            distanceAlong = helper.distance;
            Debug.Log("growing new branch");
        }
        transform.Translate(Vector3.forward * segmentLength);

        distanceAlong++;
        //addSegment();
        if (distanceAlong >= nextBranch) {
            pathPoints.Add(new TransformHelper(transform.position, transform.rotation, true));
            Vector3 rot = transform.eulerAngles;
            rot.z += 90;
            branches.Push(new TransformHelper(transform.position, rot, distanceAlong));
            Debug.Log("adding branch point");
            nextBranch += branchFrequency;
        } else {
            pathPoints.Add(new TransformHelper(transform.position, transform.rotation));
        }
        //updateMesh();
        return false;
    }
 */
    /* public void addSegment() {
            transform.Translate(Vector3.right * pathWidth / 2f);
            vertices.Add(transform.position);

            transform.Translate(Vector3.right * -pathWidth);

            vertices.Add(transform.position);
            transform.Translate(Vector3.right * pathWidth / 2f);

            int l = vertices.Count;
            //        Debug.Log("verts #: " + vertices.Count);
            if (vertices.Count < 4) { return; }
            triangles.Add(new int[] { l - 4, l - 3, l - 2 });
            triangles.Add(new int[] { l - 3, l - 1, l - 2 });

        } */

}
