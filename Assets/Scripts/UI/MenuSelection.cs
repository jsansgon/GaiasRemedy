using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

namespace GaiasRemedy
{
    [DefaultExecutionOrder(1000)]
    public class MenuSelection : MonoBehaviour
    {
        private const float MouseMoveThreshold = 1f;

        private static GameObject remembered;

        public static bool UsingMouse { get; private set; }

        public static void Select(GameObject target)
        {
            remembered = target;
            if (EventSystem.current != null)
                EventSystem.current.SetSelectedGameObject(UsingMouse ? null : target);
        }

        public static void Clear()
        {
            remembered = null;
            if (EventSystem.current != null)
                EventSystem.current.SetSelectedGameObject(null);
        }

        private void LateUpdate()
        {
            EventSystem eventSystem = EventSystem.current;
            if (eventSystem == null)
                return;

            if (MouseMoved())
            {
                UsingMouse = true;
                GameObject selected = eventSystem.currentSelectedGameObject;
                if (selected != null)
                {
                    remembered = selected;
                    eventSystem.SetSelectedGameObject(null);
                }
                return;
            }

            if (!KeyOrButtonPressed())
                return;

            UsingMouse = false;
            if (eventSystem.currentSelectedGameObject == null && remembered != null && remembered.activeInHierarchy)
                eventSystem.SetSelectedGameObject(remembered);
        }

        private static bool MouseMoved()
        {
            Mouse mouse = Mouse.current;
            return mouse != null && mouse.delta.ReadValue().sqrMagnitude > MouseMoveThreshold;
        }

        private static bool KeyOrButtonPressed()
        {
            if (Keyboard.current != null && Keyboard.current.anyKey.wasPressedThisFrame)
                return true;

            Gamepad pad = Gamepad.current;
            if (pad == null)
                return false;

            return pad.dpad.up.wasPressedThisFrame || pad.dpad.down.wasPressedThisFrame
                || pad.dpad.left.wasPressedThisFrame || pad.dpad.right.wasPressedThisFrame
                || pad.buttonSouth.wasPressedThisFrame || pad.leftStick.ReadValue().sqrMagnitude > 0.25f;
        }
    }
}
