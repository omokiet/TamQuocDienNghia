using System;
using TamQuoc.Core;
using UnityEngine;
using UnityEngine.InputSystem;

namespace TamQuoc.Player
{
    public class GameInputReader : MonoBehaviour
    {
        public float MoveX { get; private set; }
        public bool IsRunHeld { get; private set; }
        public bool IsShieldHeld { get; private set; }
        public bool IsJumpHeld { get; private set; }

        public event Action JumpPressed;
        public event Action JumpReleased;
        public event Action AttackPressed;

        private InputAction moveAction;
        private InputAction runAction;
        private InputAction jumpAction;
        private InputAction attackAction;
        private InputAction shieldAction;

        private bool touchLeft;
        private bool touchRight;
        private bool touchShield;
        private bool touchJumpHeld;

        private void Awake()
        {
            moveAction = new InputAction("Move", InputActionType.Value);
            moveAction.AddCompositeBinding("1DAxis")
                .With("Negative", "<Keyboard>/a")
                .With("Positive", "<Keyboard>/d");
            moveAction.AddCompositeBinding("1DAxis")
                .With("Negative", "<Keyboard>/leftArrow")
                .With("Positive", "<Keyboard>/rightArrow");
            moveAction.AddBinding("<Gamepad>/leftStick/x");
            moveAction.AddBinding("<Gamepad>/dpad/x");

            runAction = new InputAction("Run", InputActionType.Button);
            runAction.AddBinding("<Keyboard>/leftShift");
            runAction.AddBinding("<Gamepad>/leftShoulder");

            jumpAction = new InputAction("Jump", InputActionType.Button);
            jumpAction.AddBinding("<Keyboard>/space");
            jumpAction.AddBinding("<Gamepad>/buttonSouth");
            jumpAction.performed += HandleJumpPerformed;
            jumpAction.canceled += HandleJumpCanceled;

            attackAction = new InputAction("Attack", InputActionType.Button);
            attackAction.AddBinding("<Keyboard>/j");
            attackAction.AddBinding("<Keyboard>/z");
            attackAction.AddBinding("<Keyboard>/f");
            attackAction.AddBinding("<Gamepad>/buttonWest");
            attackAction.performed += HandleAttackPerformed;

            shieldAction = new InputAction("Shield", InputActionType.Button);
            shieldAction.AddBinding("<Keyboard>/k");
            shieldAction.AddBinding("<Keyboard>/x");
            shieldAction.AddBinding("<Gamepad>/buttonEast");
        }

        private void OnEnable()
        {
            moveAction.Enable();
            runAction.Enable();
            jumpAction.Enable();
            attackAction.Enable();
            shieldAction.Enable();
        }

        private void OnDisable()
        {
            moveAction.Disable();
            runAction.Disable();
            jumpAction.Disable();
            attackAction.Disable();
            shieldAction.Disable();
        }

        private void OnDestroy()
        {
            if (jumpAction != null)
            {
                jumpAction.performed -= HandleJumpPerformed;
                jumpAction.canceled -= HandleJumpCanceled;
                jumpAction.Dispose();
            }

            if (attackAction != null)
            {
                attackAction.performed -= HandleAttackPerformed;
                attackAction.Dispose();
            }

            moveAction?.Dispose();
            runAction?.Dispose();
            shieldAction?.Dispose();
        }

        private bool IsInputBlocked =>
            Time.timeScale <= 0f || (GameManager.Instance != null && GameManager.Instance.IsGameplayBlocked);

        private void Update()
        {
            if (IsInputBlocked)
            {
                MoveX = 0f;
                IsRunHeld = false;
                IsShieldHeld = false;
                IsJumpHeld = false;
                return;
            }

            float keyboardMove = moveAction.ReadValue<float>();
            float touchMove = (touchRight ? 1f : 0f) - (touchLeft ? 1f : 0f);
            MoveX = Mathf.Abs(touchMove) > 0.01f ? touchMove : keyboardMove;

            bool touchMoving = Mathf.Abs(touchMove) > 0.01f;
            IsRunHeld = runAction.IsPressed() || touchMoving;
            IsShieldHeld = shieldAction.IsPressed() || touchShield;
            IsJumpHeld = jumpAction.IsPressed() || touchJumpHeld;
        }

        private void HandleJumpPerformed(InputAction.CallbackContext _)
        {
            if (!IsInputBlocked) JumpPressed?.Invoke();
        }

        private void HandleJumpCanceled(InputAction.CallbackContext _) => JumpReleased?.Invoke();

        private void HandleAttackPerformed(InputAction.CallbackContext _)
        {
            if (!IsInputBlocked) AttackPressed?.Invoke();
        }

        public void SetTouchLeft(bool pressed) => touchLeft = pressed;
        public void SetTouchRight(bool pressed) => touchRight = pressed;
        public void SetTouchShield(bool pressed) => touchShield = pressed;

        public void TriggerTouchJumpDown()
        {
            if (IsInputBlocked) return;
            touchJumpHeld = true;
            JumpPressed?.Invoke();
        }

        public void TriggerTouchJumpUp()
        {
            touchJumpHeld = false;
            JumpReleased?.Invoke();
        }

        public void TriggerTouchAttack()
        {
            if (IsInputBlocked) return;
            AttackPressed?.Invoke();
        }
    }
}
