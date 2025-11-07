using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class Plant : Interactible/* , ISaveable */ {
    public IngredientObject item;
    public bool hasResource = true;
    public string info = "";
    public PlantSpecies parentSpecies;
    public int parentSpeciesID;


    /* public override void OnTriggerEnter(Collider other) {
        //Debug.Log(item);

        if (other.tag != "Player") { return; }
        if (!hasResource) { return; }
        other.GetComponent<Character>().addInteractible(gameObject);
    }

    public override void OnTriggerExit(Collider other) {
        if (other.tag != "Player") { return; }
        if (!hasResource) { return; }
        other.GetComponent<Character>().removeInteractible(gameObject);
        setHighlight(false);
    } */


    public Dictionary<string, string> GetSaveData() {
        return new Dictionary<string, string>(){
            {"X", transform.position.x.ToString()},
            {"Y", transform.position.y.ToString()},
            {"hasResource", hasResource.ToString()},
            {"speciesID", parentSpeciesID.ToString()}
        };
    }
    public void setItem(IngredientObject newItem) {
        item = newItem;
    }

    void Awake() {
        highlighter = transform.GetChild(0).GetComponent<Outline>();
        if (highlighter == null) {
            if (transform.GetChild(0).GetComponent<MeshFilter>().mesh == null) {
                return;
            }
            if (transform.GetChild(0).GetComponentInChildren<MeshFilter>().mesh == null) {
                return;
            }
            highlighter = transform.GetChild(0).AddComponent<Outline>();
        }
        highlighter.enabled = true;
        isHighlighted = false;
        updateHighlight();
/* 
        lighter = GetComponent<Light>();
        if (lighter == null) {
            if (gameObject.GetComponent<MeshFilter>().mesh == null) {
                return;
            }
            if (gameObject.GetComponentInChildren<MeshFilter>().mesh == null) {
                return;
            }
            lighter = gameObject.AddComponent<Light>();
        }
        lighter.enabled = false; */
    }

    /* public override void setHighlight(bool isHighlighted) {
        GetComponent<Outline>().enabled = false;
        if (isHighlighted) {
            //set highlight
            transform.GetChild(0).GetComponent<Outline>().enabled = true;
        } else {
            // set normal;
            transform.GetChild(0).GetComponent<Outline>().enabled = false;
        }
    } */


    public override void interact(GameObject Player) {
        /* var item  = other.GetComponent<Item>();
        if (item) {
            backpack.addItem (item.item, 1);
            Destroy (other.gameObject);
        } */
        /* return item; */

        if (!hasResource) {
            return;
        }
        if (item == null) {
            Debug.Log("doesn't have item :(");
            return;
        }
        canInteract = false;
        setHighlight(false);
        Player.GetComponent<Character>().getItem(item);
        //Destroy(gameObject);
        hasResource = false;
        removeResource();
        //        Debug.Log("picking up " + item.name + "...");
        //setInteractible(false);

        //Debug.Log(canInteract);
    }

    public void removeResource() {
        //GameObject resource = gameObject.transform.GetChild(1).gameObject;
        //resource.SetActive(false);
        setHighlight(false);
        gameObject.transform.GetChild(0).GetComponent<MeshRenderer>().enabled = false;
        gameObject.GetComponent<CapsuleCollider>().enabled = false;
        canInteract = false;
        hasResource = false;

    }

    public void SetSaveData(Dictionary<string, string> input) {
        throw new System.NotImplementedException();
    }
}
