using UnityEngine;

public class PickupSystem : MonoBehaviour
{
    [Header("Settings")]
    public Transform holdPoint; // จุดที่ของจะลอยอยู่
    public float pickupRange = 3f; // ระยะที่มือเอื้อมถึง
    public float throwForce = 1000f; // แรงขว้าง (ปรับเพิ่มได้ถ้าอยากให้พุ่งแรง)
    
    private GameObject heldObj;
    private Rigidbody heldObjRb;

    void Update()
    {
        // กด E เพื่อหยิบหรือวาง
        if (Input.GetKeyDown(KeyCode.E))
        {
            if (heldObj == null) TryPickupObject();
            else DropObject();
        }

        // กด F เพื่อขว้าง (เฉพาะตอนถือของอยู่)
        if (Input.GetKeyDown(KeyCode.F) && heldObj != null)
        {
            ThrowObject();
        }

        if (heldObj != null) MoveObject();
    }

    void TryPickupObject()
    {
        RaycastHit hit;
        // ยิงลำแสงออกจากกลางจอ (Raycast) เพื่อหาวัตถุ
        if (Physics.Raycast(transform.position, transform.forward, out hit, pickupRange))
        {
            if (hit.collider.CompareTag("Throwable"))
            {
                heldObj = hit.collider.gameObject;
                heldObjRb = heldObj.GetComponent<Rigidbody>();

                heldObjRb.isKinematic = true; // ปิดฟิสิกส์ชั่วคราวเพื่อให้ของไม่ร่วง
                heldObjRb.useGravity = false;
                heldObj.transform.SetParent(holdPoint); // เอาไปเกาะกับจุด HoldPoint
                heldObj.transform.localPosition = Vector3.zero;
            }
        }
    }

    void DropObject()
    {
        heldObjRb.isKinematic = false;
        heldObjRb.useGravity = true;
        heldObj.transform.SetParent(null);
        heldObj = null;
    }

    void ThrowObject()
    {
        Rigidbody rbToThrow = heldObjRb;
        DropObject();
        // ใช้แรงผลักไปข้างหน้า: $$F = m \cdot a$$
        rbToThrow.AddForce(transform.forward * throwForce);
    }

    void MoveObject()
    {
        heldObj.transform.position = holdPoint.position;
    }
}