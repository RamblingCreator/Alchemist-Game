using UnityEngine;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine.Splines.ExtrusionShapes;
using UnityEngine.Splines;
using TreeEditor;
using UnityEngine.Rendering;


/* namespace UnityEngine.Splines { */
[ExecuteAlways]
public class radiusControl : MonoBehaviour {
    [SerializeField, Tooltip("The Spline to extrude.")]
    public SplineContainer m_Container;

    [SerializeField, Tooltip("The mesh that should be extruded. If none, a temporary mesh will be created.")]
    Mesh m_TargetMesh;

    [SerializeField, Tooltip("Enable to regenerate the extruded mesh when the target Spline is modified. Disable " +
         "this option if the Spline will not be modified at runtime.")]
    bool m_RebuildOnSplineChange = false;

    [SerializeField, Tooltip("The maximum number of times per-second that the mesh will be rebuilt.")]
    int m_RebuildFrequency = 30;

    /* [SerializeField, Tooltip("Automatically update any Mesh, Box, or Sphere collider components when the mesh is extruded.")]
#pragma warning disable 414
    bool m_UpdateColliders = true;
#pragma warning restore 414 */

    [SerializeField, Tooltip("The number of sides that comprise the radius of the mesh.")]
    int m_Sides = 8;

    /* [SerializeField, Tooltip("The number of edge loops that comprise the length of one unit of the mesh. The " +
         "total number of sections is equal to \"Spline.GetLength() * segmentsPerUnit\".")]
    float m_SegmentsPerUnit = 4; */

    /*  [SerializeField, Tooltip("Indicates if the start and end of the mesh are filled. When the target Spline is closed or when the profile of the shape to extrude is concave, this setting is ignored.")]
     bool m_Capped = true; */

    /*  [SerializeField, Tooltip("The radius of the extruded mesh.")]
     float m_Radius = .25f; */

    /* [SerializeField, Tooltip("The section of the Spline to extrude.")]
    Vector2 m_Range = new Vector2(0f, 1f); */

    /* [SerializeField, Tooltip("Set true to reverse the winding order of vertices so that the face normals are inverted.")]
    bool m_FlipNormals = false; */

    public Mesh targetMesh {
        get => m_TargetMesh;
        set {
            if (m_TargetMesh == value)
                return;

            /* CleanupMesh(); */
            m_TargetMesh = value;
            /* EnsureMeshExists(); */
            Rebuild();
        }
    }

    bool m_RebuildRequested;
    float m_NextScheduledRebuild;
    /* public float SegmentsPerUnit {
        get => m_SegmentsPerUnit;
        set => m_SegmentsPerUnit = Mathf.Max(value, .0001f);
    } */
    public int SegmentsPerUnit = 1;
    Mesh m_Mesh;

    /* [SerializeReference] IExtrudeShape m_Shape; */
    void Start() {
        //Rebuild();
    }


    internal static readonly string k_EmptyContainerError = "Spline Extrude does not have a valid SplineContainer set.";
    bool IsNullOrEmptyContainer() {
        var isNull = m_Container == null || m_Container.Spline == null || m_Container.Splines.Count == 0;
        /* if (m_Container == null) {
            Debug.Log("Container==null");
        } else if (m_Container.Spline == null) {
            Debug.Log("spline component == null");
        } else if (m_Container.Splines.Count == 0) {
            Debug.Log("no splines in container");
        } */
        return isNull;
    }

    /* void OnSplineChanged(Spline spline, int knotIndex, SplineModification modificationType) {
        if (Time.time >= m_NextScheduledRebuild && m_RebuildOnSplineChange) {
            Rebuild();
        }
    } */

    void OnEnable() {
        EnsureMeshExists();
        Spline.Changed += OnSplineChanged;

        if (!IsNullOrEmptyContainer()) {
            Rebuild();
        } /* else {
            Debug.Log("something is wrong");
        } */
    }

    void OnDisable() {
        Spline.Changed -= OnSplineChanged;
        /* CleanupMesh(); */
    }


    void EnsureMeshExists() {
        // Get the final target mesh or create a new one
        if (m_Mesh == null) {
            if (targetMesh != null)
                m_Mesh = targetMesh;
            else {
                m_Mesh = new Mesh { name = "<Radius Controlled Mesh>" };
                m_Mesh.hideFlags = HideFlags.HideAndDontSave;
            }
        }

        if (TryGetComponent<MeshFilter>(out var filter)) {
            filter.hideFlags = HideFlags.NotEditable;
            filter.sharedMesh = m_Mesh;
        }
    }

