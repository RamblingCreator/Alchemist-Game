using UnityEngine;
using System;
using System.Collections.Generic;
using UnityEngine.Events;

public class IdentifyStation : CraftingStation {
    public IngredientObject[] inputs = new IngredientObject[6];

    public GameObject[] inputObjs;

    public override void updateObj() {
        Mesh m;
        for (int i = 0; i < inputs.Length; i++) {
            if (inputs[i] != null && inputs[i].id != -1) {
                inputObjs[i].SetActive(true);
                m = inputObjs[i].GetComponent<MeshFilter>().sharedMesh;
                coneMaker.setMeshColor(m, inputs[i].GetColorPos());
                inputObjs[i].GetComponent<MeshFilter>().mesh = m;
            } else {
                inputObjs[i].SetActive(false);
            }
        }
    }
}
