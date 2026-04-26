using UnityEngine;
using UnityEngine.AI;

public class BossAI : MonoBehaviour
{
    public Transform player;
    public float chaseRange = 15f; 
    public float attackRange = 7f; // ระยะที่จะเริ่มปาเงิน
    
    [Header("Attack Settings")]
    public GameObject moneyPrefab; // ช่องใส่ Prefab ก้อนเงิน
    public Transform firePoint; // จุดปล่อยเงิน (เช่น มือ หรือหน้าอกบอส)
    public float throwForce = 600f; // ความแรงในการปา
    public float attackCooldown = 1.5f; // ปาซ้ำทุกๆ 1.5 วินาที
    
    private float lastAttackTime;
    private NavMeshAgent agent;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
    }

    void Update()
    {
        float distance = Vector3.Distance(transform.position, player.position);

        if (distance <= chaseRange)
        {
            agent.SetDestination(player.position);
            
            // บังคับให้บอสหันหน้ามองเราเสมอ จะได้ปาแม่นๆ
            transform.LookAt(new Vector3(player.position.x, transform.position.y, player.position.z));

            // ถ้าระยะใกล้พอ และคูลดาวน์เสร็จแล้ว ให้ปาเงิน!
            if (distance <= attackRange && Time.time >= lastAttackTime + attackCooldown)
            {
                ThrowMoney();
            }
        }
        else
        {
            agent.SetDestination(transform.position);
        }
    }

    void ThrowMoney()
    {
        lastAttackTime = Time.time; // รีเซ็ตเวลาคูลดาวน์
        
        // เสกเงินออกมาที่จุดยิง
        GameObject money = Instantiate(moneyPrefab, firePoint.position, firePoint.rotation);
        
        // สั่งให้เงินพุ่งไปข้างหน้า
        Rigidbody rb = money.GetComponent<Rigidbody>();
        if (rb != null)
        {
            rb.AddForce(firePoint.forward * throwForce);
        }
        
        // ตั้งเวลาให้เงินทำลายตัวเองใน 3 วินาที (กันขยะล้นแมพจนเกมแลค)
        Destroy(money, 3f);
    }
}