using UnityEngine;

public class MoneyDamage : MonoBehaviour
{
    public float healthDamage = 15f; 

    private void OnCollisionEnter(Collision collision)
    {
        // ค้นหา HeatManager จากวัตถุที่ชน หรือจากตัวแม่ (Parent) ของมัน
        HeatManager hm = collision.gameObject.GetComponentInParent<HeatManager>();

        if (hm != null)
        {
            hm.TakeDamage(healthDamage);
            Debug.Log("โดนสาดเงินฟาดหน้า! เลือดลดเหลือ: " + hm.currentHealth);
            Destroy(gameObject); // ทำลายก้อนเงินทับที
        }
        else if (collision.gameObject.CompareTag("Player"))
        {
            // กรณีพิเศษถ้า Tag ตรงแต่หา Script ไม่เจอ (อาจจะอยู่คนละชั้น)
            Debug.LogWarning("ชนผู้เล่นแล้วแต่หา HeatManager ไม่เจอ เช็คว่าใส่ Script ไว้ที่ Player_Reference หรือยัง?");
            Destroy(gameObject);
        }
    }
}