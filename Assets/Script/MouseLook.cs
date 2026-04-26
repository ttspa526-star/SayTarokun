using UnityEngine; // เพิ่มบรรทัดนี้เพื่อให้ Unity รู้จัก Transform และ MonoBehaviour ครับ

public class MouseLook : MonoBehaviour {
    public float mouseSensitivity = 100f;
    public Transform playerBody;
    float xRotation = 0f;

    void Start() {
        // ล็อค cursor ไว้กลางจอตามแผน Task 4
        Cursor.lockState = CursorLockMode.Locked; 
    }

    void Update() {
        float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity * Time.deltaTime;
        float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity * Time.deltaTime;

        xRotation -= mouseY;
        xRotation = Mathf.Clamp(xRotation, -90f, 90f);

        transform.localRotation = Quaternion.Euler(xRotation, 0f, 0f);
        playerBody.Rotate(Vector3.up * mouseX); 
    }
}