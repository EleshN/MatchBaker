using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

//This framework was written by chatgpt
[CustomEditor(typeof(Environmental), true)]
public class EnvironmentChanger : Editor
{

    public override void OnInspectorGUI()
    {
        //Debug.Log("The relevant object for me (:D) is " + serializedObject.targetObject);
        serializedObject.Update();

        // Display the default inspector property fields
        DrawDefaultInspector();

        // Check if the sprite property has changed
        //EditorGUI.BeginChangeCheck();
        //EditorGUILayout.PropertyField(spriteProperty, true);
        //if (EditorGUI.EndChangeCheck())
        //{
        if (GUI.changed)
        {
            // Sprite property has changed, update the sprite in the scene view
            UpdateSceneViewSprite();
            serializedObject.ApplyModifiedProperties();
            EditorUtility.SetDirty(target);
            EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
            //Debug.Log("Changed sprite!");
        }


    }

    private void UpdateSceneViewSprite()
    {
        GameObject selectedGameObject = Selection.activeGameObject;
        if (selectedGameObject == null)
        {
            Debug.LogWarning("Editor issue: Gameobject not found");
            return;
        }

        Environmental componentScript = selectedGameObject.GetComponent<Environmental>();
        if (componentScript == null)
        {
            Debug.LogWarning("Editor issue: Environmental script not found");
            return;
        }

        SpriteRenderer spriteRenderer = componentScript.GetComponent<SpriteRenderer>();
        Sprite oldSprite = spriteRenderer.sprite;

        string spritename = componentScript.getSpriteName();
        spriteRenderer.sprite = componentScript.lookups.toDictionary()[spritename];
        componentScript.configureSprite();

        // Only reset when the sprite actually changed, not on every Inspector edit
        if (spriteRenderer.sprite != oldSprite)
        {
            ResetCollider(componentScript.GetComponent<PolygonCollider2D>(), spriteRenderer.sprite);
        }
    }

    private void ResetCollider(PolygonCollider2D polygon, Sprite sprite)
    {
        // No collider, or deliberately empty: leave it alone
        if (polygon == null || polygon.pathCount == 0 || sprite == null) return;

        Undo.RecordObject(polygon, "Reset sprite collider");

        List<Vector2> points = new List<Vector2>();
        polygon.pathCount = sprite.GetPhysicsShapeCount();
        for (int i = 0; i < polygon.pathCount; i++)
        {
            sprite.GetPhysicsShape(i, points);
            polygon.SetPath(i, points.ToArray());
        }

        PrefabUtility.RecordPrefabInstancePropertyModifications(polygon);
        EditorUtility.SetDirty(polygon);
    }
}

