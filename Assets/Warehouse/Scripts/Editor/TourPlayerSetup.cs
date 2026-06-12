// TourPlayerSetup.cs
// -----------------------------------------------------------------------------
// Editor helper that drops a ready-to-use first-person "tour" player into the
// scene at the factory's main entrance, wires up a CharacterController + camera,
// and silences any duplicate AudioListeners so it just works on Play.
//
//   Menu: Industry Design ▸ Add Tour Player (First Person)
// -----------------------------------------------------------------------------

using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace Unity.Templates.IndustryFundamentals.EditorTools
{
    public static class TourPlayerSetup
    {
        private const string PlayerName = "TourPlayer";

        [MenuItem("Industry Design/Add Tour Player (First Person)")]
        public static void AddTourPlayer()
        {
            // Remove a previous rig so this is idempotent.
            var existing = GameObject.Find(PlayerName);
            if (existing != null) Object.DestroyImmediate(existing);

            // Root with a CharacterController sized like a standing person.
            var player = new GameObject(PlayerName);
            Undo.RegisterCreatedObjectUndo(player, "Add Tour Player");
            player.transform.position = new Vector3(40f, 1.0f, -42f);   // on the entrance road
            player.transform.rotation = Quaternion.Euler(0f, 0f, 0f);   // facing the building (north)

            var cc = player.AddComponent<CharacterController>();
            cc.height = 1.8f;
            cc.radius = 0.3f;
            cc.center = new Vector3(0f, 0.9f, 0f);
            cc.slopeLimit = 50f;
            cc.stepOffset = 0.4f;

            // Eye-level camera as a child.
            var camGO = new GameObject("PlayerCamera");
            camGO.transform.SetParent(player.transform, false);
            camGO.transform.localPosition = new Vector3(0f, 1.65f, 0f);
            var cam = camGO.AddComponent<Camera>();
            cam.depth = 100f;            // render on top of any existing scene camera
            cam.nearClipPlane = 0.05f;
            cam.tag = "MainCamera";
            camGO.AddComponent<AudioListener>();

            player.AddComponent<FirstPersonTourController>();

            // Avoid the "2 audio listeners" warning by disabling the others.
            foreach (var al in Object.FindObjectsByType<AudioListener>(FindObjectsSortMode.None))
                if (al.gameObject != camGO) al.enabled = false;

            Selection.activeGameObject = player;
            EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
            EditorGUIUtility.PingObject(player);

            Debug.Log("[TourPlayer] Added. Press Play, then use WASD + mouse to walk. " +
                      "Press F to fly (Space/Ctrl = up/down), Esc to free the mouse.");
        }
    }
}
