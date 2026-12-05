using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

// Вращение игрока и камеры мышью (ПКМ), подъём камеры колесом/Space.
public class PlayerMouseLook : MonoBehaviour
{
    public Transform cameraTransform;
    public float sensitivity = 0.15f;
    public float minPitch = -80f;
    public float maxPitch = 80f;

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

        // Подъём/опускание камеры: колесо мыши, Space — вверх, Ctrl/C — вниз
        float scroll = 0f;
        bool raise = false;
        bool lower = false;
#if ENABLE_INPUT_SYSTEM
        var mouse = Mouse.current;
        if (mouse != null) scroll = mouse.scroll.ReadValue().y;
        var keyboard = Keyboard.current;
        if (keyboard != null)
        {
            raise = keyboard.spaceKey.isPressed;
            lower = keyboard.leftCtrlKey.isPressed || keyboard.cKey.isPressed;
        }
#else
        scroll = Input.mouseScrollDelta.y * 120f;
        raise = Input.GetKey(KeyCode.Space);
        lower = Input.GetKey(KeyCode.LeftControl) || Input.GetKey(KeyCode.C);
#endif

        if (Mathf.Abs(scroll) > 0.01f)
        {
            cameraHeight = Mathf.Clamp(cameraHeight + scroll * 0.01f, 0f, 14f);
        }
        if (raise) cameraHeight = Mathf.Min(14f, cameraHeight + 6f * Time.deltaTime);
        if (lower) cameraHeight = Mathf.Max(0f, cameraHeight - 6f * Time.deltaTime);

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
