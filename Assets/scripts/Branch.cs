using UnityEngine;
using System.Collections.Generic;
using Unity.VisualScripting;
using static coneMaker;


public class Branch {
    public Mesh leaf;
    /* public GameObject leafObject;
    public Mesh stick; */
    public float thickness;
    public float endThickness;
    public float length;
    public float extendLength = 0;
    public float leafAngle = 30;
    public float leafAngleDown = 30;

    public int leafPairs;
    public float leafScale = 1;
    [Range(0, 1)] public float leafRatio;
    public int stickResolution = 8;

    public Color32 leafColor = Color.green;
    public Color32 woodColor = Color.brown;

    public Vector2 leafColorPos = new Vector2(0.268382352941f, 0.903846153846f);
    public Vector2 woodColorPos;

    public float rotation = 0;

    Branch b;
    /* void Start() {
        b = new Branch {
            length = length,
            leaf = leaf,
            leafPairs = 4,
            extendLength = extendLength,
        };
        gameObject.GetComponent<MeshFilter>().mesh = b.GetMesh();
    } */

    public Branch() {
        if (leafColorPos == null) {

        }
    }

    public Branch(float length_in, Mesh leaf_in, int leafPairs_in, float extendLength_in = 0.1f, float angle_in = 60, float thickness_in = 0.05f) {
        length = length_in;
        leafPairs = leafPairs_in;
        extendLength = extendLength_in;
        leaf = leaf_in;
        leafAngle = angle_in;
        thickness = thickness_in;

    }

    public Mesh GetMesh() {
        if (leaf == null) {
            Debug.LogError("leaf is null");
            return null;
        }


        leaf.uv = setMeshColor(leaf, leafColorPos);

        GameObject cursor = new GameObject("branchObject cursor");
        Transform t = cursor.transform;
        Vector3 endPos = t.position;
        endPos.z += length + extendLength;
        List<CombineInstance> instances = new List<CombineInstance>();
        Mesh stick = coneMaker.createCone(stickResolution, thickness / 2f, endThickness / 2f, t.position, endPos, t);
        stick.uv = setMeshColor(stick, woodColorPos);

        //instances.Add(newInstance(coneMaker.createCone(8, thickness / 2f, endThickness / 2f, t.position, endPos, t), t));
        instances.Add(newInstance(stick, t));


        t.Translate(Vector3.forward * extendLength);
        for (int i = 0; i < leafPairs; i++) {
            t.Translate(Vector3.forward * length / leafPairs);
            t.Rotate(Vector3.up, rotation);
            addLeafPair(t, instances);
        }
        //t.Translate(Vector3.forward * ((length / (leafPairs + 1)) + leaf.bounds.size.z * leafScale / 2));
        instances.Add(newInstance(leaf, t, new Vector3(leafScale, leafScale, leafScale)));

        Object.DestroyImmediate(cursor);

        Mesh outMesh = new Mesh();
        //        Debug.Log(instances.Count);
        outMesh.CombineMeshes(instances.ToArray(), true, true);
        return outMesh;
    }

    /* public Vector2[] setMeshColor(Mesh m, Vector2 colorPos) {

        Vector2[] newUVs = new Vector2[m.ver.Length];
        for (int i = 0; i < newUVs.Length; i++) {
            newUVs[i] = colorPos;
        }
        m.uv = newUVs;
        return newUVs;
    } */

    public CombineInstance newInstance(Mesh m, Transform t) {
        return newInstance(m, t, Vector3.one);
    }
    public CombineInstance newInstance(Mesh m, Transform t, Vector3 scale) {
        t.localScale = scale;
        CombineInstance instance = new CombineInstance {
            mesh = m,
            transform = t.localToWorldMatrix,
        };
        t.localScale = Vector3.one;
        return instance;
    }

    public void addLeafPair(Transform t, List<CombineInstance> instances) {
        Vector3 center = t.position;
        t.Translate(thickness / 2, 0, 0);
        t.eulerAngles = new Vector3(leafAngleDown, leafAngle, 0f);
        /* t.Translate(Vector3.forward * spacing / 2f); */

        instances.Add(newInstance(leaf, t, new Vector3(leafScale, leafScale, leafScale)));
        // Debug.Log(instances);
        // instances.Add(newInstance(leaf, t));
        t.eulerAngles = new Vector3(0f, 0f, 0f);
        //t.Rotate(0, leafAngle * -1, 0);
        t.position = center;
        t.Translate(-thickness / 2, 0, 0);
        t.eulerAngles = new Vector3(leafAngleDown, -leafAngle, 0f);
        /* t.Rotate(0, leafAngle * -1, 0); */
        /* t.Translate(Vector3.forward * spacing / 2f); */
        instances.Add(newInstance(leaf, t, new Vector3(leafScale, leafScale, leafScale)));
        t.eulerAngles = new Vector3(0f, 0f, 0f);

        /* t.Rotate(0, leafAngle, 0); */
        t.position = center;
    }

    public void addLeafPairOld(Transform t, List<CombineInstance> instances) {
        //CombineInstance[] newLeaves
        //        Debug.Log("adding leaf pair");
        Vector3 bounds = leaf.bounds.size;
        //float spacing = bounds.z * leafScale;
        //Debug.Log(bounds.x+", "+bounds.y+", "+bounds.z);
        Vector3 center = t.position;
        t.Translate(thickness / 2, 0, 0);
        t.Rotate(0, 0, leafAngleDown);
        t.Rotate(0, leafAngle, 0);
        /* t.Translate(Vector3.forward * spacing / 2f); */

        instances.Add(newInstance(leaf, t, new Vector3(leafScale, leafScale, leafScale)));
        // Debug.Log(instances);
        // instances.Add(newInstance(leaf, t));
        t.eulerAngles = new Vector3(0f, 0f, 0f);
        //t.Rotate(0, leafAngle * -1, 0);
        t.position = center;
        t.Translate(-thickness / 2, 0, 0);
        t.Rotate(0, leafAngle * -1, 0);
        /* t.Rotate(0, leafAngle * -1, 0); */
        /* t.Translate(Vector3.forward * spacing / 2f); */
        instances.Add(newInstance(leaf, t, new Vector3(leafScale, leafScale, leafScale)));
        t.eulerAngles = new Vector3(0f, 0f, 0f);

        /* t.Rotate(0, leafAngle, 0); */
        t.position = center;
    }

    /* public Mesh GetMesh() {
        Mesh outMesh = generate();
        
        //outMesh.CombineMeshes(instances.ToArray(), true, true);
        return outMesh;
    } */
    /* [InspectorButton("Reset")] public bool clickMe;
    void Reset() {
        gameObject.GetComponent<MeshFilter>().mesh = b.GetMesh();
    } */

    /* public void setVertColors(Mesh m, Color32 c) {
        Vector3[] verts = m.vertices;
        Color32[] colors = new Color32[verts.Length];
        for (int i = 0; i < verts.Length; i++) {
            colors[i] = c;
        }
        m.colors32 = colors;
    } */
}
