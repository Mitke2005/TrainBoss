using UnityEngine;
public class RandomPlayerMovement : MonoBehaviour
{
    [Header("Cài đặt chạy trốn")]
    public float speed = 4f;
    public float changeDirectionTime = 0.8f;

    [Header("Cài đặt tấn công")]
    public float attackRange = 4f;
    public float attackCooldown = 2;
    public int attackDamage = 5;

    private float timer;
    private float attackTimer;
    private Vector2 moveDirection;
    private Rigidbody2D rb;
    private Transform boss;
    private Enemy_Health bossHealth;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        GetComponent<PlayerMovement>().enabled = false;
        PickNewDirection();

        // Tìm Boss
        GameObject bossObj = GameObject.FindWithTag("Boss");
        if (bossObj != null)
        {
            boss = bossObj.transform;
            bossHealth = bossObj.GetComponent<Enemy_Health>();
        }
    }

    void Update()
    {
        // Đổi hướng di chuyển
        timer -= Time.deltaTime;
        if (timer <= 0) PickNewDirection();

        // Auto chém Boss khi đủ gần
        if (boss != null && bossHealth != null)
        {
            attackTimer -= Time.deltaTime;
            float dist = Vector2.Distance(transform.position, boss.position);
            if (dist <= attackRange && attackTimer <= 0)
            {
                bossHealth.TakeDamage(attackDamage);
                attackTimer = attackCooldown;
                //Debug.Log($"🗡️ Player chém Boss! (dist: {dist:F2})");
            }
        }
    }

    void FixedUpdate()
    {
        rb.linearVelocity = moveDirection * speed;
    }

    void PickNewDirection()
    {
        moveDirection = Random.insideUnitCircle.normalized;
        timer = changeDirectionTime;
    }
}



//using UnityEngine;

//public class RandomPlayerMovement : MonoBehaviour
//{
//    [Header("Cài đặt chạy trốn")]
//    public float speed = 1.5f; // Tốc độ chạy của Player
//    public float changeDirectionTime = 2f; // Cứ 2 giây sẽ đổi hướng 1 lần

//    private float timer;
//    private Vector2 moveDirection;
//    private Rigidbody2D rb;

//    void Start()
//    {
//        rb = GetComponent<Rigidbody2D>();
//        PickNewDirection();
//    }

//    void Update()
//    {
//        timer -= Time.deltaTime;
//        if (timer <= 0)
//        {
//            PickNewDirection();
//        }
//    }

//    void FixedUpdate()
//    {
//        // Ép nhân vật di chuyển theo hướng ngẫu nhiên
//        rb.linearVelocity = moveDirection * speed;
//    }

//    void PickNewDirection()
//    {
//        // Sinh ra một hướng đi ngẫu nhiên 360 độ
//        moveDirection = Random.insideUnitCircle.normalized;
//        timer = changeDirectionTime;
//    }
//}