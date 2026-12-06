using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

// Вращение игрока и камеры мышью (ПКМ). Пробел больше ничего не поднимает.
public class PlayerMouseLook : MonoBehaviour
{
    public Transform cameraTransform;
    public float sensitivity = 0.15f;
    public float minPitch = -80f;
    public float maxPitch = 80f;
    public float maxCameraLift = 14f;

    private float pitch = 0f;
    private Vector3 cameraBasePosition;
    private float cameraHeight;
    private bool heightInitialized;

    private void Update()
    {
        if (cameraTransform == null) return;

        if (!heightInitialized)
        {
            cameraBasePosition = cameraTransform.localPosition;
            heightInitialized = true;
        }

        // Высота камеры — только колесом мыши
        float scroll = 0f;
#if ENABLE_INPUT_SYSTEM
        var mouse = Mouse.current;
        if (mouse != null) scroll = mouse.scroll.ReadValue().y;
#else
        scroll = Input.mouseScrollDelta.y * 120f;
#endif
        if (Mathf.Abs(scroll) > 0.01f)
        {
            cameraHeight = Mathf.Clamp(cameraHeight + scroll * 0.01f, 0f, maxCameraLift);
        }
        cameraTransform.localPosition = cameraBasePosition + Vector3.up * cameraHeight;

#if ENABLE_INPUT_SYSTEM
        if (mouse == null || !mouse.rightButton.isPressed) return;
        Vector2 delta = mouse.delta.ReadValue();
#else
        if (!Input.GetMouseButton(1)) return;
        Vector2 delta = new Vector2(Input.GetAxis("Mouse X"), Input.GetAxis("Mouse Y")) * 10f;
#endif

        transform.Rotate(0f, delta.x * sensitivity, 0f, Space.World);

        pitch = Mathf.Clamp(pitch - delta.y * sensitivity, minPitch, maxPitch);
        cameraTransform.localRotation = Quaternion.Euler(pitch, 0f, 0f);
    }
}
