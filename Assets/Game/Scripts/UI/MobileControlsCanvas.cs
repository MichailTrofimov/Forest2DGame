using System.Runtime.InteropServices;
using UnityEngine;

[ExecuteAlways]
public sealed class MobileControlsCanvas : MonoBehaviour
{
#if UNITY_WEBGL && !UNITY_EDITOR
    [DllImport("__Internal")]
    private static extern int ForestQuest_IsMobileBrowser();
#endif

    private void Awake()
    {
#if EnvirData_yg
        YG.YG2.onGetSDKData += RefreshVisibility;
#endif
    }

    private void Start()
    {
        // Buttons and their pixel sprites are authored in the scene/prefab.
        // Do not create, resize, recolor, or replace them at runtime.
        RefreshVisibility();
    }

    private void OnEnable()
    {
        // Keep the authored controls visible in the editor for layout and
        // touch simulation. This only toggles existing children.
        if (!Application.isPlaying)
        {
            SetMovementButtonVisible("Left", true);
            SetMovementButtonVisible("Right", true);
            SetMovementButtonVisible("Jump", true);
            SetMovementButtonVisible("Interact", true);
        }
    }

    private void OnDestroy()
    {
#if EnvirData_yg
        YG.YG2.onGetSDKData -= RefreshVisibility;
#endif
    }

    private void RefreshVisibility()
    {
#if UNITY_EDITOR
        bool touchDevice = true;
#elif UNITY_WEBGL
        // Input.touchSupported may be true on desktop browsers and
        // touchscreen laptops, so use the browser's actual device class.
        bool touchDevice = ForestQuest_IsMobileBrowser() != 0;
#else
        bool touchDevice = Application.isMobilePlatform ||
                           Input.touchSupported ||
                           SystemInfo.deviceType == DeviceType.Handheld;
#endif
#if EnvirData_yg
        // The SDK classification is available after SDK data arrives and is
        // useful for tablets whose browser user-agent is desktop-like.
        touchDevice |= YG.YG2.envir.isMobile || YG.YG2.envir.isTablet;
#endif

        SetMovementButtonVisible("Left", touchDevice);
        SetMovementButtonVisible("Right", touchDevice);
        SetMovementButtonVisible("Jump", touchDevice);
        SetMovementButtonVisible("Interact", touchDevice);
        // Stop is intentionally never touched: it is a normal always-visible
        // scene button on both desktop and mobile.
    }

    private void SetMovementButtonVisible(string childName, bool visible)
    {
        Transform child = transform.Find(childName);
        if (child != null)
            child.gameObject.SetActive(visible);
    }
}
