using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections.Generic;
using System;

public class Character : MonoBehaviour {

    /* public List<GameObject> interactibles = new List<GameObject>(); */
    public float highlightFrequency = 1f;
    float nextHighlight;
    /* public GameObject closest; */

    public FlexibleInventory backpack;

    public GameObject viewer;

    public GameObject handIcon;

    public static event Action<ItemObject, int> OnPickupEvent;

    public GameObject targetObject;
    /* public void OnTriggerEnter (Collider other) {
        var item  = other.GetComponent<Item>();
        if (item) {
            backpack.addItem (item.item, 1);
            Destroy (other.gameObject);
        }
    } */

    /* private void OnApplicationQuit () {
        backpack.Container.Clear();
    } */

    void Start() {
        Physics.queriesHitTriggers = true;
        backpack.items = new List<InventorySlot>();
    }

    void Update() {
        //if (interactibles.Count < 1) { return; }
        if (Time.time >= nextHighlight) {
            /* getClosestInteractible().GetComponent<Interactible>().setHighlight(true);*/
            GetTarget();
            nextHighlight = Time.time + highlightFrequency;
        }

    }

    private void GetTarget() {
        RaycastHit hit;
        if (Physics.Raycast(viewer.transform.position, viewer.transform.TransformDirection(Vector3.forward), out hit, Mathf.Infinity, LayerMask.GetMask("Interactible"), QueryTriggerInteraction.Collide)) {
            GameObject newTarget = hit.collider.gameObject;
            if (targetObject == null) {
                targetObject = newTarget;
            }
            if (newTarget != targetObject) {
                targetObject.GetComponent<Interactible>().setHighlight(false);
                newTarget.GetComponent<Interactible>().setHighlight(true);
                targetObject = newTarget;
            }
            /* targetObject = hit.collider.gameObject; */

            ///               Debug.Log("looking at object: " + targetObject);

            targetObject.GetComponent<Interactible>().setHighlight(true);
            //targetObject.GetComponent<Outline>().enabled = true;

        } else {
            if (targetObject != null) {
                targetObject.GetComponent<Interactible>().setHighlight(false);
            }
            //                Debug.Log("not looking at anything");
            targetObject = null;
        }
        // handIcon.SetActive(targetObject != null);
        // Debug.DrawRay(viewer.transform.position, viewer.transform.TransformDirection(Vector3.forward) * 5f);
    }

    public void OnInteract(InputAction.CallbackContext context) {
        //Debug.Log("key E pressed in phase " + context.phase+", started = "+context.started);
        if (!context.started) {
            return;
        }
        GetTarget();
        if (targetObject == null) { return; }
        if (targetObject.GetComponent<Interactible>().canInteract) {
            targetObject.GetComponent<Interactible>().interact(gameObject);
        }
    }

    public void getItem(ItemObject pickup, int amount) {
        if (pickup == null) {
            return;
        }
        Debug.Log("picked up " + pickup.name);
        OnPickupEvent(pickup, amount);
        //backpack.addItem(pickup, 1);
        /* if (OnPickupEvent != null) {
            OnPickupEvent(pickup, 1);
        } */
    }

    public void getItem(ItemObject pickup) {
        getItem(pickup, 1);
        if (pickup == null) {
            return;
        }
    }

    public void pickupItem(ItemObject newItem, int amount) {
        //Debug.Log("pickup event: "+newItem+", "+amount);
        backpack.addItem(newItem, amount);
    }
    private void OnEnable() {
        Character.OnPickupEvent += pickupItem;
    }
    private void OnDisable() {
        Character.OnPickupEvent -= pickupItem;

    }

    /* private float distanceTo(GameObject b) {
        GameObject a = gameObject;
        return Vector3.Distance(a.transform.position, b.transform.position);
    } */
}

/*  public GameObject getClosestInteractible() {
     if (interactibles.Count < 1) return null;
     GameObject originalClosest = null;
     if (closest != null) {
         originalClosest = closest;
     }

     closest = interactibles[0];
     for (int i = 0; i < interactibles.Count; i++) {
         if (distanceTo(closest) > distanceTo(interactibles[i])) {
             closest = interactibles[i];
         }
     }
     if (originalClosest == null) {
         closest.GetComponent<Interactible>().setHighlight(true);
     } else if (closest != originalClosest) {
         closest.GetComponent<Interactible>().setHighlight(true);
         originalClosest.GetComponent<Interactible>().setHighlight(false);
     }
     return closest;
 } */

/* public bool addInteractible(GameObject interactible) {
    if (!interactibles.Contains(interactible)) {
        interactibles.Add(interactible);
    }
    getClosestInteractible();
    return interactible == closest;
}

public void removeInteractible(GameObject interactible) {
    if (!interactibles.Contains(interactible)) {
        return;
    }
    interactibles.Remove(interactible);
    getClosestInteractible();
} */