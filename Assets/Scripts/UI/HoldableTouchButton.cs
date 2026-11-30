using System;
using UnityEngine;
using UnityEngine.EventSystems;

namespace TamQuoc.UI
{
    public class HoldableTouchButton : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IPointerExitHandler
    {
        public event Action<bool> HoldChanged;
        public event Action Pressed;

        private bool isHeld;

        public void OnPointerDown(PointerEventData eventData)
        {
            isHeld = true;
            HoldChanged?.Invoke(true);
            Pressed?.Invoke();
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            Release();
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            Release();
        }

        private void OnDisable()
        {
            Release();
        }

        private void Release()
        {
            if (!isHeld)
            {
                return;
            }

            isHeld = false;
            HoldChanged?.Invoke(false);
        }
    }
}
