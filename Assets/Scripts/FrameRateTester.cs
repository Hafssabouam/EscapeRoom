using UnityEngine;
using UnityEngine.InputSystem;

// Test: F1 = 30 FPS, F2 = 144 FPS
public class FrameRateTester : MonoBehaviour
{
    private void Update()
    {
        Keyboard keyboard = Keyboard.current;
        if (keyboard == null) return;

        if (keyboard.f1Key.wasPressedThisFrame) Apply(30);
        if (keyboard.f2Key.wasPressedThisFrame) Apply(144);
    }

    private void Apply(int frameRate)
    {
        QualitySettings.vSyncCount = 0;
        Application.targetFrameRate = frameRate;
        Debug.Log("Target frame rate: " + frameRate);
    }
}
