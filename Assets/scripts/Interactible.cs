using System;
using UnityEngine;

public class Interactible : MonoBehaviour {
    public bool canInteract = true;
    public Outline highlighter;
    // public Light lighter;

    // float highlightFrequency = 0.3f;
    public float nextHighlight = 0;

    public bool isHighlighted;

    public bool doDebug;

    float outlineWidth = 8f;


   /*  void Update() {
        // Debug.Log("do debug?? " + doDebug);
        if (doDebug) {
            // Debug.Log(Time.time + " >=? " + nextHighlight + " = " + (Time.time >= nextHighlight) + " (time>=highlight)");
            Debug.Log("time>=highlight: " + (Time.time >= nextHighlight));
        }
        if (Time.time >= nextHighlight) {

            if (isHighlighted) {
                highlighter.enabled = true;
                // lighter.enabled = true;
                Debug.Log("highlighter enabled");
            } else {
                highlighter.enabled = false;
                // lighter.enabled = false;
                // Debug.Log("highlighter disabled");
            }

            updateHighlight();
            Debug.Log("isHighlighted: " + isHighlighted);
            nextHighlight += highlightFrequency;
            // nextHighlight = Time.time + highlightFrequency;
            if (doDebug) {
                Debug.Log("checking highlight: " + isHighlighted);
            }
        }
    } */

    public void updateHighlight() {
        if (isHighlighted) {
            highlighter.OutlineWidth = outlineWidth;
        } else {
            highlighter.OutlineWidth = 0;

        }
    }

    public virtual void interact(GameObject Player) {
        /* var item  = other.GetComponent<Item>();
        if (item) {
            backpack.addItem (item.item, 1);
            Destroy (other.gameObject);
        } */
        /* return item; */
        /* Player.GetComponent<Character>().getItem(item);
        Player.GetComponent<Character>().removeInteractible(gameObject);
        Destroy(gameObject); */
        if (canInteract) {

        } else {
            return;
        }
    }
    public void setHighlight(bool newHighlight) {
        /* if (isHighlighted) {
            //set highlight
            highlighter.enabled = true;
        } else {
            // set normal;
            highlighter.enabled = false;
        } */
        isHighlighted = newHighlight;
        updateHighlight();
    }

    
    void Awake() {

        highlighter = GetComponent<Outline>();
        if (highlighter == null) {
            if (gameObject.GetComponent<MeshFilter>().mesh == null) {
                return;
            }
            if (gameObject.GetComponentInChildren<MeshFilter>().mesh == null) {
                return;
            }
            highlighter = gameObject.AddComponent<Outline>();
        }
        isHighlighted = false;
        updateHighlight();
        // highlighter.enabled = false;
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


    public void setInteractible(bool newValue) {
        canInteract = newValue;
        if (!canInteract) {
            //GameObject.FindWithTag("Player").GetComponent<Character>().removeInteractible(gameObject);
            highlighter.enabled = false;
        }
    }
}
