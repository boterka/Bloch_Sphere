using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public float moveSpeed = 10f;          // Base movement speed
    public float lookSensitivity = 2f;     // Mouse sensitivity
    public float fastMultiplier = 2f;      // Hold shift to move faster
    public bool enable = true;

    private float rotationX;
    private float rotationY;

    void Start()
    {
        // Lock cursor in the center of the screen
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        rotationX = transform.localEulerAngles.y;
        rotationY = -transform.localEulerAngles.x;
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            ToggleCamera(false); // disable control
        }
        else if (Input.GetMouseButtonDown(1)) // right-click
        {
            ToggleCamera(true);  // re-enable control
        }

        if (!enable)
            return; // skip movement when disabled

        // Mouse look
        float mouseX = Input.GetAxis("Mouse X") * lookSensitivity;
        float mouseY = Input.GetAxis("Mouse Y") * lookSensitivity;

        rotationX += mouseX;
        rotationY += mouseY;
        rotationY = Mathf.Clamp(rotationY, -90f, 90f);

        transform.localRotation = Quaternion.Euler(-rotationY, rotationX, 0);

        // Movement
        float speed = moveSpeed * (Input.GetKey(KeyCode.LeftShift) ? fastMultiplier : 1f);

        Vector3 move = new(
            Input.GetAxis("Horizontal"),
            (Input.GetKey(KeyCode.E) ? 1f : 0f) - (Input.GetKey(KeyCode.Q) ? 1f : 0f),
            Input.GetAxis("Vertical")
        );

        transform.Translate(speed * Time.deltaTime * move, Space.Self);
    }
    private void ToggleCamera(bool state)
    {
        enable = state;
        Cursor.lockState = state ? CursorLockMode.Locked : CursorLockMode.None;
        Cursor.visible = !state;
    }
}
