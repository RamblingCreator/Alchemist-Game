using UnityEngine;
using UnityEditor;


[System.Serializable]
public class InventorySlot {
        public int amount;

    public ItemObject item;

    public InventorySlot(ItemObject thing, int number) {
        item = thing;
        amount = number;
    }

    public void addToStack(int number) {
        amount += number;
    }
    public void updateSlot(ItemObject thing, int number) {
        item = thing;
        amount = number;
    }
}

/* [CustomPropertyDrawer(typeof(InventorySlot))]

public class InventorySlotDrawer : PropertyDrawer {
    public override void OnGUI(Rect position, SerializedProperty property, GUIContent label) {
        Debug.Log(property);
        // Using BeginProperty / EndProperty on the parent property means that prefab override logic works on the entire property.
        EditorGUI.BeginProperty(position, label, property);

        // Draw label
        position = EditorGUI.PrefixLabel(position, GUIUtility.GetControlID(FocusType.Passive), label);

        // Don't make child fields be indented
        var indent = EditorGUI.indentLevel;
        EditorGUI.indentLevel = 0;

        // Calculate rects
        EditorGUIUtility.labelWidth = 40;
        Debug.Log("width: " + position.width);
        float nameWidth = position.width*3 / 4;
        var nameRect = new Rect(position.x, position.y, nameWidth, position.height);
        var amountRect = new Rect(position.x + nameWidth, position.y, position.width -nameWidth, position.height);
        // var nameRect = new Rect(position.x + 90, position.y, position.width - 90, position.height);

        // Draw fields - passs GUIContent.none to each so they are drawn without labels
        EditorGUI.PropertyField(nameRect, property.FindPropertyRelative("item.name"), new GUIContent("Name: "));
        

        EditorGUIUtility.labelWidth = 15;

        EditorGUI.PropertyField(amountRect, property.FindPropertyRelative("amount"), new GUIContent("#: "));
        // EditorGUI.PropertyField(nameRect, property.FindPropertyRelative("name"), GUIContent.none);

        // Set indent back to what it was
        EditorGUI.indentLevel = indent;

        EditorGUI.EndProperty();
    }
}
 */