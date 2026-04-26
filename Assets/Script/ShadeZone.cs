using UnityEngine;

public class ShadeZone : MonoBehaviour
{
    private void OnTriggerEnter(Collider foreign)
    {
        // เช็คว่าสิ่งที่เดินเข้ามาคือ Player ไหม
        if (foreign.CompareTag("Player"))
        {
            HeatManager hm = foreign.GetComponent<HeatManager>();
            if (hm != null) hm.isInsideShade = true; // สั่งให้เริ่มลดความร้อน
        }
    }

    private void OnTriggerExit(Collider foreign)
    {
        // เมื่อเดินออกจากร่ม
        if (foreign.CompareTag("Player"))
        {
            HeatManager hm = foreign.GetComponent<HeatManager>();
            if (hm != null) hm.isInsideShade = false; // กลับไปเพิ่มความร้อนตามปกติ
        }
    }
}