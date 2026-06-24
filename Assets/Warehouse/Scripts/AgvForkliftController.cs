// AgvForkliftController.cs
// -----------------------------------------------------------------------------
// Quick drive-around control for the AGV forklift fleet.
//   Left-click a forklift : select it      WASD / arrows : drive the selected one
//   W / S                 : forward / reverse
//   A / D                 : steer (turn in place while held)
//
// It bootstraps itself on Play (no scene setup needed): it spawns one manager,
// finds every GameObject whose name starts with "AGV_Forklift_", and lets you
// pick one with the mouse, then drive it. A small floating marker shows which
// forklift is currently selected.
//
// Works with either input backend (new Input System when ENABLE_INPUT_SYSTEM is
// defined, legacy Input Manager otherwise), matching FirstPersonTourController.
// -----------------------------------------------------------------------------

using System.Collections.Generic;
using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

namespace Unity.Templates.IndustryFundamentals
{
    public class AgvForkliftController : MonoBehaviour
    {
        [Header("Driving")]
        [Tooltip("Forward / reverse speed in metres per second.")]
        public float moveSpeed = 2.5f;
        [Tooltip("Steering rate in degrees per second.")]
        public float turnSpeed = 70f;

        [Header("Selection")]
        [Tooltip("Name prefix used to discover the forklifts in the scene.")]
        public string namePrefix = "AGV_Forklift_";
        [Tooltip("Max distance for the click-to-select raycast.")]
        public float pickDistance = 500f;

        [Header("Drive Camera (chase)")]
        [Tooltip("How far behind the forklift the camera sits.")]
        public float chaseDistance = 6f;
        [Tooltip("How high above the forklift the camera sits.")]
        public float chaseHeight = 3.2f;
        [Tooltip("Height of the point the camera looks at on the forklift.")]
        public float chaseLookHeight = 1.2f;
        [Tooltip("Camera follow smoothing (higher = snappier).")]
        public float chaseLerp = 8f;

        private readonly List<Transform> _forklifts = new List<Transform>();
        private Transform _selected;
        private Transform _marker;

        // Drive-mode camera + the player controller we temporarily disable.
        private Camera _driveCam;
        private MonoBehaviour _playerController;
        private bool _driving;

        // ---- bootstrap: spawn one manager automatically when the scene plays ----
        private static AgvForkliftController _instance;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void Bootstrap()
        {
            if (_instance != null) return;
            var go = new GameObject("AGV Forklift Controller");
            _instance = go.AddComponent<AgvForkliftController>();
        }

        private void Start()
        {
            FindForklifts();
            if (_forklifts.Count == 0)
            {
                // Nothing to drive in this scene - don't linger.
                if (_instance == this) _instance = null;
                Destroy(gameObject);
                return;
            }
            BuildMarker();
            BuildDriveCamera();
#if UNITY_2022_2_OR_NEWER
            _playerController = FindAnyObjectByType<FirstPersonTourController>();
#else
            _playerController = FindObjectOfType<FirstPersonTourController>();
#endif
        }

        private void BuildDriveCamera()
        {
            var go = new GameObject("AGV Drive Camera");
            _driveCam = go.AddComponent<Camera>();
            _driveCam.tag = "MainCamera";   // so Camera.main / click-picking use it while driving
            _driveCam.depth = 1000f;        // render on top of the player camera
            _driveCam.nearClipPlane = 0.05f;
            _driveCam.enabled = false;      // off until a forklift is selected
        }

        private void FindForklifts()
        {
            _forklifts.Clear();
#if UNITY_2022_2_OR_NEWER
            var all = FindObjectsByType<Transform>(FindObjectsInactive.Exclude);
#else
            var all = FindObjectsOfType<Transform>();
#endif
            foreach (var t in all)
                if (t.name.StartsWith(namePrefix))
                    _forklifts.Add(t);
        }

        private void Update()
        {
            ReadInput(out Vector2 move, out bool clicked, out Vector2 clickPos, out bool escape);

            if (escape) { ReturnToPlayer(); return; }

            if (clicked) TrySelect(clickPos);

            if (_selected == null) return;

            // Steer in place; W/S translates along the forklift's own forward axis.
            if (Mathf.Abs(move.x) > 0.01f)
                _selected.Rotate(0f, move.x * turnSpeed * Time.deltaTime, 0f);

            if (Mathf.Abs(move.y) > 0.01f)
            {
                Vector3 step = _selected.forward * (move.y * moveSpeed * Time.deltaTime);
                step.y = 0f; // keep the truck on the floor
                _selected.position += step;
            }
        }

        private void TrySelect(Vector2 screenPos)
        {
            // While driving, pick through the on-screen chase camera; otherwise the player's.
            Camera cam = (_driving && _driveCam != null) ? _driveCam : Camera.main;
#if UNITY_2022_2_OR_NEWER
            if (cam == null) cam = FindAnyObjectByType<Camera>();
#else
            if (cam == null) cam = FindObjectOfType<Camera>();
#endif
            if (cam == null) return;

            Ray ray = cam.ScreenPointToRay(screenPos);
            if (!Physics.Raycast(ray, out RaycastHit hit, pickDistance)) return;

            Transform root = ForkliftRootOf(hit.collider.transform);
            if (root != null) Select(root);
        }

