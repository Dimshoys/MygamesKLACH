using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

// Управление игроком: WASD, движение по льду с ограничением границ.
public class PlayerMovement : MonoBehaviour
{
    public const float DefaultLimit = 90f;

    public float speed = 6f;
    public float limit = DefaultLimit;

    private void Update()
    {
        Vector2 input = Vector2.zero;

#if ENABLE_INPUT_SYSTEM
        var keyboard = Keyboard.current;
        if (keyboard != null)
        {
            if (keyboard.aKey.isPressed) input.x -= 1f;
            if (keyboard.dKey.isPressed) input.x += 1f;
            if (keyboard.sKey.isPressed) input.y -= 1f;
            if (keyboard.wKey.isPressed) input.y += 1f;
        }
#else
        input.x = Input.GetAxisRaw("Horizontal");
        input.y = Input.GetAxisRaw("Vertical");
#endif

        if (input.sqrMagnitude < 0.01f) return;
        if (input.sqrMagnitude > 1f) input.Normalize();

        // Движение относительно поворота игрока
        Vector3 move = transform.right * input.x + transform.forward * input.y;
        move.y = 0f;

        Vector3 position = transform.position;
        position.x = Mathf.Clamp(position.x + move.x * speed * Time.deltaTime, -limit, limit);
        position.z = Mathf.Clamp(position.z + move.z * speed * Time.deltaTime, -limit, limit);
        transform.position = position;
    }
}
