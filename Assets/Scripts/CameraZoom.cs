using UnityEngine;
using UnityEngine.InputSystem;

public class CameraZoom : MonoBehaviour
{
    private Camera cam;

    [Header("Input Action")]
    public InputActionReference zoomActionReference;

    [Header("Orthographic Limits (Size)")]
    public float minOrthoZoom = 3f;
    public float maxOrthoZoom = 12f;

    [Header("Perspective Limits (FOV Degrees)")]
    public float minPerspectiveFOV = 20f;
    public float maxPerspectiveFOV = 75f;

    [Header("Speed Settings")]
    [Tooltip("How fast a single notch of the mouse scroll wheel zooms.")]
    public float mouseZoomSpeed = 3f;

    [Tooltip("How fast the gamepad analog stick zooms over time.")]
    public float gamepadZoomSpeed = 25f;

    [Tooltip("How smoothly the camera slides into position.")]
    public float zoomSmoothness = 15f;

    private float targetZoom;

    void Start()
    {
        cam = GetComponent<Camera>();

        if (cam == null)
        {
            Debug.LogError("CameraZoom script must be placed directly on a GameObject with a Camera component!");
            return;
        }

        if (cam.orthographic)
        {
            targetZoom = cam.orthographicSize;
        }
        else
        {
            targetZoom = cam.fieldOfView;
        }
    }

    private void OnEnable()
    {
        if (zoomActionReference != null && zoomActionReference.action != null)
        {
            zoomActionReference.action.Enable();
        }
    }

    void LateUpdate()
    {
        if (cam == null) return;

        if (zoomActionReference != null && zoomActionReference.action != null)
        {
            Vector2 zoomInput = zoomActionReference.action.ReadValue<Vector2>();

            // Only calculate if the player is actively providing input
            if (zoomInput.y != 0)
            {
                // DETECT INPUT TYPE: Mouse scroll wheels report huge delta values per tick (usually > 1 or < -1). 
                // Analog gamepad sticks report small, smooth, normalized decimal values <= 1.0.
                bool isMouseScroll = Mathf.Abs(zoomInput.y) > 1.1f;

                if (isMouseScroll)
                {
                    // Handle Mouse: Process as a clean, single step change
                    float scrollDirection = Mathf.Sign(zoomInput.y);
                    targetZoom -= scrollDirection * mouseZoomSpeed;
                }
                else
                {
                    // Handle Gamepad Stick: Process continuously using Time.deltaTime so frame rates don't break it
                    targetZoom -= zoomInput.y * gamepadZoomSpeed * Time.deltaTime;
                }

                // Clamp target values securely depending on camera perspective mode
                if (cam.orthographic)
                {
                    targetZoom = Mathf.Clamp(targetZoom, minOrthoZoom, maxOrthoZoom);
                }
                else
                {
                    targetZoom = Mathf.Clamp(targetZoom, minPerspectiveFOV, maxPerspectiveFOV);
                }
            }
        }

        // Smoothly interpolate the camera to the target view point
        if (cam.orthographic)
        {
            cam.orthographicSize = Mathf.Lerp(cam.orthographicSize, targetZoom, Time.deltaTime * zoomSmoothness);
        }
        else
        {
            cam.fieldOfView = Mathf.Lerp(cam.fieldOfView, targetZoom, Time.deltaTime * zoomSmoothness);
        }
    }
}
