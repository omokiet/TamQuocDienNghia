using System;
using TMPro;
using UnityEngine.UI;

namespace TamQuoc.UI
{
    [Serializable]
    public struct UiTextField
    {
        public TMP_Text tmpText;
        public Text legacyText;

        public void SetText(string value)
        {
            if (tmpText != null)
            {
                tmpText.text = value;
            }

            if (legacyText != null)
            {
                legacyText.text = value;
            }
        }
    }
}
