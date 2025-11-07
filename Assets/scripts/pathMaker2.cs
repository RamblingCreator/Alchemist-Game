using UnityEngine;
using UnityEditor;
using System.Collections;
using System.Collections.Generic;
using TreeTutorial;
using static Unity.Mathematics.math;

public class PathMaker2 : MonoBehaviour {


    public int length = 30;
    int distanceAlong = 0;

    public float pathWidth = 0.1f;
    public float segmentLength = 0.4f;

    public int branchPadding = 2;

    public GameObject worldPlane;

    public Vector3 startPos = new Vector3(-9, 0, -9);
    public float startAngle = 45;
    public List<Vector3> vertices = new List<Vector3>();
    public List<int[]> triangles = new List<int[]>();

    public List<PathNode> pathPoints = new List<PathNode>();
    public List<PathNode> branchOptions = new List<PathNode>();

    public GameObject pathObject;

    public int centerBranches = 3;
    int branchesMade = 0;


    [InspectorButton("makePath2")] public bool RemakePath;
    void makePath2() {
        //        Debug.Log(transform.position);
        /* transform.position = pathObject.transform.position;
        transform.rotation = pathObject.transform.rotation; */
        transform.localPosition = startPos;
        transform.eulerAngles = new Vector3(0, startAngle, 0);
        vertices = new List<Vector3>();
        triangles = new List<int[]>();
        pathPoints = new List<PathNode>();
        branchOptions = new List<PathNode>();
        pathObject.GetComponent<MeshFilter>().mesh = new Mesh();
        distanceAlong = 0;
        branchesMade = 0;

        collisionPairs = new List<Vector3[]>();


        int timeout = 1;
        int nodesSinceBranch = 0;
        //        Debug.Log(distanceAlong + " <=? " + length);

        pathPoints.Add(new PathNode(transform.position, transform.rotation, 0));

        while (distanceAlong <= length) {
            if (checkOutOfBounds(transform.position) || pathPoints[pathPoints.Count - 1].isColliding) {
                if (centerBranches > branchesMade) {
                    transform.position = startPos;
                    transform.eulerAngles = new Vector3(0, startAngle+(branchesMade * 360f / centerBranches), 0);
                    pathPoints.Add(new PathNode(transform.position, transform.rotation, timeout, true, 0));
                    timeout++;
                    nodesSinceBranch = 0;
                    branchesMade++;
                    Debug.Log("adding new center branch");
                } else if (branchOptions.Count <= 0) {
                    Debug.Log("branchOptions empty??");
                    //break;
                } else if (pathPoints.Count <= 0) {
                    Debug.Log("pathPoints empty??");
                    //break;
                } else {
                    PathNode newBranch = branchOptions[Random.Range(0, branchOptions.Count)];

                    //int centerNode = pathPoints.IndexOf(newBranch);
                    int centerNode = pathPoints.FindIndex(x => x.Equals(newBranch));
                    for (int i = -branchPadding; i <= branchPadding; i++) {

                        PathNode thisNode = pathPoints[Mathf.Clamp(centerNode + i, 0, pathPoints.Count - 1)];
                        //Debug.Log("removing"+thisNode+": "+branchOptions.Remove(thisNode));
                        //int index = branchOptions.IndexOf(thisNode);
                        int index = branchOptions.FindIndex(x => x.Equals(thisNode));
                        if (index != -1) {
                            branchOptions.RemoveAt(index);
                        }
                        //branchOptions.Remove(pathPoints[Mathf.Clamp(centerNode - i, 0, pathPoints.Count - 1)]);
                        //branchOptions.Remove(pathPoints[Mathf.Clamp(centerNode + i, 0, pathPoints.Count - 1)]);

                    }
                    /* Debug.Log("branching from " + newBranch.position + " at " + timeout); */

                    newBranch.copyData(transform);
                    int angle = Random.Range(70, 110) * (1 + (-2 * Random.Range(0, 2)));
                    transform.Rotate(Vector3.up, angle);
                    pathPoints.Add(new PathNode(transform.position, transform.rotation, timeout, true, newBranch.id));
                    timeout++;
                    nodesSinceBranch = 0;
                }
            }

            //Debug.Log(checkCollision());

            transform.Translate(Vector3.forward * segmentLength);
            transform.Rotate(Vector3.up, Random.Range(-15, 15));
            distanceAlong++;
            //Debug.Log( "?  " +Mathf.Sqrt(segmentLength*segmentLength*5f/4f)+ "  ?  " + segmentLength);
            PathNode newNode = new PathNode(transform.position, transform.rotation, timeout);
            pathPoints.Add(newNode);
            float threshold = Mathf.Sqrt((segmentLength * segmentLength / 4) + (pathWidth * pathWidth));
            threshold = pathWidth / 2f;
            newNode.isColliding = checkCollision(pathPoints.Count - 1, threshold);
            newNode.minDistance = minDistance(pathPoints.Count - 1);
            //newNode.isColliding = newNode.minDistance < segmentLength;
            //            Debug.Log(newNode.minDistance + "<?" + segmentLength + "=?" + newNode.isColliding);


            if (nodesSinceBranch >= branchPadding && !checkOutOfBounds(transform.position, 1) && !newNode.isColliding) {
                branchOptions.Add(new PathNode(transform.position, transform.rotation, timeout));
            }
            nodesSinceBranch++;

            if (newNode.isColliding) {
                for (int i = 0; i <= branchPadding; i++) {
                    PathNode thisNode = pathPoints[Mathf.Clamp(pathPoints.Count - 1 - i, 0, pathPoints.Count - 1)];
                    int index = branchOptions.FindIndex(x => x.Equals(thisNode));
                    if (index != -1) {
                        branchOptions.RemoveAt(index);
                    }
                }
            }

            //checkCollision(pathPoints.Count - 1, segmentLength/2)
            /* if (distanceAlong >= nextBranch) {
                int angle = Random.Range(70, 110) * (1 + (-2 * Random.Range(0, 2)));
                transform.Rotate(Vector3.up, angle);
                branches.Push(new TransformHelper(transform.position, transform.rotation, distanceAlong));
                transform.Rotate(Vector3.up, -angle);
                nextBranch += branchFrequency;
                Debug.Log("adding branch point at " + timeout);
            } */

            timeout++;
            if (timeout > 1000) {
                Debug.Log("timeout");
                break;
            }

        }
        /* Debug.Log("last point is " + (pathPoints.Count - 1));
        Debug.Log("last point collision: " + checkCollision(pathPoints.Count - 1, Mathf.Sqrt(segmentLength * segmentLength * 5f / 4f)));
        Debug.Log("last min distance: " + minDistance(pathPoints.Count - 1) + " or " + pathPoints[pathPoints.Count - 1].minDistance); */

        pointsToMesh();
    }
    public bool checkCollision(float pad = 0.01f) {
        //bool isClose = false;
        foreach (PathNode node in pathPoints) {
            float distance = Vector3.Distance(node.position, transform.position);
            //isClose = distance < pathWidth - 0.01;
            //Debug.Log("collision distance: "+(distance-(segmentLength - pad)));
            if (distance < segmentLength - pad) {
                return true;
            }
        }
        return false;
        //        return isClose;
    }

