using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

namespace OreMiningGame
{
    public class MiningInputController : MonoBehaviour
    {
        public event Action<Vector2> OnMineClickWorld;

        [Header("Camera Reference")]
        public Camera targetCamera;

        private InputActionMap gameplayMap;
        private InputAction pointerPositionAction;
        private InputAction mineClickAction;
        private bool inputEnabled;

        private void Awake()
        {
            if (targetCamera == null)
            {
                targetCamera = Camera.main;
            }

            gameplayMap = new InputActionMap("MiningGameplay");
            pointerPositionAction = gameplayMap.AddAction("PointerPosition", InputActionType.Value, "<Pointer>/position");
            mineClickAction = gameplayMap.AddAction("MineClick", InputActionType.Button);
            mineClickAction.AddBinding("<Mouse>/leftButton");
            mineClickAction.AddBinding("<Touchscreen>/primaryTouch/press");
            mineClickAction.performed += HandleMinePerformed;
        }

        private void OnEnable()
        {
            if (inputEnabled && gameplayMap != null)
            {
                gameplayMap.Enable();
            }
        }

        private void OnDisable()
        {
            if (gameplayMap != null)
            {
                gameplayMap.Disable();
            }
        }

        private void OnDestroy()
        {
            if (mineClickAction != null)
            {
                mineClickAction.performed -= HandleMinePerformed;
            }
            gameplayMap?.Dispose();
        }

        public void SetMiningInputActive(bool active)
        {
            inputEnabled = active;
            if (gameplayMap == null)
            {
                return;
            }

            if (active)
            {
                gameplayMap.Enable();
            }
            else
            {
                gameplayMap.Disable();
            }
        }

        public Vector2 GetPointerWorldPosition()
        {
            if (targetCamera == null)
            {
                targetCamera = Camera.main;
            }

            Vector2 screenPos = pointerPositionAction != null
                ? pointerPositionAction.ReadValue<Vector2>()
                : Vector2.zero;

            if (targetCamera == null)
            {
                return Vector2.zero;
            }

            float depth = Mathf.Abs(targetCamera.transform.position.z);
            Vector3 world = targetCamera.ScreenToWorldPoint(new Vector3(screenPos.x, screenPos.y, depth));
            return new Vector2(world.x, world.y);
        }

        private void HandleMinePerformed(InputAction.CallbackContext context)
        {
            if (!inputEnabled)
            {
                return;
            }

            if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject())
            {
                return;
            }

            OnMineClickWorld?.Invoke(GetPointerWorldPosition());
        }
    }
}
