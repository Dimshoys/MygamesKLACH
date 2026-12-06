using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

// Управление: WASD — ходьба, Space — прыжок, мышь — обзор.
// Высота подстраивается под лёд, ступени и набережную.
public class PlayerMovement : MonoBehaviour
{
    public const float DefaultLimit = 170f;
    public const float DefaultLimitZ = 330f;

    public float speed = 6f;
    public float limit = DefaultLimit;
    public float limitZ = DefaultLimitZ;
    public float bodyHalfHeight = 1f;
    public float jumpSpeed = 6.5f;
    public float gravity = 20f;

    private float verticalVelocity;
    private bool grounded;

    private void Awake()
    {
        if (limit <= 0f) limit = DefaultLimit;
        if (limitZ <= 0f) limitZ = DefaultLimitZ;
    }

    private void Update()
    {
        Vector2 input = Vector2.zero;
        bool jumpPressed = false;

#if ENABLE_INPUT_SYSTEM
        var keyboard = Keyboard.current;
        if (keyboard != null)
        {
            if (keyboard.aKey.isPressed) input.x -= 1f;
            if (keyboard.dKey.isPressed) input.x += 1f;
            if (keyboard.sKey.isPressed) input.y -= 1f;
            if (keyboard.wKey.isPressed) input.y += 1f;
            jumpPressed = keyboard.spaceKey.wasPressedThisFrame;
        }
#else
        input.x = Input.GetAxisRaw("Horizontal");
        input.y = Input.GetAxisRaw("Vertical");
        jumpPressed = Input.GetKeyDown(KeyCode.Space);
#endif

        Vector3 position = transform.position;

        if (input.sqrMagnitude > 0.01f)
        {
            if (input.sqrMagnitude > 1f) input.Normalize();

            Vector3 move = transform.right * input.x + transform.forward * input.y;
            move.y = 0f;

            position.x += move.x * speed * Time.deltaTime;
            position.z += move.z * speed * Time.deltaTime;
        }

        position.x = Mathf.Clamp(position.x, -limit, limit);
        position.z = Mathf.Clamp(position.z, -limitZ, limitZ);

        bool hasGround = TryGetGroundHeight(position, out float ground);
        float floorY = ground + bodyHalfHeight;

        if (grounded && jumpPressed)
        {
            verticalVelocity = jumpSpeed;
            grounded = false;
        }

        if (!grounded)
        {
            verticalVelocity -= gravity * Time.deltaTime;
            position.y += verticalVelocity * Time.deltaTime;

            if (hasGround && verticalVelocity <= 0f && position.y <= floorY)
            {
                position.y = floorY;
                verticalVelocity = 0f;
                grounded = true;
            }
        }
        else if (hasGround)
        {
            if (floorY > position.y)
            {
                // Ступени и подъём на набережную
                position.y = Mathf.Lerp(position.y, floorY, 1f - Mathf.Exp(-14f * Time.deltaTime));
            }
            else if (floorY < position.y - 0.45f)
            {
                // Сошли с края — падаем
                grounded = false;
                verticalVelocity = 0f;
            }
            else
            {
                position.y = floorY;
            }
        }

        transform.position = position;
    }

    private bool TryGetGroundHeight(Vector3 position, out float height)
    {
        height = 0f;

        // Луч пускаем от головы вниз: так не цепляем мост над игроком,
        // но подъём на ступени и набережную по-прежнему работает.
        Vector3 origin = new Vector3(position.x, position.y + bodyHalfHeight + 0.2f, position.z);
        float distance = bodyHalfHeight * 2f + 6f;
        if (Physics.Raycast(origin, Vector3.down, out RaycastHit hit, distance, ~0, QueryTriggerInteraction.Ignore))
        {
            height = hit.point.y;
            return true;
        }
        return false;
    }
}
