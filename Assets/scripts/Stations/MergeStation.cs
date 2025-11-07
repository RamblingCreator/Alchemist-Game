using UnityEngine;
using System;
using System.Collections.Generic;
using UnityEngine.Events;

public class MergeStation : CraftingStation {
    //public IngredientObject[] inputs = new IngredientObject[] { null, null, null };
    /* public IngredientObject areaInput = new IngredientObject() { id = -1 };
    public IngredientObject elementInput = new IngredientObject() { id = -1 };
    public IngredientObject output = new IngredientObject() { id = -1 }; */

    public IngredientObject areaInput;
    public IngredientObject elementInput;
    public IngredientObject output;

    public GameObject areaObj;
    public GameObject elementObj;
    public GameObject outputObj;

    public override void updateObj() {
        Mesh m;
        if (areaInput != null && areaInput.id != -1) {
            areaObj.SetActive(true);
            m = areaObj.GetComponent<MeshFilter>().sharedMesh;
            coneMaker.setMeshColor(m, areaInput.GetColorPos());
            areaObj.GetComponent<MeshFilter>().mesh = m;
        } else {
            areaObj.SetActive(false);
        }

        if (elementInput != null && elementInput.id != -1) {
            elementObj.SetActive(true);
            m = elementObj.GetComponent<MeshFilter>().sharedMesh;
            coneMaker.setMeshColor(m, elementInput.GetColorPos());
            elementObj.GetComponent<MeshFilter>().mesh = m;
        } else {
            elementObj.SetActive(false);
        }

        if (output != null && output.id != -1) {
            outputObj.SetActive(true);
            m = outputObj.GetComponent<MeshFilter>().sharedMesh;
            coneMaker.setMeshColor(m, output.GetColorPos());
            outputObj.GetComponent<MeshFilter>().mesh = m;
        } else {
            outputObj.SetActive(false);
        }

    }

}
