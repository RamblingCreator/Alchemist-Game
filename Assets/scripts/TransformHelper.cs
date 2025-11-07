using UnityEngine;
using System.Collections;
using System.Collections.Generic;

namespace TreeTutorial {
    public class TransformHelper {
        public Vector3 position;
        public Quaternion rotation;
        public int distance;
        public bool isStart;


        public TransformHelper(Vector3 p, Quaternion r, int d) {
            position = p;
            rotation = r;
            distance = d;
        }

        public TransformHelper(Vector3 p, Vector3 r, int d) {
            position = p;
            rotation.eulerAngles = r;
            distance = d;
        }
/* 

        public TransformHelper(Vector3 p, Quaternion r) {
            position = p;
            rotation = r;
        } */

        public TransformHelper(Vector3 p, Quaternion r, bool start = false) {
            position = p;
            rotation = r;
            isStart = start;
        }

        public void transferData(Transform t) {
            t.position = position;
            t.rotation = rotation;
        }

    }
}