    /*     void CleanupMesh() {
            if (TryGetComponent<MeshFilter>(out var filter)) {
                filter.hideFlags = HideFlags.None;
                filter.sharedMesh = null;
            }

            // Check that the mesh isn't part of the library (only possible situation for this is if the target mesh is set)
            if (m_Mesh != m_TargetMesh) {
    #if UNITY_EDITOR
                if (!UnityEditor.EditorUtility.IsPersistent(m_Mesh))
                    DestroyImmediate(m_Mesh, true);
    #else
                    DestroyImmediate(m_Mesh);
    #endif
            }

            m_Mesh = null;
        } */

    void OnSplineChanged(Spline spline, int knotIndex, SplineModification modificationType) {
        /* if (!m_RebuildOnSplineChange)
            return;

        Debug.Log("Spline changed");
        m_RebuildRequested = true; */

        if (Time.time >= m_NextScheduledRebuild && m_RebuildOnSplineChange) {
            Rebuild();
        }
        //var isMainSpline = m_Container != null && Splines.Contains(spline);
        //var isShapeSpline = (m_Shape is SplineShape splineShape) && splineShape.Spline != null && splineShape.Spline.Equals(spline);
        /* m_RebuildRequested |= isMainSpline || isShapeSpline; */
    }

    void Update() {
        if (m_RebuildRequested && Time.time >= m_NextScheduledRebuild) {
            Rebuild();
        }
    }


    public void Rebuild() {
        //Debug.Log("rebuilding, initial position = "+transform.position.ToString());

        if (m_Mesh == null) {
            //Debug.Log("mesh is null");
            return;
        }


        if (IsNullOrEmptyContainer()) {
            if (Application.isPlaying)
                Debug.LogError(k_EmptyContainerError, this);

            return;
        }
        EnsureMeshExists();
        m_Mesh.Clear();

        IReadOnlyList<Spline> splines = m_Container.Splines;

        CombineInstance[] instances = new CombineInstance[splines.Count];
        //foreach (Spline s in splines) {
        for (int i = 0; i < splines.Count; i++) {
            Spline s = splines[i];
            SplineData<float> dataObject;
            Mesh branch = new Mesh();
            if (s.TryGetFloatData("radius", out dataObject)) {
                if (dataObject.Count < 2) {
                    /* Debug.Log("insufficient radius data"); */
                    Debug.LogError("insufficient radius data", this);
                    return;
                }
                /* Debug.Log(dataObject[0].Value); */
                /* SplineMesh.Extrude(s, branch, dataObject[0].Value, m_Resolution, SegmentsPerUnit); */
                List<DataPoint<float>> dataList = new List<DataPoint<float>>();
                foreach (DataPoint<float> info in dataObject) {
                    dataList.Add(info);
                }
                /* Debug.Log("0: " + dataList[0].Value + ", 1: " + dataList[1].Value);
                Debug.Log(dataObject.Indexes);
                Debug.Log("0: " + dataObject[0].Value + ", 1: " + dataList[1].Value); */
                Vector3 startPos = s[0].Position;
                Vector3 endPos = s[s.Count - 1].Position;
                float startRadius = dataList[0].Value;
                float endRadius = dataList[1].Value;
                branch = createCone(m_Sides, startRadius, endRadius, startPos, endPos);
            } else {
                Debug.Log("radius data missing");
            }

            /* SplineMesh.Extrude(s, branch, .25f, m_Resolution, SegmentsPerUnit);
            Debug.Log(branch); */
            instances[i] = new CombineInstance {
                mesh = branch,

                transform = transform.localToWorldMatrix,
            };
            /* m_Mesh = branch; */
        }
        m_Mesh.CombineMeshes(instances, true, false);


        //m_CanCapEnds = SplineMesh.s_IsConvex && !Spline.Closed;

        // AutosmoothNormals();

        m_NextScheduledRebuild = Time.time + 1f / m_RebuildFrequency;

        /* #if UNITY_EDITOR
                    if (UnityEditor.EditorUtility.IsPersistent(m_Mesh))
                        UnityEditor.EditorApplication.delayCall += () => UnityEditor.AssetDatabase.SaveAssetIfDirty(m_Mesh);
        #endif */

        m_RebuildRequested = false;
    }

    public void getSplineData() {
        IReadOnlyList<Spline> splines = m_Container.Splines;

        SplineData<float> data2;
        if (splines[0].TryGetFloatData("radius", out data2)) {
            string dataObjectInfo = "spline " + 0 + " (" + data2.Count + "): ";
            foreach (DataPoint<float> info in data2) {
                dataObjectInfo = dataObjectInfo + "[" + info.Index + "]= " + info.Value + ", ";
            }
            Debug.Log(dataObjectInfo);
        } else {
            Debug.Log("radius data missing");
        }
        return;
    }


    public Mesh createCone(int sides, float startRadius, float endRadius, Vector3 startPos, Vector3 endPos) {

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
    internal void Reset() {
        Rebuild();
    }
}
/*}*/