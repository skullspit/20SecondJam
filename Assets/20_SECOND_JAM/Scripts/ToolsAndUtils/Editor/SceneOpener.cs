using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

 /// <summary>
    /// A class that adds a button on scene view to easily move between scenes
    /// </summary>
    [InitializeOnLoad] // Automatically runs the static constructor when the editor loads
    public class SceneOpener : Editor
    {
        static SceneOpener()
        {
            // Subscribe to the SceneView.duringSceneGui event when the editor initializes
            SceneView.duringSceneGui += OnScene;
        }

        private static void OnScene(SceneView sceneview)
        {
            Handles.BeginGUI();

            // Create a button in the top-left corner of the SceneView
            if (GUI.Button(new Rect(10, 10, 80, 25), "Scenes"))
            {
                // Find all scene assets within the specified folder
                var guids = AssetDatabase.FindAssets("t:scene", new[] { "Assets/20_SECOND_JAM/Scenes" });
                var scenes = guids.
                    Select(x => AssetDatabase.GUIDToAssetPath(x)).OrderBy(x => x);

                // Create a context menu to list the scenes
                GenericMenu menu = new GenericMenu();
                // Tracks the current directory for adding separators
                var currentPath = "";


                foreach (var scene in scenes)
                {
                    // Get the directory of the scene
                    var sceneDir = Path.GetDirectoryName(scene);

                    // Add a separator if the directory changes
                    if (currentPath != sceneDir)
                    {
                        menu.AddSeparator("");
                        currentPath = sceneDir;
                    }

                    // Get the scene name without its extension
                    var sceneName = Path.GetFileNameWithoutExtension(scene);

                    // Add the scene as an item in the menu
                    menu.AddItem(new GUIContent(sceneName), false, OnSceneSelect, scene);
                }
                menu.ShowAsContext();
            }
            Handles.EndGUI();
        }

        // Callback method for when a scene is selected from the menu
        private static void OnSceneSelect(object scenePath)
        {
            // Cast the passed object to a string
            var path = (string)scenePath;

            // If the application is running open the scene
            if (Application.isPlaying)
                UnityEngine.SceneManagement.SceneManager.LoadScene(path);
            else
                EditorSceneManager.OpenScene(path, OpenSceneMode.Single);
        }
    }