        // Walk up from whatever collider we hit to the named forklift root.
        private Transform ForkliftRootOf(Transform t)
        {
            for (Transform c = t; c != null; c = c.parent)
                if (c.name.StartsWith(namePrefix))
                    return c;
            return null;
        }

        private void Select(Transform forklift)
        {
            _selected = forklift;
            if (_marker != null)
            {
                _marker.SetParent(_selected, false);
                _marker.localPosition = new Vector3(0f, 3.4f, 0.2f);
            }
            EnterDriveMode();
            SnapDriveCamera();
        }

        // Hand control to the forklift: stop the player walking and switch the view.
        private void EnterDriveMode()
        {
            if (_driving) return;
            _driving = true;
            if (_playerController != null) _playerController.enabled = false; // halts walking + frees the cursor
            if (_driveCam != null) _driveCam.enabled = true;
        }

        // Esc: give control back to the player and restore their camera.
        private void ReturnToPlayer()
        {
            if (!_driving) return;
            _driving = false;
            _selected = null;
            if (_driveCam != null) _driveCam.enabled = false;
            if (_playerController != null) _playerController.enabled = true;  // resumes walking + recaptures the cursor
        }

        private void SnapDriveCamera()
        {
            if (_driveCam == null || _selected == null) return;
            _driveCam.transform.position = DesiredCamPosition();
            AimDriveCamera();
        }

        private Vector3 DesiredCamPosition()
        {
            return _selected.position - _selected.forward * chaseDistance + Vector3.up * chaseHeight;
        }

        private void AimDriveCamera()
        {
            Vector3 lookAt = _selected.position + Vector3.up * chaseLookHeight;
            Vector3 dir = lookAt - _driveCam.transform.position;
            if (dir.sqrMagnitude > 0.0001f)
                _driveCam.transform.rotation = Quaternion.LookRotation(dir);
        }

        private void BuildMarker()
        {
            _marker = GameObject.CreatePrimitive(PrimitiveType.Sphere).transform;
            _marker.name = "AGV_SelectionMarker";
            var col = _marker.GetComponent<Collider>();
            if (col != null) Destroy(col);
            _marker.localScale = new Vector3(0.4f, 0.4f, 0.4f);

            var mr = _marker.GetComponent<MeshRenderer>();
            if (mr != null) mr.sharedMaterial = MakeMarkerMaterial();

            _marker.gameObject.SetActive(false);
            // shown once a forklift is selected (re-parented in Select)
        }

        private static Material MakeMarkerMaterial()
        {
            // Bright, unlit so it reads clearly regardless of lighting / pipeline.
            Shader sh = Shader.Find("Universal Render Pipeline/Unlit");
            if (sh == null) sh = Shader.Find("Unlit/Color");
            if (sh == null) sh = Shader.Find("Sprites/Default");
            var m = new Material(sh) { name = "AGV_MarkerMat" };
            var c = new Color(1f, 0.85f, 0.1f);
            if (m.HasProperty("_BaseColor")) m.SetColor("_BaseColor", c);
            if (m.HasProperty("_Color")) m.SetColor("_Color", c);
            return m;
        }

        private void LateUpdate()
        {
            // Keep the marker visible only while something is selected.
            if (_marker != null)
                _marker.gameObject.SetActive(_selected != null);

            // Chase the selected forklift while driving.
            if (_driving && _selected != null && _driveCam != null)
            {
                float t = 1f - Mathf.Exp(-chaseLerp * Time.deltaTime);
                _driveCam.transform.position =
                    Vector3.Lerp(_driveCam.transform.position, DesiredCamPosition(), t);
                AimDriveCamera();
            }
        }

        private void ReadInput(out Vector2 move, out bool clicked, out Vector2 clickPos, out bool escape)
        {
            move = Vector2.zero;
            clicked = false;
            clickPos = Vector2.zero;
            escape = false;
#if ENABLE_INPUT_SYSTEM
            var kb = Keyboard.current;
            var mouse = Mouse.current;
            if (kb != null)
            {
                if (kb.aKey.isPressed || kb.leftArrowKey.isPressed) move.x -= 1f;
                if (kb.dKey.isPressed || kb.rightArrowKey.isPressed) move.x += 1f;
                if (kb.wKey.isPressed || kb.upArrowKey.isPressed) move.y += 1f;
                if (kb.sKey.isPressed || kb.downArrowKey.isPressed) move.y -= 1f;
                escape = kb.escapeKey.wasPressedThisFrame;
            }
            if (mouse != null)
            {
                clicked = mouse.leftButton.wasPressedThisFrame;
                clickPos = mouse.position.ReadValue();
            }
#else
            move.x = Input.GetAxisRaw("Horizontal");
            move.y = Input.GetAxisRaw("Vertical");
            clicked = Input.GetMouseButtonDown(0);
            clickPos = Input.mousePosition;
            escape = Input.GetKeyDown(KeyCode.Escape);
#endif
        }

        private void OnGUI()
        {
            string label = _driving
                ? "Driving: " + _selected.name + "   (WASD to move, click another forklift to switch, Esc to exit)"
                : "Click an AGV forklift to drive it";
            GUI.Label(new Rect(12, 12, 760, 22), label);
        }
    }
}
