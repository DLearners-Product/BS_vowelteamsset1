using UnityEngine;
using System.Runtime.InteropServices;

namespace DLearners.WhiteLabe
{
    public class MobileKeyboard : MonoBehaviour
    {
#if UNITY_WEBGL && !UNITY_EDITOR
    [DllImport("__Internal")]
    private static extern void FocusMobileInput();
#endif

        public void OpenKeyboard()
        {
#if UNITY_WEBGL && !UNITY_EDITOR
        FocusMobileInput();
#endif
        }
    }
}