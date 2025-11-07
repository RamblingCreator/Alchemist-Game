using UnityEngine;
using System.Collections.Generic;
using UnityEditor.SettingsManagement;
using UnityEngine.UIElements;
/* namespace MeshUtility { */
public class coneMaker : MonoBehaviour {

    public static Mesh createCone(int sides, float startRadius, float endRadius, float length, Transform transform) {
        Vector3 startPos = new Vector3(0, 0, 0);
        Vector3 endPos = new Vector3(0, length, 0);
        return createCone(sides, startRadius, endRadius, startPos, endPos, transform);
    }

    public static Mesh createCone(int sides, float startRadius, float endRadius, Vector3 startPos, Vector3 endPos, Transform transform) {

        Vector3[] vertices;
        List<int[]> triangles = new List<int[]>();
        Transform t = transform;
        Vector3 initialPosition = transform.position;
        Quaternion initialRotation = transform.rotation;

        vertices = new Vector3[(sides + 1) * 2];


        //calculating end face directions
        t.position = endPos;
        t.LookAt(startPos);
        Vector3 splineDirection = t.rotation.eulerAngles;

        //creating start circle verts
        for (int i = 0; i < sides; i++) {
            t.position = startPos;
            t.Rotate(Vector3.forward, 360f / sides);
            t.Translate(Vector3.up * startRadius);
            vertices[i] = t.position;
        }
        vertices[sides] = startPos;

        // adding triangles for start circle
        for (int i = 0; i < sides; i++) {
            triangles.Add(new int[] { i, (i + 1) % sides, sides });
        }

        // creating end circle verts
        t.eulerAngles = splineDirection;
        for (int i = 0; i < sides; i++) {
            t.position = endPos;
            t.Rotate(Vector3.forward, 360f / sides);
            t.Translate(Vector3.up * endRadius);
            vertices[sides + 1 + i] = t.position;
        }
        vertices[(sides * 2) + 1] = endPos;

        // adding triangles for end circle
        for (int i = 0; i < sides; i++) {
            triangles.Add(new int[] { (sides * 2) + 1, sides + 1 + ((i + 1) % sides), sides + 1 + i });
        }

        //making triangles between circles
        for (int i = 0; i < sides; i++) {
            int A = i;
            int B = (i + 1) % sides;
            int C = (sides * 2) - A;//i;
            int D = (sides * 2) - B;// ((i + 1) % sides);
            C = sides + 1 + i;
            D = sides + 1 + ((i + 1) % sides);
            triangles.Add(new int[] { A, D, B });
            triangles.Add(new int[] { A, C, D });
        }

        // converting triangles into usable list
        List<int> tris = new List<int>();
        foreach (int[] tri in triangles) {
            tris.AddRange(tri);
        }

        // generating mesh
        Mesh m = new Mesh();
        m.vertices = vertices;
        m.triangles = tris.ToArray();
        m.RecalculateNormals();

        transform.position = initialPosition;
        transform.rotation = initialRotation;

        return m;
    }

    public static void rotateTo(Transform t, float angle, float alongAngle = 0) {
        Vector3 originalPos = t.position;
        t.Rotate(Vector3.forward, angle);
        t.Translate(Vector3.up * 0.4f);
        Vector3 sidePos = t.position;
        t.position = originalPos;
        t.LookAt(sidePos);
        //return sidePos;

    }

    /* public static Mesh createCone(int sides, float startRadius, float endRadius, Vector3 startPos, Vector3 endPos) {

        createCone(sides, startRadius, endRadius, startPos, endPos)
        return m;
    } */

    public static Vector2[] setMeshColor(Mesh m, Vector2 colorPos) {

        Vector2[] newUVs = new Vector2[m.vertices.Length];
        for (int i = 0; i < newUVs.Length; i++) {
            newUVs[i] = colorPos;
        }
        m.uv = newUVs;
        return newUVs;
    }

    public static Vector2[] setMeshColor(Mesh m, Color c) {

        Dictionary<Color, Vector2> colorPositions = fillColorPositions();
        Vector2 colorPos = new Vector2();
        if (!colorPositions.TryGetValue(c, out colorPos)) {
            Debug.Log("color not in dictionary");
            colorPos = new Vector2(0, 0);
        }
        Debug.Log("setting color to" + c + ": " + colorPos);
        return setMeshColor(m, colorPos);

        /*  Vector2[] newUVs = new Vector2[m.vertices.Length];
         for (int i = 0; i < newUVs.Length; i++) {
             newUVs[i] = colorPos;
         }
         //m.uv = newUVs;
         return newUVs; */
    }

    public static Mesh copyMesh(Mesh input) {
        Mesh copy = new Mesh();

        copy.vertices = input.vertices;
        copy.triangles = input.triangles;
        copy.normals = input.normals;
        copy.uv = input.uv;
        copy.name = input.name;
        return copy;
    }

    public static void scaleMesh(Mesh m, Vector3 factor) {

        Vector3[] newVerts = new Vector3[m.vertices.Length];
        for (int i = 0; i < newVerts.Length; i++) {
            float x = m.vertices[i].x * factor.x;
            float y = m.vertices[i].y * factor.y;
            float z = m.vertices[i].z * factor.z;
            newVerts[i] = new Vector3(x, y, z);
        }
        m.vertices = newVerts;
        m.RecalculateBounds();
    }

    public static void scaleMesh(Mesh m, float factor) {
        scaleMesh(m, new Vector3(factor, factor, factor));
    }

    

