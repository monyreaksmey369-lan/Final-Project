using UnityEngine;

public class MouseLook : MonoBehaviour
{
    public float sensitivity = 200f;
    public Transform cameraTransform;
    private float xRotation = 0f;

    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void Update()
    {
        if (KeypadUI.IsOpen || KeypadUI.WasClosedThisFrame) return;

        // FIXED: mouseX reads "Mouse X", mouseY reads "Mouse Y"
        float mouseX = Input.GetAxis("Mouse X") * sensitivity * Time.deltaTime;
        float mouseY = Input.GetAxis("Mouse Y") * sensitivity * Time.deltaTime;

        // Look up/down (camera), clamped so you can't flip over
        xRotation -= mouseY;
        xRotation = Mathf.Clamp(xRotation, -80f, 80f);
        cameraTransform.localRotation = Quaternion.Euler(xRotation, 0f, 0f);

        // Look left/right (whole player body)
        transform.Rotate(Vector3.up * mouseX);
    }
}