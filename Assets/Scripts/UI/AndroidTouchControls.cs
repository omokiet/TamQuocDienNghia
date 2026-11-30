using TamQuoc.Player;
using UnityEngine;

namespace TamQuoc.UI
{
    public class AndroidTouchControls : MonoBehaviour
    {
        [SerializeField] private GameInputReader inputReader;
        [SerializeField] private HoldableTouchButton leftButton;
        [SerializeField] private HoldableTouchButton rightButton;
        [SerializeField] private HoldableTouchButton jumpButton;
        [SerializeField] private HoldableTouchButton attackButton;
        [SerializeField] private HoldableTouchButton shieldButton;
        [SerializeField] private bool showOnDesktopForTesting = true;

        private void Awake()
        {
            if (inputReader == null)
            {
                inputReader = FindFirstObjectByType<GameInputReader>();
            }

            bool shouldShow = Application.isMobilePlatform || showOnDesktopForTesting;
            gameObject.SetActive(shouldShow);
        }

        private void OnEnable()
        {
            if (leftButton != null) leftButton.HoldChanged += HandleLeft;
            if (rightButton != null) rightButton.HoldChanged += HandleRight;
            if (jumpButton != null) jumpButton.HoldChanged += HandleJump;
            if (attackButton != null) attackButton.Pressed += HandleAttack;
            if (shieldButton != null) shieldButton.HoldChanged += HandleShield;
        }

        private void OnDisable()
        {
            if (leftButton != null) leftButton.HoldChanged -= HandleLeft;
            if (rightButton != null) rightButton.HoldChanged -= HandleRight;
            if (jumpButton != null) jumpButton.HoldChanged -= HandleJump;
            if (attackButton != null) attackButton.Pressed -= HandleAttack;
            if (shieldButton != null) shieldButton.HoldChanged -= HandleShield;
        }

        private void HandleLeft(bool held) => ResolveInput()?.SetTouchLeft(held);
        private void HandleRight(bool held) => ResolveInput()?.SetTouchRight(held);
        private void HandleShield(bool held) => ResolveInput()?.SetTouchShield(held);
        private void HandleAttack() => ResolveInput()?.TriggerTouchAttack();

        private void HandleJump(bool held)
        {
            GameInputReader reader = ResolveInput();
            if (reader == null)
            {
                return;
            }

            if (held) reader.TriggerTouchJumpDown();
            else reader.TriggerTouchJumpUp();
        }

        private GameInputReader ResolveInput()
        {
            if (inputReader == null)
            {
                inputReader = FindFirstObjectByType<GameInputReader>();
            }
            return inputReader;
        }
    }
}