    List<Vector3[]> collisionPairs = new List<Vector3[]>();

    public bool checkCollision(int index, float threshold) {
        if (index < 2) {
            return false;
        }
        Vector3 thisPos = pathPoints[index].position;
        bool isClose = false;
        //foreach (PathNode node in pathPoints) {
        List<PathNode> collisions = new List<PathNode>();
        string display = "";
        for (int i = 0; i < pathPoints.Count; i++) {
            PathNode node = pathPoints[i];
            if (node.id == pathPoints[index - 1].parentID) {
                continue;
            } else if (node.id == pathPoints[index].parentID) {
                continue;
            } else if (Mathf.Abs(index - i) <= 2) {/* 
                node.displayColor = Color.blue; */
                //node.isColliding = true;
                continue;
            }
            float distance = Vector3.Distance(node.position, thisPos);
            //isClose = distance < pathWidth - 0.01;
            //Debug.Log("collision distance: "+(distance-(segmentLength - pad)));
            if (distance < threshold) {
                collisions.Add(node);
                Handles.color = Color.red;
                collisionPairs.Add(new Vector3[] { thisPos, node.position });
                //Handles.DrawLine(thisPos, node.position);
                isClose = true;
                display = pathPoints[index].id + " colliding with ";
            }
        }
        foreach (PathNode item in collisions) {
            int removeIndex = branchOptions.FindIndex(x => x.Equals(item));
            if (removeIndex != -1) {
                branchOptions.RemoveAt(removeIndex);
            }
            display += item.id + ", ";
        }
        Debug.Log(display);
        pathPoints[index].isColliding = isClose;
        return isClose;
        //        return isClose;
    }

    public float minDistance(int index) {
        if (index < 2) {
            return -1;
        }
        Vector3 thisPos = pathPoints[index].position;
        float min = segmentLength + 1;
        foreach (PathNode node in pathPoints) {
            if (node.id == pathPoints[index].id) { continue; }
            if (node.id == pathPoints[index].parentID) { continue; }
            float distance = Vector3.Distance(node.position, thisPos);
            if (min > distance) {
                min = distance;
            }
        }
        return min;
    }


