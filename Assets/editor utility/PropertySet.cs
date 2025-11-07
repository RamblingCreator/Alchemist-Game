using UnityEngine;
//#if UNITY_EDITOR
using UnityEditor;
//#endif
using System.Reflection;

[System.AttributeUsage(System.AttributeTargets.Field)]
public class PropertySetAttribute : PropertyAttribute {
    public static float kDefaultButtonWidth = 120;

    public readonly string MethodName;


    public PropertySetAttribute() {
        
    }
}

/* #if UNITY_EDITOR */
[CustomPropertyDrawer(typeof(PropertySetAttribute))]
public class PropertySetDrawer : PropertyDrawer {
    //private MethodInfo _eventMethodInfo = null;

    public override void OnGUI(Rect position, SerializedProperty property, GUIContent label) {
        // Using BeginProperty / EndProperty on the parent property means that prefab override logic works on the entire property.
        EditorGUI.BeginProperty(position, label, property);

        // Draw label
        position = EditorGUI.PrefixLabel(position, GUIUtility.GetControlID(FocusType.Passive), label);

        // Don't make child fields be indented
        var indent = EditorGUI.indentLevel;
        EditorGUI.indentLevel = 0;

        // Calculate rects
        Debug.Log(property.type);
        bool hasNext = true;
        int i = 0;

        float elementWidth = 20f;

        while (hasNext) {
            var thisRect = new Rect(position.x + (elementWidth * i), position.y, elementWidth, position.height);
            EditorGUI.PropertyField(thisRect, property, GUIContent.none);
            i++;
            hasNext = property.Next(false);
        }
        /* int total = property.arraySize;
        for (int i = 0; i < total; i++) {
            var thisRect = new Rect(position.x + (position.width * i / total), position.y, position.width / total, position.height);
            EditorGUI.PropertyField(thisRect, property.GetArrayElementAtIndex(i), GUIContent.none);
        } */

        // Set indent back to what it was
        EditorGUI.indentLevel = indent;

        EditorGUI.EndProperty();
    }
}
//#endif

