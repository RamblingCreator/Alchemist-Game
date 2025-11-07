using UnityEngine;

public class branchTester : MonoBehaviour {

    public PlantPart flower;
    public Mesh leaf;

    public float height = 1f;
    public int branchAmount = 1;
    public float leafSize = 1f;

    public float leafAngle = 10;
    public float radius = 1f;
    public float bigBranchAngle = 70;
    public float trunkThickness = 0.1f;

    public float length = 5;
    public float thickness = 0.5f;

    void Start() {
        Reset();
    }

    void Update() {

    }

    [InspectorButton("Reset")] public bool Rebuild;
    internal void Reset() {
        Branch b = new Branch() {
            length = radius,
            leaf = leaf,
            leafPairs = 2,
            thickness = thickness / 2,
            endThickness = thickness / 4,
            leafScale = leafSize,
            leafColorPos = new Vector2((50 + (105 * 1))/1360f, (50 + (105 * 0))/520f),
            woodColorPos = new Vector2((50 + (105 * 0))/1360f, (50 + (105 * 1))/520f)
        };

        GameObject cursor = new GameObject("branchObject cursor");
        Transform t = cursor.transform;
        Vector3 endPos = t.position;
        endPos.z += length;

        Mesh branchMesh = b.GetMesh();
        //branchMesh.uv = setMeshColor(branchMesh, new Vector2((50 + (105 * 1))/1360f, 50 + (105 * 0)/520f));
        gameObject.GetComponent<MeshFilter>().mesh = branchMesh;
        gameObject.GetComponent<MeshRenderer>().material = (Material)Resources.Load("Palette", typeof(Material));
        //gameObject.GetComponent<MeshFilter>().mesh = coneMaker.createCone(8, thickness / 2f, thickness / 4 / 2f, t.position, endPos, t);
    }
    public Vector2[] setMeshColor(Mesh m, Vector2 colorPos) {

        Vector2[] newUVs = new Vector2[m.uv.Length];
        for (int i = 0; i < newUVs.Length; i++) {
            newUVs[i] = colorPos;
        }
        //m.uv = newUVs;
        return newUVs;
    }
}
