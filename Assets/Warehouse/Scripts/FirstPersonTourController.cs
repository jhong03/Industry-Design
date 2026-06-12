// FirstPersonTourController.cs
// -----------------------------------------------------------------------------
// A simple first-person walkthrough controller for touring the generated factory.
//   WASD / arrows : move        Mouse : look
//   Shift         : sprint      Space : jump (walk) / ascend (fly)
//   Ctrl          : descend (fly mode)
//   F             : toggle FLY mode (float through the building / up to the roof)
//   Esc           : release the mouse cursor   |   Left-click : recapture it
//
// Works with either input backend: it uses the new Input System when enabled
// (ENABLE_INPUT_SYSTEM) and falls back to the legacy Input Manager otherwise, so
// it compiles regardless of the project's Active Input Handling setting.
//
// Add it via the menu:  Industry Design ▸ Add Tour Player (First Person)
// -----------------------------------------------------------------------------

using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

namespace Unity.Templates.IndustryFundamentals
{
    [RequireComponent(typeof(CharacterController))]
    public class FirstPersonTourController : MonoBehaviour
    {
        [Header("Walking")]
        public float walkSpeed = 4f;
        public float sprintSpeed = 9f;
        public float jumpHeight = 1.2f;
        public float gravity = -18f;

        [Header("Looking")]
        public float lookSensitivity = 0.12f;   // degrees per pixel of mouse movement
        public float pitchClamp = 85f;

        [Header("Fly mode")]
        public float flySpeed = 10f;
        public float flySprintSpeed = 22f;
        public bool startFlying = false;

        private CharacterController _cc;
        private Camera _cam;
        private float _pitch;
        private float _yaw;
        private float _verticalVel;
        private bool _flying;

        // One frame's worth of input, filled by whichever backend is active.
        private struct Frame
        {
            public Vector2 move;     // x = strafe, y = forward
            public Vector2 look;     // mouse delta (pixels)
            public bool sprint;
            public bool jumpHeld;
            public bool jumpPressed;
            public bool descend;
            public bool toggleFly;
            public bool releaseCursor;
            public bool recapture;
        }

        private void Awake()
        {
            _cc = GetComponent<CharacterController>();
            _cam = GetComponentInChildren<Camera>();
            Vector3 e = transform.eulerAngles;
            _yaw = e.y;
            _pitch = _cam != null ? _cam.transform.localEulerAngles.x : 0f;
            if (_pitch > 180f) _pitch -= 360f;
            _flying = startFlying;
        }

        private void OnEnable() => SetCursor(true);
        private void OnDisable() => SetCursor(false);

        private void Update()
        {
            Frame f = ReadInput();

            if (f.toggleFly) _flying = !_flying;
            if (f.releaseCursor) SetCursor(false);
            if (f.recapture) SetCursor(true);

            // Only steer the view while the cursor is captured.
            if (Cursor.lockState == CursorLockMode.Locked)
            {
                _yaw += f.look.x * lookSensitivity;
                _pitch = Mathf.Clamp(_pitch - f.look.y * lookSensitivity, -pitchClamp, pitchClamp);
            }
            transform.rotation = Quaternion.Euler(0f, _yaw, 0f);
            if (_cam != null) _cam.transform.localRotation = Quaternion.Euler(_pitch, 0f, 0f);

            Vector3 wish = transform.right * f.move.x + transform.forward * f.move.y;
            wish = Vector3.ClampMagnitude(wish, 1f);

            if (_flying)
            {
                float speed = f.sprint ? flySprintSpeed : flySpeed;
                float vertical = (f.jumpHeld ? 1f : 0f) - (f.descend ? 1f : 0f);
                Vector3 vel = wish * speed + Vector3.up * vertical * speed;
                _cc.Move(vel * Time.deltaTime);
                _verticalVel = 0f;
            }
            else
            {
                float speed = f.sprint ? sprintSpeed : walkSpeed;
                if (_cc.isGrounded)
                {
                    _verticalVel = -1f; // keep glued to the ground
                    if (f.jumpPressed) _verticalVel = Mathf.Sqrt(jumpHeight * -2f * gravity);
                }
                else
                {
                    _verticalVel += gravity * Time.deltaTime;
                }
                Vector3 vel = wish * speed + Vector3.up * _verticalVel;
                _cc.Move(vel * Time.deltaTime);
            }
        }

        private static void SetCursor(bool locked)
        {
            Cursor.lockState = locked ? CursorLockMode.Locked : CursorLockMode.None;
            Cursor.visible = !locked;
        }

        private Frame ReadInput()
        {
            var f = new Frame();
#if ENABLE_INPUT_SYSTEM
            var kb = Keyboard.current;
            var mouse = Mouse.current;
            if (kb != null)
            {
                if (kb.aKey.isPressed || kb.leftArrowKey.isPressed) f.move.x -= 1f;
                if (kb.dKey.isPressed || kb.rightArrowKey.isPressed) f.move.x += 1f;
                if (kb.wKey.isPressed || kb.upArrowKey.isPressed) f.move.y += 1f;
                if (kb.sKey.isPressed || kb.downArrowKey.isPressed) f.move.y -= 1f;
                f.sprint = kb.leftShiftKey.isPressed || kb.rightShiftKey.isPressed;
                f.jumpHeld = kb.spaceKey.isPressed;
                f.jumpPressed = kb.spaceKey.wasPressedThisFrame;
                f.descend = kb.leftCtrlKey.isPressed || kb.rightCtrlKey.isPressed;
                f.toggleFly = kb.fKey.wasPressedThisFrame;
                f.releaseCursor = kb.escapeKey.wasPressedThisFrame;
            }
            if (mouse != null)
            {
                f.look = mouse.delta.ReadValue();
                f.recapture = mouse.leftButton.wasPressedThisFrame;
            }
#else
            f.move.x = Input.GetAxisRaw("Horizontal");
            f.move.y = Input.GetAxisRaw("Vertical");
            f.look = new Vector2(Input.GetAxisRaw("Mouse X"), Input.GetAxisRaw("Mouse Y")) * 12f;
            f.sprint = Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift);
            f.jumpHeld = Input.GetKey(KeyCode.Space);
            f.jumpPressed = Input.GetKeyDown(KeyCode.Space);
            f.descend = Input.GetKey(KeyCode.LeftControl) || Input.GetKey(KeyCode.RightControl);
            f.toggleFly = Input.GetKeyDown(KeyCode.F);
            f.releaseCursor = Input.GetKeyDown(KeyCode.Escape);
            f.recapture = Input.GetMouseButtonDown(0);
#endif
            return f;
        }
    }
}
