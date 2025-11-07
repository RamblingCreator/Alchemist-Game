using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UIElements;


public class branchMaker : MonoBehaviour {
    public Mesh leaf;
    public float thickness;
    public float length;
    public float angle = 30;
    public float angleDown;
    public float rotation;
    [Range(0, 1)] public float leafRatio;

    public float extraStartLength;

    public static Mesh makeBranch(float length, Mesh leaf, int leafPairs, float extendLength = 0.1f, float angle = 60, float thickness = 0.05f, float endThickness= 0.05f) {
        if (leaf == null) {
            Debug.Log("leaf is null");
        }
        GameObject cursor = new GameObject("branchmaker cursor");
        Transform t = cursor.transform;

        Vector3 endPos = t.position;
        endPos.z += length + extendLength;
        Mesh branch = new Mesh();
        List<CombineInstance> instances = new List<CombineInstance>();
        instances.Add(newInstance(coneMaker.createCone(8, thickness / 2f, endThickness / 2f, t.position, endPos, t), t));
        t.Translate(Vector3.forward * extendLength);
        for (int i = 0; i < leafPairs; i++) {
            t.Translate(Vector3.forward * length / (leafPairs + 1));
            addLeafPair(angle, t, instances, leaf, thickness);
        }

        /* t.Translate(Vector3.forward * length / 3f);
        addLeafPair(angle, t, instances, leaf, thickness); */
        t.Translate(Vector3.forward * ((length / (leafPairs + 1)) /* + leaf.bounds.size.z / 2 */));
        instances.Add(newInstance(leaf, t));
        branch.CombineMeshes(instances.ToArray(), true, true);

        DestroyImmediate(cursor);
        return branch;
    }

    public static CombineInstance newInstance(Mesh m, Transform t, bool copyMesh = false) {
        return newInstance(m, t, Vector3.one, copyMesh);
    }

    public static CombineInstance newInstance(Mesh m, Transform t, Vector3 scale, bool copyMesh = false) {
        Mesh copy = m;
        if (copyMesh) {
            copy = coneMaker.copyMesh(m);
        }
        
        t.localScale = scale;
        CombineInstance instance = new CombineInstance {
            mesh = copy,
            transform = t.localToWorldMatrix,
        };
        t.localScale = Vector3.one;
        return instance;
    }

    public static CombineInstance newInstance(Mesh m, Transform t, float scale) {
        return newInstance(m, t, new Vector3(scale, scale, scale));
    }

    public static void addLeafPair(float angle, Transform t, List<CombineInstance> instances, Mesh leaf, float thickness) {
        if (leaf == null) {
            Debug.Log("leaf is null");
        }
        Vector3 bounds = leaf.bounds.size;
        float spacing = bounds.z;
        //Debug.Log(bounds.x+", "+bounds.y+", "+bounds.z);
        Vector3 center = t.position;
        t.Translate(thickness / 2, 0, 0);
        t.Rotate(0, angle, 0);
        //t.Translate(Vector3.forward * spacing / 2f);
        //t.Rotate(new Vector3(0, 0, 180));
        instances.Add(newInstance(leaf, t));
        //t.Rotate(new Vector3(0, 0, -180));

        //Instantiate(leafObject, t.position, t.rotation);


        t.Rotate(0, angle * -1, 0);
        t.position = center;
        t.Translate(-thickness / 2, 0, 0);
        t.Rotate(0, angle * -1, 0);
        //t.Translate(Vector3.forward * spacing / 2f);
        instances.Add(newInstance(leaf, t));
        //Instantiate(leafObject, t.position, t.rotation);


        t.Rotate(0, angle, 0);
        t.position = center;
    }
    [InspectorButton("Reset")] public bool test;
    internal void Reset() {
        //Mesh branch = makeBranch(length - leafRatio, leaf, 4, leafRatio);
        Branch b = new Branch() {
            length = length,
            leaf = leaf,/* 
            leafScale = 0.5f, */
            leafPairs = 4,
            thickness = thickness,
            endThickness = thickness,
            stickResolution = 4,
            leafAngle = angle,
            leafAngleDown = angleDown,
            rotation = rotation
        };
        Mesh branch = b.GetMesh();
        gameObject.GetComponent<MeshFilter>().mesh = branch;
    }

}
