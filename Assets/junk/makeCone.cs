using System.Collections.Generic;
using System.Linq;
using Unity.VisualScripting;
using Unity.VisualScripting.FullSerializer;
using UnityEngine;
using UnityEngine.UIElements;

public class makeCone : MonoBehaviour {


    public Vector3[] vertices;
    
    /* public List<int> trianglesList = new List<int>(); */
    public List<int[]> triangles = new List<int[]>();
    public Vector3 start;// = new Vector3(1, 1, 4);
    public Vector3 end;// = new Vector3(0, 1, 4);
    public Mesh cone;

    void Start() {
        /* Mesh circle = makeCircle(8, 1, new Vector3(0, 0, 0));
        GetComponent<MeshFilter>().mesh = circle; */
        cone = createCone(8, 1, 1, start, end);
        GetComponent<MeshFilter>().mesh = cone;
    }

    float nextRedrawTime = 0;
    void Update() {
        if (Time.time >= nextRedrawTime) {
            cone = createCone(8, 1, 2, start, end);
            GetComponent<MeshFilter>().mesh = cone;
            nextRedrawTime = Time.time + 1f;
        }
    }


    public Mesh createCone(int sides, int startRadius, int endRadius, Vector3 startPos, Vector3 endPos) {
        Transform t = transform;
        vertices = new Vector3[(sides + 1) * 2];
        

        t.position = endPos;
        t.LookAt(startPos);



        for (int i = 0; i < sides; i++) {
            t.position = startPos;
            t.Rotate(Vector3.forward, 360f / sides);
            t.Translate(Vector3.up * startRadius);
            vertices[i] = t.position;
        }
        vertices[sides] = startPos;

        for (int i = 0; i < sides; i++) {
            triangles.Add(new int[] { i, (i + 1) % sides, sides });

        }
        t.position = startPos;
        t.LookAt(endPos);
        for (int i = 0; i < sides; i++) {
            t.position = endPos;
            t.Rotate(Vector3.forward, 360f / sides);
            t.Translate(Vector3.up * endRadius);
            vertices[sides + 1 + i] = t.position;
        }
        int finalVert = (sides * 2) + 1;
        vertices[finalVert] = endPos;

        for (int i = 0; i < sides; i++) {
            triangles.Add(new int[]{ sides + 1 + i, sides + 1 + ((i + 1) % sides), finalVert });
        }

        //making sides
        for (int i = 0; i < sides; i++) {
            /* int A = i;
            int B = (i + 1) % sides;
            int C = sides + 1 + i;
            int D = sides + 1 + ((i + 1) % sides); */
            int A = i;
            int B = (i + 1) % sides;
            int C = (sides * 2) - A;//i;
            int D = (sides * 2) - B;// ((i + 1) % sides);
            triangles.Add(new int[] { A, D, B });
            triangles.Add(new int[] { A, C, D });
        }
        List<int> tris = new List<int>();
        foreach (int[] tri in triangles) {
            tris.AddRange(tri);
        }


        Mesh m = new Mesh();
        m.vertices = vertices;
        m.triangles = tris.ToArray();
        m.RecalculateNormals();
        return m;
    }



    /* public Mesh makeCircle(int sides, int radius, Vector3 location) {
        public int[] triangles;
        vertices = new Vector3[sides + 1];
        for (int i = 0; i < sides; i++) {
            float angle = (360f / sides) * i;
            float x = Mathf.Sin(Mathf.Deg2Rad * angle) * radius;
            float y = Mathf.Cos(Mathf.Deg2Rad * angle) * radius;
            Debug.Log(angle + ": (" + x + ", " + y + ")");
            vertices[i] = location + new Vector3(x, y, 0);

        }
        vertices[sides] = location;
        Debug.Log(vertices);
        triangles = new int[sides * 3];
        for (int i = 0; i < sides; i++) {
            triangles[(3 * i)] = sides;
            triangles[(3 * i) + 1] = i;
            triangles[(3 * i) + 2] = (i + 1) % sides;
        }
        Vector2[] uvs = new Vector2[triangles.Length];
        for (int i = 0; i < uvs.Length; i++) {
            uvs[i] = new Vector2(0, 0);
        }

        Mesh mesh = new Mesh();
        // make changes to the Mesh by creating arrays which contain the new values
        mesh.vertices = vertices;
        mesh.triangles = triangles;
        mesh.RecalculateNormals();
        return mesh;
    } */
}