    public static CombineInstance newInstance(Mesh m, Transform t, bool copyMesh = true) {
        return newInstance(m, t, Vector3.one, copyMesh);
    }

    public static CombineInstance newInstance(Mesh m, Transform t, Vector3 scale, bool copyMesh = true) {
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

    public Dictionary<Color, Vector2> colorPositions;


    public static Dictionary<Color, Vector2> fillColorPositions() {
        Dictionary<Color, Vector2> colorPositions = new Dictionary<Color, Vector2>();
        colorPositions.TryAdd(Color.darkOliveGreen, new Vector2(0.0384615384615f, 0.9f));
        colorPositions.TryAdd(Color.greenYellow, new Vector2(0.115384615384f, 0.9f));
        colorPositions.TryAdd(Color.green, new Vector2(0.192307692307f, 0.9f));
        colorPositions.TryAdd(Color.forestGreen, new Vector2(0.269230769229667f, 0.9f));
        colorPositions.TryAdd(Color.limeGreen, new Vector2(0.346153846152417f, 0.9f));
        colorPositions.TryAdd(Color.seaGreen, new Vector2(0.423076923075167f, 0.9f));
        colorPositions.TryAdd(Color.darkGreen, new Vector2(0.499999999997917f, 0.9f));
        colorPositions.TryAdd(Color.oliveDrab, new Vector2(0.576923076920667f, 0.9f));
        colorPositions.TryAdd(Color.orange, new Vector2(0.0384615384615f, 0.7f));
        colorPositions.TryAdd(Color.tomato, new Vector2(0.115384615384f, 0.7f));
        colorPositions.TryAdd(Color.hotPink, new Vector2(0.192307692307f, 0.7f));
        colorPositions.TryAdd(Color.magenta, new Vector2(0.269230769229667f, 0.7f));
        colorPositions.TryAdd(Color.red, new Vector2(0.346153846152417f, 0.7f));
        colorPositions.TryAdd(Color.purple, new Vector2(0.423076923075167f, 0.7f));
        colorPositions.TryAdd(Color.cornflowerBlue, new Vector2(0.499999999997917f, 0.7f));
        colorPositions.TryAdd(Color.turquoise, new Vector2(0.576923076920667f, 0.7f));
        colorPositions.TryAdd(Color.yellow, new Vector2(0.653846153843417f, 0.7f));
        colorPositions.TryAdd(Color.gold, new Vector2(0.730769230766167f, 0.7f));
        colorPositions.TryAdd(Color.saddleBrown, new Vector2(0.0384615384615f, 0.5f));
        colorPositions.TryAdd(Color.sienna, new Vector2(0.115384615384f, 0.5f));
        colorPositions.TryAdd(Color.burlywood, new Vector2(0.192307692307f, 0.5f));
        colorPositions.TryAdd(Color.darkGoldenRod, new Vector2(0.269230769229667f, 0.5f));
        colorPositions.TryAdd(Color.peru, new Vector2(0.346153846152417f, 0.5f));
        colorPositions.TryAdd(Color.tan, new Vector2(0.423076923075167f, 0.5f));
        colorPositions.TryAdd(Color.brown, new Vector2(0.499999999997917f, 0.5f));
        colorPositions.TryAdd(Color.blue, new Vector2(0.0384615384615f, 0.3f));
        colorPositions.TryAdd(Color.crimson, new Vector2(0.115384615384f, 0.3f));
        colorPositions.TryAdd(Color.darkViolet, new Vector2(0.192307692307f, 0.3f));
        colorPositions.TryAdd(Color.indigo, new Vector2(0.269230769229667f, 0.3f));
        colorPositions.TryAdd(Color.lightSalmon, new Vector2(0.346153846152417f, 0.3f));
        colorPositions.TryAdd(Color.gold, new Vector2(0.423076923075167f, 0.3f));
        colorPositions.TryAdd(Color.firebrick, new Vector2(0.499999999997917f, 0.3f));
        colorPositions.TryAdd(Color.orange, new Vector2(0.576923076920667f, 0.3f));
        colorPositions.TryAdd(Color.mediumSlateBlue, new Vector2(0.653846153843417f, 0.3f));
        colorPositions.TryAdd(Color.chocolate, new Vector2(0.0384615384615f, 0.1f));
        colorPositions.TryAdd(Color.coral, new Vector2(0.115384615384f, 0.1f));
        colorPositions.TryAdd(Color.brown, new Vector2(0.192307692307f, 0.1f));
        colorPositions.TryAdd(Color.darkRed, new Vector2(0.269230769229667f, 0.1f));
        colorPositions.TryAdd(Color.gold, new Vector2(0.346153846152417f, 0.1f));
        colorPositions.TryAdd(Color.goldenRod, new Vector2(0.423076923075167f, 0.1f));
        colorPositions.TryAdd(Color.indianRed, new Vector2(0.499999999997917f, 0.1f));
        colorPositions.TryAdd(Color.mediumSlateBlue, new Vector2(0.576923076920667f, 0.1f));
        colorPositions.TryAdd(Color.paleTurquoise, new Vector2(0.653846153843417f, 0.1f));
        colorPositions.TryAdd(Color.rebeccaPurple, new Vector2(0.730769230766167f, 0.1f));
        colorPositions.TryAdd(Color.saddleBrown, new Vector2(0.807692307688917f, 0.1f));
        colorPositions.TryAdd(Color.seaGreen, new Vector2(0.884615384611667f, 0.1f));
        colorPositions.TryAdd(Color.navyBlue, new Vector2(0.961538461534417f, 0.1f));
        return colorPositions;
    }
}
/* } */
