using UnityEngine;
using UnityEngine.UI;

public class HeatManager : MonoBehaviour
{
    [Header("Heat Settings")]
    public float currentHeat = 0f;
    public float maxHeat = 100f;
    public float heatIncreaseRate = 5f;
    public float heatDecreaseRate = 10f;
    public bool isInsideShade = false;
    public Slider heatSlider;

    [Header("Health Settings")]
    public float currentHealth = 100f;
    public float maxHealth = 100f;
    public float damageFromHeat = 15f; // เลือดลดวินาทีละ 15 ถ้าตัวร้อนจัด
    public float healthRegenRate = 10f; // เลือดฟื้นวินาทีละ 10 ถ้าตัวเย็นสนิท
    public Slider healthSlider;

    [Header("Respawn Settings")]
    public Vector3 lastCheckpoint;
    private CharacterController controller;

    void Start()
    {
        controller = GetComponent<CharacterController>();
        lastCheckpoint = transform.position;
        currentHealth = maxHealth;
    }

    void Update()
    {
        // 1. ระบบความร้อน
        if (isInsideShade) currentHeat -= heatDecreaseRate * Time.deltaTime;
        else currentHeat += heatIncreaseRate * Time.deltaTime;
        currentHeat = Mathf.Clamp(currentHeat, 0, maxHeat);

        // 2. ระบบลดเลือด/ฟื้นเลือด
        if (currentHeat >= maxHeat)
        {
            // ร้อนเกินไป เลือดลดรั่วๆ
            TakeDamage(damageFromHeat * Time.deltaTime);
        }
        else if (currentHeat <= 0 && currentHealth < maxHealth)
        {
            // ตัวเย็นสนิทและเลือดไม่เต็ม ให้ฟื้นเลือด
            currentHealth += healthRegenRate * Time.deltaTime;
        }

        // 3. อัปเดต UI
        currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);
        if (heatSlider != null) heatSlider.value = currentHeat / maxHeat;
        if (healthSlider != null) healthSlider.value = currentHealth / maxHealth;

        // 4. เช็คความตาย
        if (currentHealth <= 0) RespawnPlayer();
    }

    public void TakeDamage(float amount)
    {
        currentHealth -= amount;
    }

    public void RespawnPlayer()
    {
        currentHealth = maxHealth;
        currentHeat = 0f;
        if (controller != null)
        {
            controller.enabled = false;
            transform.position = lastCheckpoint;
            controller.enabled = true;
        }
    }
}