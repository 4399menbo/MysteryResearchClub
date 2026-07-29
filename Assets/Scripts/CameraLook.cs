using UnityEngine;

public class CameraLook : MonoBehaviour
{
    public float mouseSensitivity = 200f;

    public Transform playerBody;

    float xRotation = 0f;

    public void Run()
    {
        if (GameSystem.gameSystem.PanelSystem.isLock)
        {
            float mouseX =
            Input.GetAxis("Mouse X")
            * mouseSensitivity;
            // * Time.deltaTime;

            float mouseY =
                Input.GetAxis("Mouse Y")
                * mouseSensitivity;
            // * Time.deltaTime;

            xRotation -= mouseY;

            xRotation = Mathf.Clamp(
                xRotation,
                -90f,
                90f);

            transform.localRotation =
                Quaternion.Euler(
                    xRotation,
                    0,
                    0);

            playerBody.Rotate(Vector3.up * mouseX);

        }

    }
}