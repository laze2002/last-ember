using LastEmber.World;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace LastEmber.Editor
{
    public static class SnowfieldScene
    {
        [MenuItem("Tools/Last Ember/Open snowfield")]
        public static void Open()
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            new GameObject("Snowfield").AddComponent<SnowfieldView>();
            Debug.Log("Snowfield ready. Enter Play mode to explore; save the scene if desired.");
        }
    }
}
