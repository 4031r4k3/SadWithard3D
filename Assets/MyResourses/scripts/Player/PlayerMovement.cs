using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    public float moveSpeed = 5f;
    public float gravity = -9.81f;

    private CharacterController controller;
    private float verticalVelocity;

    private void Awake()
    {
        controller = GetComponent<CharacterController>();
    }

    private void Update()
    {
        Keyboard keyboard = Keyboard.current;
        if (keyboard == null) return;

        float x = (keyboard.dKey.isPressed ? 1f : 0f) - (keyboard.aKey.isPressed ? 1f : 0f);
        float z = (keyboard.wKey.isPressed ? 1f : 0f) - (keyboard.sKey.isPressed ? 1f : 0f);

        if (Camera.main != null)
        {
            // Поворот камеры только по горизонтали (без наклона вверх/вниз)
            Quaternion yawRotation = Quaternion.Euler(0f, Camera.main.transform.eulerAngles.y, 0f);

            // Вперёд и вправо относительно взгляда камеры
            Vector3 forward = yawRotation * Vector3.forward;
            Vector3 right = yawRotation * Vector3.right;

            Vector3 move = forward * z + right * x;

            if (move.sqrMagnitude > 1f)
                move.Normalize();

            verticalVelocity += gravity * Time.deltaTime;
            move.y = verticalVelocity;

            controller.Move(move * moveSpeed * Time.deltaTime);
        }
    }
}