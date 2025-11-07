using UnityEngine;

public class uvTester : MonoBehaviour {
    /* PlantPart part; */
    public Mesh m;
    Vector2 colorPos;

    [Range(0f, 1f)] public float x;
    [Range(0f, 1f)] public float y;
    void Start() {
        Vector2 colorPos = getColorPos(3, "leaf");
        m.uv = getUVs(m.uv.Length, colorPos);
        GetComponent<MeshFilter>().mesh = m;
        Debug.Log(colorPos);

    }

    void Update() {
        updateUVs(m.uv.Length, new Vector2(x, y));
    }

    public Vector2 getColorPos(int index, string type) {
        float row = 0;
        /*  if (type == "leaf") {
             row = 0;
         } else if (type == "flower") {
             row = 1;
         } else if (type == "bark") {
             row = 2;
         } else if (type == "fruit") {
             row = 3;
         } else if (type == "mushroom") {
             row = 4;
         } */

        row = (50 + (105 * row)) / 520f;
        float col = (50 + (105 * index)) / 1360f;
        Vector2 pos = new Vector2(col, row);
        return pos;
    }

    public Vector2[] getUVs(int length, Vector2 colorPos) {
        Vector2[] newUV = new Vector2[length];
        for (int i = 0; i < length; i++) {
            newUV[i] = colorPos;
        }
        return newUV;
    }

    public void updateUVs(int length, Vector2 colorPos) {
        Vector2[] newUV = new Vector2[length];
        for (int i = 0; i < length; i++) {
            newUV[i] = colorPos;
        }
        m.uv = newUV;
    }

    

}

