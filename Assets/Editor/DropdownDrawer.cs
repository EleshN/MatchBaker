using System;
using UnityEditor;
using UnityEngine;

[CustomPropertyDrawer(typeof(DropdownAttribute))]
public class DropdownDrawer : PropertyDrawer
{
    public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
    {
        if (property.propertyType != SerializedPropertyType.String)
        {
            EditorGUI.PropertyField(position, property, label);
            return;
        }

        string[] options = ((DropdownAttribute)attribute).Options;
        int current = Array.IndexOf(options, property.stringValue);

        EditorGUI.BeginProperty(position, label, property);
        EditorGUI.BeginChangeCheck();
        int picked = EditorGUI.Popup(position, label.text, current, options);
        if (EditorGUI.EndChangeCheck())
        {
            property.stringValue = options[picked];
        }
        EditorGUI.EndProperty();
    }
}