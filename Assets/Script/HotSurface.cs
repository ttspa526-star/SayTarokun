using UnityEngine;

public class HotSurface : MonoBehaviour
{
    public float heatMultiplier = 2.0f; // ตัวคูณความร้อน

    private void OnTriggerStay(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            HeatManager hm = other.GetComponent<HeatManager>();
            if (hm != null && !hm.isInsideShade)
            {
                // เร่งความเร็วการเพิ่มความร้อน
                hm.currentHeat += hm.heatIncreaseRate * (heatMultiplier - 1) * Time.deltaTime;
            }
        }
    }
}