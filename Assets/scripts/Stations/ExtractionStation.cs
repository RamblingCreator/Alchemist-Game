using UnityEngine;
using System;
using System.Collections.Generic;
using UnityEngine.Events;

public class ExtractionStation : CraftingStation {
    public IngredientObject[] inputs = new IngredientObject[3];

    public IngredientObject output;
    /*     public IngredientObject output = new IngredientObject() { id = -1 };
 */
    public GameObject[] inputObjs;
    public GameObject outputObj;
    public Mesh elementMesh;
    public Mesh areaMesh;
    public Material[] labels;
    public Material[] elementMats;
    public Material[] areaMats;

    public ItemDatabase db;


    public override void updateObj() {
        Mesh m;
        for (int i = 0; i < inputs.Length; i++) {
            if (inputs[i] != null && inputs[i].id != -1) {
                inputObjs[i].SetActive(true);
                // m = inputObjs[i].GetComponent<MeshFilter>().sharedMesh;
                m = inputs[i].model;
                coneMaker.setMeshColor(m, inputs[i].colorPos);



                inputObjs[i].GetComponent<MeshFilter>().mesh = m;
            } else {
                inputObjs[i].SetActive(false);
            }
        }
        if (output != null && output.id != -1) {
            outputObj.SetActive(true);
            m = outputObj.GetComponent<MeshFilter>().sharedMesh;
            if (output.id == 2) {
                // m = coneMaker.copyMesh(elementMesh);
                m = elementMesh;
                List<Material> newMats = new List<Material>(elementMats);
                /* string elementType = output.element;
                if (output.polarity == -1) {
                    elementType += "-";
                } else {
                    elementType += "+";
                }
                newMats[2] = Array.Find<Material>(db.elementMats, x => x.name == elementType); */
                newMats[2] = db.GetElementMat(output);
                outputObj.GetComponent<MeshRenderer>().SetMaterials(newMats);

            } else if (output.id == 3) {
                m = areaMesh;
                outputObj.GetComponent<MeshRenderer>().SetMaterials(new List<Material>(areaMats));

                // List<Material> materials
                Material[] materials = outputObj.GetComponent<MeshRenderer>().materials;
                materials[2] = Array.Find<Material>(labels, x => x.name == ("label_" + output.area));
                outputObj.GetComponent<MeshRenderer>().SetMaterials(new List<Material>(materials));

            }
            coneMaker.setMeshColor(m, output.GetColorPos());
            outputObj.GetComponent<MeshFilter>().mesh = m;
        } else {
            outputObj.SetActive(false);
        }
    }

}
