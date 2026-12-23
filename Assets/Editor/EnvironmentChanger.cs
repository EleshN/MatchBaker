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
        //Debug.Log("Updating scene view sprite");
        // Perform the necessary actions to update the sprite in the scene view
        // You may need to access the GameObject or script component to update the sprite in the scene view
        // Get the currently selected GameObject in the scene
        GameObject selectedGameObject = Selection.activeGameObject;

        // Check if a GameObject is selected
        if (selectedGameObject != null)
        {
            // Get the component script attached to the selected GameObject
            Environmental componentScript = selectedGameObject.GetComponent<Environmental>();

            // Check if the component script is attached to the selected GameObject
            if (componentScript != null)
            {
                // Call the method to update the sprite in the scene view

                //Get the name of the sprite from the enum
                string spritename = componentScript.getSpriteName();
                //Get the sprite from the dictionary
                Sprite targetSprite = componentScript.lookups.toDictionary()[spritename];
                //Change the sprite out for the one specified in whichsprite
                //Debug.Log("Changing sprite of object " + selectedGameObject.name + " to sprite " + spritename);
                componentScript.gameObject.GetComponent<SpriteRenderer>().sprite = targetSprite;
                componentScript.gameObject.GetComponent<Environmental>().configureSprite();


            }
            else
            {
                Debug.LogWarning("Editor issue: Environmental script not found");
            }
        }
        else
        {
            Debug.LogWarning("Editor issue: Gameobject not found");
        }
    }
}

