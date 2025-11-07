using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class HoverInfo : MonoBehaviour {
    public GameObject nameText;
    public GameObject descriptionText;


    private void OnEnable() {
        ItemSlot.OnHover += showHoverInfo;
        ItemSlot.OnSlotSelected += showHoverInfo;
    }

    private void OnDisable() {
        ItemSlot.OnHover -= showHoverInfo;
        ItemSlot.OnSlotSelected -= showHoverInfo;
    }
    void Update() {
        /* transform.position = Input.mousePosition; */
        /* Vector2 screenpos = input.Get<Vector2>();
        Vector3 camdis = new Vector3(screenpos.x, screenpos.y, cam.transform.position.y);
        mousepos = cam.ScreenToWorldPoint(camdis); */

        //Vector3 mousePosition = mousePositionReference.action.ReadValue<Vector2>();
        //Pointer p = 

        //transform.position = mainCam.ScreenToWorldPoint(Mouse.current.position);
    }

    public void onPoint(InputAction.CallbackContext context) {
        transform.position = context.ReadValue<Vector2>();
        Debug.Log("on point");
    }

    public void onPoint() {
        Debug.Log("on point");
    }

    void showHoverInfo(ItemSlot hoveredSlot) {

        if (hoveredSlot == null || hoveredSlot.item == null) {
            nameText.GetComponentInChildren<TextMeshProUGUI>().text = "";
            descriptionText.GetComponentInChildren<TextMeshProUGUI>().text = "";
            return;
        }
//        Debug.Log("mouse over " + hoveredSlot.item);

        nameText.GetComponentInChildren<TextMeshProUGUI>().text = hoveredSlot.item.name;
        descriptionText.GetComponentInChildren<TextMeshProUGUI>().text = hoveredSlot.item.description;
    }
}
