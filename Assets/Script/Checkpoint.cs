using UnityEngine;

public class Checkpoint : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            // บันทึกตำแหน่งล่าสุดไว้ใน Player
            other.GetComponent<HeatManager>().lastCheckpoint = transform.position;
            Debug.Log("บันทึกจุดเกิดใหม่แล้ว!");
        }
    }
}