    public float minDistance() {
        float min = segmentLength + 1;
        foreach (PathNode node in pathPoints) {
            float distance = Vector3.Distance(node.position, transform.position);
            if (min > distance) {
                min = distance;
            }
        }
        return min;
    }

    public bool checkOutOfBounds(Vector3 testPos, float pad = 0) {
        //        Debug.Log("out of bounds");
        Mesh plane = worldPlane.GetComponent<MeshFilter>().sharedMesh;
        //Vector3 bounds = plane.bounds.extents * worldPlane.transform.localScale;
        Vector2 bounds = new Vector2(plane.bounds.extents.x * worldPlane.transform.localScale.x, plane.bounds.extents.z * worldPlane.transform.localScale.z);
        Vector3 pos = worldPlane.transform.position;
        if (Mathf.Abs(testPos.x) > pos.x + bounds.x - pad) {
            return true;
        } else if (Mathf.Abs(testPos.z) > pos.z + bounds.y - pad) {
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
            PathNode cur = pathPoints[i];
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

/*     void OnDrawGizmos() {
        Color[] colors = new Color[] { Color.red, Color.orange, Color.yellow, Color.green, Color.blue, Color.purple };
        Gizmos.color = Color.white;
        float size = 0.5f;
        Gizmos.color = Color.black;
        size = 0.2f;
        Handles.color = Color.black;
        GUI.color = Color.black;
        //int index = 0;
        foreach (PathNode thisNode in pathPoints) {

            Gizmos.color = Color.green;
            if (thisNode.isColliding) {
                Gizmos.color = Color.red;
            }
            //Gizmos.color = thisNode.displayColor;
            //if (branchOptions.Contains(pos)) {

            Handles.color = Color.white;
            Handles.DrawSolidDisc(thisNode.position, new Vector3(0, 1, 0), size);

            if (thisNode.isStart) {
                Handles.color = Color.green;
                Handles.DrawSolidDisc(thisNode.position, new Vector3(0, 1, 0), size-0.05f);
            }
            if (thisNode.isColliding) {
                Handles.color = Color.red;
            Handles.DrawSolidDisc(thisNode.position, new Vector3(0, 1, 0), size-0.1f);
            }
            if (branchOptions.Exists(x => x.Equals(thisNode))) {
                //Gizmos.DrawCube(thisNode.position, new Vector3(size, size, size));
                ///Handles.DrawSolidDisc(thisNode.position, Vector3.one, size / 2);
                Handles.color = Color.cyan;
            Handles.DrawSolidDisc(thisNode.position, new Vector3(0, 1, 0), size-0.1f);
            }

            //Gizmos.DrawSphere(thisNode.position, size);
            
            //Handles.DrawSolidDisc(thisNode.position, Vector3.one, size);
        }


        foreach (PathNode thisNode in pathPoints) {

            Vector3 labelPos = thisNode.position;
            labelPos.y += 1;
            labelPos.x -= 0.1f;
            if (thisNode.isStart) { labelPos.z -= 0.25f; }


            Handles.Label(labelPos, thisNode.id.ToString("n0"));
            //Vector3 labelPos = thisNode.position;
        }
        Handles.color = Color.green;
        for (int i = 1; i < pathPoints.Count; i++) {
            if (!pathPoints[i].isStart) {
                Handles.DrawLine(pathPoints[i].position, pathPoints[i - 1].position);
            }
        }
        Handles.color = Color.red;
        foreach (Vector3[] pair in collisionPairs) {
            Handles.DrawLine(pair[0], pair[1]);

        }
    } */

    public class PathNode {
        public int id;
        public Vector3 position;
        public Quaternion rotation;
        public bool isStart;
        public int parentID;
        public bool isColliding;
        public float minDistance;
        public Color displayColor = Color.white;

        /* public PathNode(Vector3 p, Quaternion r, int idIn, bool start = false) {
            id = idIn;
            position = p;
            rotation = r;
            isStart = start;
        } */
        public PathNode(Vector3 p, Quaternion r, int idIn, bool start = false, int parent = -1) {
            id = idIn;
            parentID = parent;
            position = p;
            rotation = r;
            isStart = start;
        }
        public void copyData(Transform t) {
            t.position = position;
            t.rotation = rotation;
        }

        public bool Equals(PathNode other) {
            if (other == null) return false;
            return other.id == this.id;
        }
        public override string ToString() {
            if (isStart) {
                return id + ": " + position + " (child of " + parentID + ")";

            }
            return id + ": " + position;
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
