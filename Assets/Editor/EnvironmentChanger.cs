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
        serializedObject.Update();

        // Display the default inspector property fields
        DrawDefaultInspector();

        if (GUI.changed)
        {
            // Something changed, so update the sprite in the scene view
            UpdateSceneViewSprite();
            serializedObject.ApplyModifiedProperties();
            EditorUtility.SetDirty(target);

            // Scenes can't be marked dirty during Play mode
            if (!Application.isPlaying)
            {
                EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
            }
        }
    }

    private void UpdateSceneViewSprite()
    {
        // false = only reset the collider if the sprite actually changed
        ((Environmental)target).RefreshSprite(false);
    }
}