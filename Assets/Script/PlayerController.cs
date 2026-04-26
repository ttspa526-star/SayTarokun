using UnityEngine;
using UnityEngine.UI; // ต้องมีบรรทัดนี้เพื่อคุม UI Slider

public class PlayerController : MonoBehaviour
{
    [Header("Movement Settings")]
    public CharacterController controller;
    public float walkSpeed = 5f;
    public float runSpeed = 10f;
    public float gravity = -19.62f;
    public float jumpHeight = 2f;

    [Header("Stamina Settings")]
    public float stamina = 100f;
    public float maxStamina = 100f;
    public Slider staminaSlider; // ช่องสำหรับลากหลอดพลังงานมาใส่
    
    private float staminaRegenTimer = 0f;
    private bool isForcedWalking = false;

    Vector3 velocity;
    bool isGrounded;

    void Update()
    {
        isGrounded = controller.isGrounded;
        if (isGrounded && velocity.y < 0)
        {
            velocity.y = -2f;
        }

        float x = Input.GetAxis("Horizontal");
        float z = Input.GetAxis("Vertical");
        Vector3 move = transform.right * x + transform.forward * z;

        float currentSpeed = walkSpeed;

        // ระบบวิ่งและลด Stamina
        if (Input.GetKey(KeyCode.LeftShift) && stamina > 0 && !isForcedWalking && move.magnitude > 0.1f)
        {
            currentSpeed = runSpeed;
            stamina -= 30f * Time.deltaTime; // ปรับตัวเลขนี้เพื่อความเร็วในการลด
            staminaRegenTimer = 0f;
        }
        else
        {
            // ระบบฟื้นฟู Stamina
            staminaRegenTimer += Time.deltaTime;
            if (staminaRegenTimer >= 1.5f) // พัก 1.5 วินาทีแล้วจะเริ่มฟื้นฟู
            {
                stamina = Mathf.Min(stamina + (15f * Time.deltaTime), maxStamina);
                if (stamina >= 20f) isForcedWalking = false;
            }
        }

        if (stamina <= 0)
        {
            stamina = 0;
            isForcedWalking = true;
        }

        // อัปเดต UI Slider
        if (staminaSlider != null)
        {
            staminaSlider.value = stamina / maxStamina;
        }

        controller.Move(move * currentSpeed * Time.deltaTime);

        if (Input.GetButtonDown("Jump") && isGrounded)
        {
            velocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);
        }

        velocity.y += gravity * Time.deltaTime;
        controller.Move(velocity * Time.deltaTime);
    }
}