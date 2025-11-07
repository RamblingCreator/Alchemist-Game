using UnityEngine;

public class LookAtTest : MonoBehaviour {
    public GameObject target;

    void Start() {
        
    }
    [ExecuteInEditMode]
    void Update() {
        if (target != null) {
            transform.LookAt(target.transform);
        }
        
    }
}
