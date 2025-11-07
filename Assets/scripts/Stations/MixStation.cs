using UnityEngine;
using System;
using System.Collections.Generic;
using UnityEngine.Events;

public class MixStation : CraftingStation {
    //public IngredientObject[] inputs = new IngredientObject[] { null, null, null };

    /* public Potion output = new Potion() { id = -1 };
    public Potion containerInput = new Potion() { id = -1 };
    public IngredientObject ingredientInput = new IngredientObject() { id = -1 }; */

    //public Potion output;
    public Potion container;
    public IngredientObject ingredientInput;

    public GameObject inputObj;
    public GameObject containerObj;
    public GameObject[] layerObjs;

    public override void updateObj() {
        Mesh m;

        if (ingredientInput != null && ingredientInput.id != -1) {
            inputObj.SetActive(true);
            m = inputObj.GetComponent<MeshFilter>().sharedMesh;
            coneMaker.setMeshColor(m, ingredientInput.GetColorPos());
            inputObj.GetComponent<MeshFilter>().mesh = m;
        } else {
            inputObj.SetActive(false);
        }

        if (container != null && container.id != -1) {
            containerObj.SetActive(true);
            for (int i = 0; i < layerObjs.Length; i++) {
                if (container.layers[i] != null && container.layers[i].isValid()) {
                    layerObjs[i].SetActive(true);
                    m = layerObjs[i].GetComponent<MeshFilter>().sharedMesh;
                    coneMaker.setMeshColor(m, container.layers[i].GetColorPos());
                    layerObjs[i].GetComponent<MeshFilter>().mesh = m;
                } else {
                    layerObjs[i].SetActive(false);
                }
            }
        } else {
            containerObj.SetActive(false);
            layerObjs[0].SetActive(false);
        }

    }
}
